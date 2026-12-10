// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Xunit;

public class AssociatedTypeEvidence
{
    [Fact]
    public static void ScopedReceiverUsesStaticFactory()
    {
        int value = 41;
        var receiver = ScopedExtensionDispatch.Bind<int, RefWitness>(ref value);
        receiver.Receiver.Increment();
        Assert.Equal(42, value);
    }

    private ref struct RefWitness : IScopedExtensionReceiver<RefWitness>
    {
        private readonly ref int _value;

        private RefWitness(ref int value) => _value = ref value;

        public void Increment() => _value++;

        static ScopedExtensionReceiver<RefWitness> IScopedExtensionReceiver<RefWitness>.Create(ScopedExtensionSource source)
            => new(new RefWitness(ref source.Reference<int>()));
    }

    [Fact]
    public static void TestEntryPoint()
    {
        var assembly = BuildAssembly();
        Type family = assembly.GetType("IFamily", true);
        Type child = assembly.GetType("IChild", true);
        Type abstractFamily = assembly.GetType("IAbstract", true);
        Type implementation = assembly.GetType("AbstractImplementation", true);
        Type holder = assembly.GetType("Holder`1", true);
        Type abstractHolder = assembly.GetType("AbstractHolder`1", true);
        var method = assembly.GetType("Methods", true).GetMethod("Test");
        Assert.Equal(family, holder.MakeGenericType(family).GenericTypeArguments[0]);
        Assert.Equal(child, holder.MakeGenericType(child).GenericTypeArguments[0]);
        Assert.Throws<ArgumentException>(() => abstractHolder.MakeGenericType(abstractFamily));
        method.MakeGenericMethod(child).Invoke(null, null);
        Assert.Equal(implementation, holder.MakeGenericType(implementation).GenericTypeArguments[0]);
        method.MakeGenericMethod(implementation).Invoke(null, null);
        Assert.Equal(sizeof(int), assembly.GetType("Methods", true).GetMethod("Measure").Invoke(null, null));
        Assert.Equal(sizeof(int), assembly.GetType("Methods", true).GetMethod("MeasureInterface").Invoke(null, null));
        Assert.Equal(sizeof(int), family.GetMethod("MeasureInstance").Invoke(new DynamicView(family, child), null));
        Assert.Equal(7, abstractFamily.GetMethod("Fixed").Invoke(new DynamicView(abstractFamily, abstractFamily), null));
        var measureStatic = assembly.GetType("Methods", true).GetMethod("CallMeasureStatic");
        Assert.Equal(sizeof(int), measureStatic.MakeGenericMethod(child).Invoke(null, null));
        Assert.Equal(sizeof(int), measureStatic.MakeGenericMethod(implementation).Invoke(null, null));
    }

    private sealed class DynamicView(Type contract, Type view) : IDynamicInterfaceCastable
    {
        bool IDynamicInterfaceCastable.IsInterfaceImplemented(RuntimeTypeHandle interfaceType, bool throwIfNotImplemented)
            => interfaceType.Equals(contract.TypeHandle);

        RuntimeTypeHandle IDynamicInterfaceCastable.GetInterfaceImplementation(RuntimeTypeHandle interfaceType)
            => view.TypeHandle;
    }

    private static Assembly BuildAssembly()
    {
        var md = new MetadataBuilder();
        string name = "ClosedAssociatedTypeEvidence";
        md.AddModule(0, md.GetOrAddString(name + ".dll"), md.GetOrAddGuid(Guid.NewGuid()), default, default);
        md.AddAssembly(md.GetOrAddString(name), new Version(1, 0), default, default, default, default);
        var core = typeof(object).Assembly.GetName();
        var coreRef = md.AddAssemblyReference(md.GetOrAddString(core.Name), core.Version, default,
            md.GetOrAddBlob(core.GetPublicKeyToken()), default, default);
        var obj = md.AddTypeReference(coreRef, md.GetOrAddString("System"), md.GetOrAddString("Object"));
        var il = new BlobBuilder();
        var instructions = new InstructionEncoder(new BlobBuilder());
        instructions.OpCode(ILOpCode.Ret);
        var bodies = new MethodBodyStreamEncoder(il);
        int body = bodies.AddMethodBody(instructions);
        var signature = md.GetOrAddBlob(new byte[] { 0, 0, 1 });
        var returnVoid = MetadataTokens.ParameterHandle(1);
        var special = MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.Virtual |
            MethodAttributes.NewSlot | MethodAttributes.SpecialName | MethodAttributes.HideBySig;
        var descriptorName = md.GetOrAddString("<AssociatedType>0_Item");
        var iface = TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract;
        TypeDefinitionHandle type(string typeName, TypeAttributes attrs, EntityHandle parent) =>
            md.AddTypeDefinition(attrs, default, md.GetOrAddString(typeName), parent,
                MetadataTokens.FieldDefinitionHandle(1), MetadataTokens.MethodDefinitionHandle(md.GetRowCount(TableIndex.MethodDef) + 1));
        type("<Module>", 0, default);
        var family = type("IFamily", iface, default);
        var descriptor = md.AddMethodDefinition(special, 0, descriptorName, signature, body, returnVoid);
        md.AddTypeRule(descriptor, TypeRuleKind.Binding, 0, default, md.GetOrAddBlob(new byte[] { 8 }));
        var selfProjection = new BlobBuilder();
        new SignatureTypeEncoder(selfProjection).Projection(r => r.Self(), descriptor, 0);
        var measureInstance = new InstructionEncoder(new BlobBuilder());
        measureInstance.OpCode(ILOpCode.Sizeof);
        measureInstance.Token(md.AddTypeSpecification(md.GetOrAddBlob(selfProjection)));
        measureInstance.OpCode(ILOpCode.Ret);
        md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.NewSlot, 0,
            md.GetOrAddString("MeasureInstance"), md.GetOrAddBlob(new byte[] { 0x20, 0, 8 }),
            bodies.AddMethodBody(measureInstance), returnVoid);
        var measureStatic = md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.Virtual | MethodAttributes.NewSlot, 0,
            md.GetOrAddString("MeasureStatic"), md.GetOrAddBlob(new byte[] { 0, 0, 8 }),
            bodies.AddMethodBody(measureInstance), returnVoid);

        var child = type("IChild", iface, default);
        md.AddInterfaceImplementation(child, family);
        var dynamicViewAttribute = md.AddTypeReference(coreRef, md.GetOrAddString("System.Runtime.InteropServices"),
            md.GetOrAddString("DynamicInterfaceCastableImplementationAttribute"));
        var dynamicViewConstructor = md.AddMemberReference(dynamicViewAttribute, md.GetOrAddString(".ctor"),
            md.GetOrAddBlob(new byte[] { 0x20, 0, 1 }));
        md.AddCustomAttribute(child, dynamicViewConstructor, md.GetOrAddBlob(new byte[] { 1, 0, 0, 0 }));
        var abstractFamily = type("IAbstract", iface, default);
        md.AddMethodDefinition(special | MethodAttributes.Abstract, 0, descriptorName, signature, -1, returnVoid);
        var fixedSignature = md.GetOrAddBlob(new byte[] { 0x20, 0, 8 });
        var fixedBody = new InstructionEncoder(new BlobBuilder());
        fixedBody.LoadConstantI4(7);
        fixedBody.OpCode(ILOpCode.Ret);
        md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.NewSlot, 0,
            md.GetOrAddString("Fixed"), fixedSignature, bodies.AddMethodBody(fixedBody), returnVoid);
        md.AddCustomAttribute(abstractFamily, dynamicViewConstructor, md.GetOrAddBlob(new byte[] { 1, 0, 0, 0 }));
        var implementation = type("AbstractImplementation", TypeAttributes.Public | TypeAttributes.Abstract, obj);
        md.AddInterfaceImplementation(implementation, child);
        var holder = type("Holder`1", TypeAttributes.Public, obj);
        var otherHolder = type("AbstractHolder`1", TypeAttributes.Public, obj);
        type("Methods", TypeAttributes.Public, obj);
        var test = md.AddMethodDefinition(MethodAttributes.Static | MethodAttributes.Public, 0, md.GetOrAddString("Test"),
            md.GetOrAddBlob(new byte[] { 0x10, 1, 0, 1 }), body, returnVoid);
        var projection = new BlobBuilder();
        new SignatureTypeEncoder(projection).Projection(r => r.Type(implementation, isValueType: false), descriptor, 0);
        var measure = new InstructionEncoder(new BlobBuilder());
        measure.OpCode(ILOpCode.Sizeof);
        measure.Token(md.AddTypeSpecification(md.GetOrAddBlob(projection)));
        measure.OpCode(ILOpCode.Ret);
        md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static, 0, md.GetOrAddString("Measure"),
            md.GetOrAddBlob(new byte[] { 0, 0, 8 }), bodies.AddMethodBody(measure), returnVoid);
        var interfaceProjection = new BlobBuilder();
        new SignatureTypeEncoder(interfaceProjection).Projection(r => r.Type(child, isValueType: false), descriptor, 0);
        var measureInterface = new InstructionEncoder(new BlobBuilder());
        measureInterface.OpCode(ILOpCode.Sizeof);
        measureInterface.Token(md.AddTypeSpecification(md.GetOrAddBlob(interfaceProjection)));
        measureInterface.OpCode(ILOpCode.Ret);
        md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static, 0, md.GetOrAddString("MeasureInterface"),
            md.GetOrAddBlob(new byte[] { 0, 0, 8 }), bodies.AddMethodBody(measureInterface), returnVoid);

        var callMeasureStatic = new InstructionEncoder(new BlobBuilder());
        callMeasureStatic.OpCode(ILOpCode.Constrained);
        callMeasureStatic.Token(md.AddTypeSpecification(md.GetOrAddBlob(new byte[] { 0x1e, 0 })));
        callMeasureStatic.Call(measureStatic);
        callMeasureStatic.OpCode(ILOpCode.Ret);
        var staticCaller = md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static, 0, md.GetOrAddString("CallMeasureStatic"),
            md.GetOrAddBlob(new byte[] { 0x10, 1, 0, 8 }), bodies.AddMethodBody(callMeasureStatic), returnVoid);

        // GenericParam rows are sorted by the TypeOrMethodDef coded index.
        void parameter(EntityHandle parent, TypeDefinitionHandle constraint)
        {
            var p = md.AddGenericParameter(parent, 0, md.GetOrAddString("T"), 0);
            md.AddGenericParameterConstraint(p, constraint);
        }
        var parameters = new (EntityHandle Owner, TypeDefinitionHandle Constraint)[]
        {
            (test, family), (holder, family), (otherHolder, abstractFamily), (staticCaller, family)
        };
        Array.Sort(parameters, static (a, b) => CodedIndex.TypeOrMethodDef(a.Owner).CompareTo(CodedIndex.TypeOrMethodDef(b.Owner)));
        foreach (var (owner, constraint) in parameters)
            parameter(owner, constraint);

        var image = new BlobBuilder();
        new ManagedPEBuilder(new PEHeaderBuilder(imageCharacteristics: Characteristics.Dll), new MetadataRootBuilder(md), il).Serialize(image);
        return Assembly.Load(image.ToArray());
    }
}
