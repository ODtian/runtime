// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using Xunit;

public class AssociatedTypeEvidence
{
    [Fact]
    public static void ScopedWitnessUsesStaticFactory()
    {
        int value = 41;
        RefWitness refStorage = default;
        ref RefWitness witness = ref ScopedExtensionDispatch.Bind(ref value, ref refStorage);
        witness.Increment();
        Assert.Equal(42, value);

        int value2 = 10;
        ValWitness valStorage = default;
        ref ValWitness valWitness = ref ScopedExtensionDispatch.Bind(ref value2, ref valStorage);
        Assert.Equal(11, valWitness.PlusOne());
    }

    private ref struct RefWitness : IScopedExtensionWitness<RefWitness>
    {
        private readonly ref int _value;

        private RefWitness(ref int value) => _value = ref value;

        public void Increment() => _value++;

        static RefWitness IScopedExtensionWitness<RefWitness>.Create<T>(ref T value)
            => new(ref ScopedExtensionDispatch.BindReference<T, int>(ref value));
    }

    private readonly struct ValWitness : IScopedExtensionWitness<ValWitness>
    {
        private readonly int _value;

        private ValWitness(int value) => _value = value;

        public int PlusOne() => _value + 1;

        static ValWitness IScopedExtensionWitness<ValWitness>.Create<T>(ref T value)
            => new(ScopedExtensionDispatch.BindValue<T, int>(ref value));
    }

    [Fact]
    public static void StandardEcma335AssociatedTypeProjectionWorks()
    {
        var assembly = BuildStandardEcma335GatAssembly();
        Type implType = assembly.GetType("IntImpl", true)!;
        Type strImplType = assembly.GetType("StringImpl", true)!;
        Type apiType = assembly.GetType("Api", true)!;

        MethodInfo sizeOfItem = apiType.GetMethod("SizeOfItem")!;
        Assert.Equal(sizeof(long), sizeOfItem.MakeGenericMethod(implType).Invoke(null, null));

        MethodInfo typeOfItem = apiType.GetMethod("TypeOfItem")!;
        Assert.Equal(typeof(long), typeOfItem.MakeGenericMethod(implType).Invoke(null, null));
        Assert.Equal(typeof(string), typeOfItem.MakeGenericMethod(strImplType).Invoke(null, null));
    }

    private static Assembly BuildStandardEcma335GatAssembly()
    {
        var md = new MetadataBuilder();
        string name = "StandardGatMetadata";
        md.AddModule(0, md.GetOrAddString(name + ".dll"), md.GetOrAddGuid(Guid.NewGuid()), default, default);
        md.AddAssembly(md.GetOrAddString(name), new Version(1, 0), default, default, default, default);

        var core = typeof(object).Assembly.GetName();
        var coreRef = md.AddAssemblyReference(md.GetOrAddString(core.Name!), core.Version!, default,
            md.GetOrAddBlob(core.GetPublicKeyToken()!), default, default);

        var objRef = md.AddTypeReference(coreRef, md.GetOrAddString("System"), md.GetOrAddString("Object"));
        var valueTypeRef = md.AddTypeReference(coreRef, md.GetOrAddString("System"), md.GetOrAddString("ValueType"));
        var typeRef = md.AddTypeReference(coreRef, md.GetOrAddString("System"), md.GetOrAddString("Type"));
        var rtHandleRef = md.AddTypeReference(coreRef, md.GetOrAddString("System"), md.GetOrAddString("RuntimeTypeHandle"));

        var csNs = md.GetOrAddString("System.Runtime.CompilerServices");
        var exactAttrRef = md.AddTypeReference(coreRef, csNs, md.GetOrAddString("ExactGenericParameterAttribute"));
        var assocAttrRef = md.AddTypeReference(coreRef, csNs, md.GetOrAddString("AssociatedTypeAttribute"));
        var bindingAttrRef = md.AddTypeReference(coreRef, csNs, md.GetOrAddString("AssociatedTypeBindingAttribute"));
        var projRef = md.AddTypeReference(coreRef, csNs, md.GetOrAddString("TypeProjection`2"));

        var voidCtorSig = md.GetOrAddBlob(new byte[] { 0x20, 0, 1 });
        var exactAttrCtor = md.AddMemberReference(exactAttrRef, md.GetOrAddString(".ctor"), voidCtorSig);
        var bindingAttrCtor = md.AddMemberReference(bindingAttrRef, md.GetOrAddString(".ctor"), voidCtorSig);
        var assocAttrCtor = md.AddMemberReference(assocAttrRef, md.GetOrAddString(".ctor"),
            md.GetOrAddBlob(new byte[] { 0x20, 4, 1, 0x0E, 0x08, 0x02, 0x08 }));

        var getTypeFromHandleSig = new BlobBuilder();
        var gtfhEnc = new BlobEncoder(getTypeFromHandleSig).MethodSignature();
        gtfhEnc.Parameters(1, r => r.Type().Type(typeRef, isValueType: false), p => p.AddParameter().Type().Type(rtHandleRef, isValueType: true));
        var getTypeFromHandle = md.AddMemberReference(typeRef, md.GetOrAddString("GetTypeFromHandle"), md.GetOrAddBlob(getTypeFromHandleSig));

        var il = new BlobBuilder();
        var bodies = new MethodBodyStreamEncoder(il);
        var throwNullIl = new InstructionEncoder(new BlobBuilder());
        throwNullIl.OpCode(ILOpCode.Ldnull);
        throwNullIl.OpCode(ILOpCode.Throw);
        int throwNullBody = bodies.AddMethodBody(throwNullIl);

        var nextParam = MetadataTokens.ParameterHandle(1);
        TypeDefinitionHandle addType(string typeName, TypeAttributes attrs, EntityHandle parent) =>
            md.AddTypeDefinition(attrs, default, md.GetOrAddString(typeName), parent,
                MetadataTokens.FieldDefinitionHandle(1), MetadataTokens.MethodDefinitionHandle(md.GetRowCount(TableIndex.MethodDef) + 1));

        addType("<Module>", 0, default);

        // public interface IBuffer`1<[ExactGenericParameter] <Self>> { public abstract class <Assoc>0_Item { } }
        var iface = addType("IBuffer`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        var desc = addType("<Assoc>0_Item", TypeAttributes.NestedPublic | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        md.AddNestedType(desc, iface);

        var assocAttrBlob = new BlobBuilder();
        assocAttrBlob.WriteUInt16(1);
        assocAttrBlob.WriteSerializedString("Item");
        assocAttrBlob.WriteInt32(0);
        assocAttrBlob.WriteBoolean(true);
        assocAttrBlob.WriteInt32(0);
        md.AddCustomAttribute(desc, assocAttrCtor, md.GetOrAddBlob(assocAttrBlob));

        // public struct IntImpl : IBuffer`1<IntImpl> { [AssociatedTypeBinding] static long <Binding>(IBuffer`1/<Assoc>0_Item<IntImpl> _) }
        var intImpl = addType("IntImpl", TypeAttributes.Public | TypeAttributes.Sealed | TypeAttributes.SequentialLayout, valueTypeRef);
        var intImplBindSig = new BlobBuilder();
        new BlobEncoder(intImplBindSig).MethodSignature().Parameters(1,
            r => r.Type().Int64(),
            p =>
            {
                var inst = p.AddParameter().Type().GenericInstantiation(desc, 1, isValueType: false);
                inst.AddArgument().Type(intImpl, isValueType: true);
            });
        var intImplBind = md.AddMethodDefinition(
            MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.SpecialName | MethodAttributes.HideBySig,
            0, md.GetOrAddString("<AssociatedType>0_Item"), md.GetOrAddBlob(intImplBindSig), throwNullBody, nextParam);
        md.AddCustomAttribute(intImplBind, bindingAttrCtor, md.GetOrAddBlob(new byte[] { 1, 0, 0, 0 }));

        var intImplIfaceSpec = new BlobBuilder();
        new BlobEncoder(intImplIfaceSpec).TypeSpecificationSignature().GenericInstantiation(iface, 1, isValueType: false).AddArgument().Type(intImpl, isValueType: true);
        md.AddInterfaceImplementation(intImpl, md.AddTypeSpecification(md.GetOrAddBlob(intImplIfaceSpec)));

        // public sealed class StringImpl : IBuffer`1<StringImpl> { [AssociatedTypeBinding] static string <Binding>(IBuffer`1/<Assoc>0_Item<StringImpl> _) }
        var strImpl = addType("StringImpl", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        var strImplBindSig = new BlobBuilder();
        new BlobEncoder(strImplBindSig).MethodSignature().Parameters(1,
            r => r.Type().String(),
            p =>
            {
                var inst = p.AddParameter().Type().GenericInstantiation(desc, 1, isValueType: false);
                inst.AddArgument().Type(strImpl, isValueType: false);
            });
        var strImplBind = md.AddMethodDefinition(
            MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.SpecialName | MethodAttributes.HideBySig,
            0, md.GetOrAddString("<AssociatedType>0_Item"), md.GetOrAddBlob(strImplBindSig), throwNullBody, nextParam);
        md.AddCustomAttribute(strImplBind, bindingAttrCtor, md.GetOrAddBlob(new byte[] { 1, 0, 0, 0 }));

        var strImplIfaceSpec = new BlobBuilder();
        new BlobEncoder(strImplIfaceSpec).TypeSpecificationSignature().GenericInstantiation(iface, 1, isValueType: false).AddArgument().Type(strImpl, isValueType: false);
        md.AddInterfaceImplementation(strImpl, md.AddTypeSpecification(md.GetOrAddBlob(strImplIfaceSpec)));

        // public static class Api
        addType("Api", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed, objRef);

        // TypeProjection<!!0, IBuffer`1/<Assoc>0_Item<!!0>>
        var projTypeSpec = new BlobBuilder();
        var projInst = new BlobEncoder(projTypeSpec).TypeSpecificationSignature().GenericInstantiation(projRef, 2, isValueType: true);
        projInst.AddArgument().GenericMethodTypeParameter(0);
        projInst.AddArgument().GenericInstantiation(desc, 1, isValueType: false).AddArgument().GenericMethodTypeParameter(0);
        var projSpecHandle = md.AddTypeSpecification(md.GetOrAddBlob(projTypeSpec));

        // static int SizeOfItem<[ExactGenericParameter] T>() where T : IBuffer`1<T> => sizeof(TypeProjection<T, IBuffer`1/<Assoc>0_Item<T>>)
        var sizeIl = new InstructionEncoder(new BlobBuilder());
        sizeIl.OpCode(ILOpCode.Sizeof);
        sizeIl.Token(projSpecHandle);
        sizeIl.OpCode(ILOpCode.Ret);
        var sizeMethod = md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, 0,
            md.GetOrAddString("SizeOfItem"), md.GetOrAddBlob(new byte[] { 0x10, 1, 0, 0x08 }), bodies.AddMethodBody(sizeIl), nextParam);

        // static Type TypeOfItem<[ExactGenericParameter] T>() where T : IBuffer`1<T> => typeof(TypeProjection<T, IBuffer`1/<Assoc>0_Item<T>>)
        var typeOfIl = new InstructionEncoder(new BlobBuilder());
        typeOfIl.OpCode(ILOpCode.Ldtoken);
        typeOfIl.Token(projSpecHandle);
        typeOfIl.Call(getTypeFromHandle);
        typeOfIl.OpCode(ILOpCode.Ret);
        var typeOfSig = new BlobBuilder();
        new BlobEncoder(typeOfSig).MethodSignature(genericParameterCount: 1).Parameters(0, r => r.Type().Type(typeRef, isValueType: false), _ => { });
        var typeOfMethod = md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, 0,
            md.GetOrAddString("TypeOfItem"), md.GetOrAddBlob(typeOfSig), bodies.AddMethodBody(typeOfIl), nextParam);

        var methodIfaceConstraint = new BlobBuilder();
        new BlobEncoder(methodIfaceConstraint).TypeSpecificationSignature().GenericInstantiation(iface, 1, isValueType: false).AddArgument().GenericMethodTypeParameter(0);
        var methodIfaceConstraintHandle = md.AddTypeSpecification(md.GetOrAddBlob(methodIfaceConstraint));

        var genericParams = new (EntityHandle Owner, string Name, bool Exact, EntityHandle Constraint)[]
        {
            (iface, "<Self>", true, default),
            (desc, "<Self>", false, default),
            (sizeMethod, "T", true, methodIfaceConstraintHandle),
            (typeOfMethod, "T", true, methodIfaceConstraintHandle),
        };
        Array.Sort(genericParams, static (a, b) => CodedIndex.TypeOrMethodDef(a.Owner).CompareTo(CodedIndex.TypeOrMethodDef(b.Owner)));
        foreach (var (owner, gpName, exact, constraint) in genericParams)
        {
            var gp = md.AddGenericParameter(owner, 0, md.GetOrAddString(gpName), 0);
            if (exact)
                md.AddCustomAttribute(gp, exactAttrCtor, md.GetOrAddBlob(new byte[] { 1, 0, 0, 0 }));
            if (!constraint.IsNil)
                md.AddGenericParameterConstraint(gp, constraint);
        }

        var image = new BlobBuilder();
        new ManagedPEBuilder(new PEHeaderBuilder(imageCharacteristics: Characteristics.Dll), new MetadataRootBuilder(md), il).Serialize(image);
        return Assembly.Load(image.ToArray());
    }
}
