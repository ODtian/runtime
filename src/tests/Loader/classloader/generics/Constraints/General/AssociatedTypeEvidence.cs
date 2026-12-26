// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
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

    [Fact]
    public static void PackMapAndGatBlockerRegressionsWork()
    {
        Assembly asm = BuildPackMapAndGatRegressionsAssembly();

        Type pairDef = asm.GetType("Pair`2", true)!;
        Type boxDef = asm.GetType("Box`1", true)!;
        Type api = asm.GetType("PackApi", true)!;

        // [B-2a] Outer method generic parameter U (!!0) inside <PackMap><U>: IFoo<int, long>.Bar<U>(..Pair<U, Ts>)
        Type goodFoo = asm.GetType("GoodFoo", true)!;
        object goodFooInst = Activator.CreateInstance(goodFoo)!;
        MethodInfo callIFooBar = api.GetMethod("CallIFooBar")!;
        Type pairStrInt = pairDef.MakeGenericType(typeof(string), typeof(int));
        Type pairStrLong = pairDef.MakeGenericType(typeof(string), typeof(long));
        Type expectedStrPack = typeof(TypePack<,>).MakeGenericType(pairStrInt, pairStrLong);
        object strPackArg = Activator.CreateInstance(expectedStrPack)!;
        Assert.Equal(expectedStrPack, callIFooBar.MakeGenericMethod(typeof(string)).Invoke(null, new object[] { goodFooInst, strPackArg }));

        Type pairDblInt = pairDef.MakeGenericType(typeof(double), typeof(int));
        Type pairDblLong = pairDef.MakeGenericType(typeof(double), typeof(long));
        Type expectedDblPack = typeof(TypePack<,>).MakeGenericType(pairDblInt, pairDblLong);
        object dblPackArg = Activator.CreateInstance(expectedDblPack)!;
        Assert.Equal(expectedDblPack, callIFooBar.MakeGenericMethod(typeof(double)).Invoke(null, new object[] { goodFooInst, dblPackArg }));

        Assert.Throws<TypeLoadException>(() => LoadAndInit(asm, "EvilFoo"));

        // [B-2b] Generic GAT owner Impl<!!0> with gatArity > 0
        Type goodGat = asm.GetType("GoodGatConsumer", true)!;
        object goodGatInst = Activator.CreateInstance(goodGat)!;
        MethodInfo callGatUse = api.GetMethod("CallGatUse")!;
        Assert.Equal(pairStrInt, callGatUse.MakeGenericMethod(typeof(string)).Invoke(null, new object[] { goodGatInst, Activator.CreateInstance(pairStrInt)! }));
        Type pairLongInt = pairDef.MakeGenericType(typeof(long), typeof(int));
        Assert.Equal(pairLongInt, callGatUse.MakeGenericMethod(typeof(long)).Invoke(null, new object[] { goodGatInst, Activator.CreateInstance(pairLongInt)! }));
        Assert.Throws<TypeLoadException>(() => LoadAndInit(asm, "EvilGatConsumer"));

        // [B-3.1a] Nested PackMap ..Outer<..Inner<Ts>>
        Type goodNested = asm.GetType("GoodNestedPack", true)!;
        object goodNestedInst = Activator.CreateInstance(goodNested)!;
        Type boxInt = boxDef.MakeGenericType(typeof(int));
        Type boxStr = boxDef.MakeGenericType(typeof(string));
        Type boxLong = boxDef.MakeGenericType(typeof(long));
        Type expectedNestedPack = typeof(TypePack<,>).MakeGenericType(
            pairDef.MakeGenericType(boxInt, typeof(byte)),
            pairDef.MakeGenericType(boxStr, typeof(byte)));
        Assert.Equal(expectedNestedPack, api.GetMethod("CallNestedPack")!.Invoke(null, new object[] { goodNestedInst, Activator.CreateInstance(expectedNestedPack)! }));
        Assert.Throws<TypeLoadException>(() => LoadAndInit(asm, "BadNestedPack"));

        // [B-3.1b] Nested PackMap over TypePackEmpty
        Type goodNestedEmpty = asm.GetType("GoodNestedEmpty", true)!;
        object goodNestedEmptyInst = Activator.CreateInstance(goodNestedEmpty)!;
        Assert.Equal(typeof(TypePackEmpty), api.GetMethod("CallNestedEmpty")!.Invoke(null, new object[] { goodNestedEmptyInst, default(TypePackEmpty) }));

        // [B-3.1c] GAT-returning-pack as PackMap receiver ..Box<PackProvider.Pack>
        Type goodGatPack = asm.GetType("GoodGatPack", true)!;
        object goodGatPackInst = Activator.CreateInstance(goodGatPack)!;
        Type expectedGatPack = typeof(TypePack<,>).MakeGenericType(boxInt, boxLong);
        Assert.Equal(expectedGatPack, api.GetMethod("CallGatPack")!.Invoke(null, new object[] { goodGatPackInst, Activator.CreateInstance(expectedGatPack)! }));
        Assert.Throws<TypeLoadException>(() => LoadAndInit(asm, "BadGatPack"));

        // [B-3.1d] Nested PackMap producing RefTypePack (Ref<Box<T>>)
        Type goodNestedRef = asm.GetType("GoodNestedRefPack", true)!;
        Assert.NotNull(goodNestedRef);
        Type expectedNestedRefPack = typeof(RefTypePack<,>).MakeGenericType(
            typeof(Ref<>).MakeGenericType(boxInt),
            typeof(Ref<>).MakeGenericType(boxLong));
        Assert.Equal(expectedNestedRefPack, api.GetMethod("TypeOfNestedRefPack")!.Invoke(null, null));
        Assert.Throws<TypeLoadException>(() => LoadAndInit(asm, "BadNestedRefPack"));

        // [B-3.2] Non-generic GAT (gatArity == 0) on generic derived receiver inside PackMap (..DerivedRowWrapper<Ts>.Row)
        Type goodRow = asm.GetType("GoodRowConsumer", true)!;
        object goodRowInst = Activator.CreateInstance(goodRow)!;
        Type expectedRowPack = typeof(TypePack<,>).MakeGenericType(boxInt, boxStr);
        Assert.Equal(expectedRowPack, api.GetMethod("CallRowConsumer")!.Invoke(null, new object[] { goodRowInst, Activator.CreateInstance(expectedRowPack)! }));
        Assert.Throws<TypeLoadException>(() => LoadAndInit(asm, "BadRowConsumer"));

        // [B-3.3] Generic-interface GAT (nonSelfIfaceArity > 0) inside PackMap (MultiConv & GenericAdapter<T>)
        Type goodMultiConv = asm.GetType("GoodMultiConvConsumer", true)!;
        object goodMultiConvInst = Activator.CreateInstance(goodMultiConv)!;
        Type expectedMultiConvPack = typeof(TypePack<string, double>);
        Assert.Equal(expectedMultiConvPack, api.GetMethod("CallMultiConv")!.Invoke(null, new object[] { goodMultiConvInst, default(TypePack<string, double>) }));
        Assert.Throws<TypeLoadException>(() => LoadAndInit(asm, "BadMultiConvConsumer"));

        Type goodAdapter = asm.GetType("GoodAdapterConsumer", true)!;
        object goodAdapterInst = Activator.CreateInstance(goodAdapter)!;
        Type expectedAdapterPack = typeof(TypePack<,>).MakeGenericType(boxInt, boxLong);
        Assert.Equal(expectedAdapterPack, api.GetMethod("CallAdapter")!.Invoke(null, new object[] { goodAdapterInst, Activator.CreateInstance(expectedAdapterPack)! }));
        Assert.Throws<TypeLoadException>(() => LoadAndInit(asm, "BadAdapterConsumer"));

        // [B-5] Static TypedReference field via TypeProjection must be rejected (and non-byreflike instance field too; ref struct instance field allowed)
        Assert.Throws<TypeLoadException>(() => LoadAndInit(asm, "BadStaticTypedRef"));
        Assert.Throws<TypeLoadException>(() => LoadAndInit(asm, "BadInstanceTypedRef"));
        Type goodInstanceTypedRef = asm.GetType("GoodInstanceTypedRef", true)!;
        Assert.True(goodInstanceTypedRef.IsByRefLike);

        // [B-6] PackMap with __Canon shared generics (canonical receiver TypePack<__Canon, int> & canonical descriptor <PackMap><__Canon> with GAT)
        MethodInfo sharedReceiver = api.GetMethod("SharedReceiverPackMap")!;
        Assert.Equal(
            typeof(TypePack<,>).MakeGenericType(boxStr, boxInt),
            sharedReceiver.MakeGenericMethod(typeof(string)).Invoke(null, null));
        Assert.Equal(
            typeof(TypePack<,>).MakeGenericType(boxDef.MakeGenericType(typeof(object)), boxInt),
            sharedReceiver.MakeGenericMethod(typeof(object)).Invoke(null, null));

        Type refOwnerStr = asm.GetType("RefOwnerStr", true)!;
        Type refOwnerInt = asm.GetType("RefOwnerInt", true)!;
        Type refOwnerSpan = asm.GetType("RefOwnerSpan", true)!;
        MethodInfo sharedDesc = api.GetMethod("SharedCanonicalDescPackMap")!;
        Assert.Equal(typeof(TypePack<string>), sharedDesc.MakeGenericMethod(refOwnerStr).Invoke(null, null));
        Assert.Equal(typeof(RefTypePack<Span<int>>), sharedDesc.MakeGenericMethod(refOwnerSpan).Invoke(null, null));

        MethodInfo sharedDescRev = api.GetMethod("SharedCanonicalDescPackMapReverse")!;
        Assert.Equal(typeof(RefTypePack<Span<int>>), sharedDescRev.MakeGenericMethod(refOwnerSpan).Invoke(null, null));
        Assert.Equal(typeof(TypePack<string>), sharedDescRev.MakeGenericMethod(refOwnerStr).Invoke(null, null));

        // Array of TypeProjection under shared __Canon (TypeHandleContainsTypeProjection on SZArray MethodTable + negative cache hit)
        MethodInfo sharedArrayPackMap = api.GetMethod("SharedCanonicalArrayPackMap")!;
        Assert.Equal(typeof(TypePack<string[]>), sharedArrayPackMap.MakeGenericMethod(refOwnerStr).Invoke(null, null));
        Assert.Equal(typeof(TypePack<int[]>), sharedArrayPackMap.MakeGenericMethod(refOwnerInt).Invoke(null, null));
        GC.Collect();
        Assert.Equal(typeof(TypePack<string[]>), sharedArrayPackMap.MakeGenericMethod(refOwnerStr).Invoke(null, null));
        Assert.Equal(typeof(TypePack<int[]>), sharedArrayPackMap.MakeGenericMethod(refOwnerInt).Invoke(null, null));

        MethodInfo sharedArrayPackMapRev = api.GetMethod("SharedCanonicalArrayPackMapReverse")!;
        Assert.Equal(typeof(TypePack<int[]>), sharedArrayPackMapRev.MakeGenericMethod(refOwnerInt).Invoke(null, null));
        Assert.Equal(typeof(TypePack<string[]>), sharedArrayPackMapRev.MakeGenericMethod(refOwnerStr).Invoke(null, null));

        // Nested ExactType<__Canon>[] / ExactStruct<__Canon>[] generic argument dispatch (TypeHandleInvolvesExactGenericParam on array MethodTable)
        Type exactTypeDef = asm.GetType("ExactType`1", true)!;
        Type exactStructDef = asm.GetType("ExactStruct`1", true)!;
        MethodInfo sharedExactArrayDispatch = api.GetMethod("SharedCanonicalExactArrayDispatch")!;
        Assert.Equal(exactTypeDef.MakeGenericType(refOwnerStr).MakeArrayType(), sharedExactArrayDispatch.MakeGenericMethod(refOwnerStr).Invoke(null, null));
        Assert.Equal(exactTypeDef.MakeGenericType(refOwnerInt).MakeArrayType(), sharedExactArrayDispatch.MakeGenericMethod(refOwnerInt).Invoke(null, null));
        Assert.Equal(exactTypeDef.MakeGenericType(typeof(string)).MakeArrayType(), sharedExactArrayDispatch.MakeGenericMethod(typeof(string)).Invoke(null, null));

        MethodInfo sharedExactArrayHolder = api.GetMethod("SharedCanonicalExactArrayHolderDispatch")!;
        Assert.Equal(exactStructDef.MakeGenericType(refOwnerStr).MakeArrayType(), sharedExactArrayHolder.MakeGenericMethod(refOwnerStr).Invoke(null, null));
        Assert.Equal(exactStructDef.MakeGenericType(refOwnerInt).MakeArrayType(), sharedExactArrayHolder.MakeGenericMethod(refOwnerInt).Invoke(null, null));
        Assert.Equal(exactStructDef.MakeGenericType(typeof(object)).MakeArrayType(), sharedExactArrayHolder.MakeGenericMethod(typeof(object)).Invoke(null, null));

        // Derived interface GAT override dominance when base interface precedes derived interface in InterfaceImpl
        Type goodTagConsumer = asm.GetType("GoodTagConsumer", true)!;
        object goodTagInst = Activator.CreateInstance(goodTagConsumer)!;
        Assert.Equal(typeof(string), api.GetMethod("CallTagConsumer")!.Invoke(null, new object[] { goodTagInst, "ok" }));
        Assert.Throws<TypeLoadException>(() => LoadAndInit(asm, "BadTagConsumer"));

        // [NB-1] Abstract GAT self-comparison falls back to structural comparison when ownerModule == nullptr
        Type absSelfHolder = asm.GetType("AbstractSelfHolder", true)!;
        Assert.NotNull(absSelfHolder);

        // [B-1] Concurrent multi-threaded projection resolution stress test (CacheProjectionResult lock-order safety)
        Type[] concurrentArgs = new Type[]
        {
            typeof(int), typeof(long), typeof(short), typeof(byte),
            typeof(double), typeof(float), typeof(decimal), typeof(Guid),
            typeof(string), typeof(object), boxInt, boxLong,
        };
        const int threadCount = 8;
        using var barrier = new Barrier(threadCount);
        Exception? failure = null;
        Task[] tasks = new Task[threadCount];
        for (int t = 0; t < threadCount; t++)
        {
            int tid = t;
            tasks[t] = Task.Run(() =>
            {
                try
                {
                    barrier.SignalAndWait();
                    for (int round = 0; round < 20; round++)
                    {
                        Type arg = concurrentArgs[(tid + round) % concurrentArgs.Length];
                        Type expected = typeof(TypePack<,>).MakeGenericType(boxDef.MakeGenericType(arg), boxInt);
                        Type actual = (Type)sharedReceiver.MakeGenericMethod(arg).Invoke(null, null)!;
                        if (actual != expected)
                            throw new InvalidOperationException($"Mismatch: {actual} != {expected}");
                    }
                }
                catch (Exception ex)
                {
                    Volatile.Write(ref failure, ex);
                }
            });
        }
        Task.WaitAll(tasks);
        Assert.Null(failure);
    }

    private static void LoadAndInit(Assembly asm, string typeName)
    {
        Type t = asm.GetType(typeName, true)!;
        RuntimeHelpers.RunClassConstructor(t.TypeHandle);
    }

    private static Assembly BuildPackMapAndGatRegressionsAssembly()
    {
        var md = new MetadataBuilder();
        string name = "PackMapAndGatRegressions";
        md.AddModule(0, md.GetOrAddString(name + ".dll"), md.GetOrAddGuid(Guid.NewGuid()), default, default);
        md.AddAssembly(md.GetOrAddString(name), new Version(1, 0), default, default, default, default);

        var core = typeof(object).Assembly.GetName();
        var coreRef = md.AddAssemblyReference(md.GetOrAddString(core.Name!), core.Version!, default,
            md.GetOrAddBlob(core.GetPublicKeyToken()!), default, default);

        var objRef = md.AddTypeReference(coreRef, md.GetOrAddString("System"), md.GetOrAddString("Object"));
        var valueTypeRef = md.AddTypeReference(coreRef, md.GetOrAddString("System"), md.GetOrAddString("ValueType"));
        var typeRef = md.AddTypeReference(coreRef, md.GetOrAddString("System"), md.GetOrAddString("Type"));
        var rtHandleRef = md.AddTypeReference(coreRef, md.GetOrAddString("System"), md.GetOrAddString("RuntimeTypeHandle"));
        var spanRef = md.AddTypeReference(coreRef, md.GetOrAddString("System"), md.GetOrAddString("Span`1"));

        var csNs = md.GetOrAddString("System.Runtime.CompilerServices");
        var exactAttrRef = md.AddTypeReference(coreRef, csNs, md.GetOrAddString("ExactGenericParameterAttribute"));
        var assocAttrRef = md.AddTypeReference(coreRef, csNs, md.GetOrAddString("AssociatedTypeAttribute"));
        var bindingAttrRef = md.AddTypeReference(coreRef, csNs, md.GetOrAddString("AssociatedTypeBindingAttribute"));
        var byRefLikeAttrRef = md.AddTypeReference(coreRef, csNs, md.GetOrAddString("IsByRefLikeAttribute"));
        var projRef = md.AddTypeReference(coreRef, csNs, md.GetOrAddString("TypeProjection`2"));
        var packEmptyRef = md.AddTypeReference(coreRef, csNs, md.GetOrAddString("TypePackEmpty"));
        var pack1Ref = md.AddTypeReference(coreRef, csNs, md.GetOrAddString("TypePack`1"));
        var pack2Ref = md.AddTypeReference(coreRef, csNs, md.GetOrAddString("TypePack`2"));
        var refPack2Ref = md.AddTypeReference(coreRef, csNs, md.GetOrAddString("RefTypePack`2"));
        var ref1Ref = md.AddTypeReference(coreRef, csNs, md.GetOrAddString("Ref`1"));

        var voidCtorSig = md.GetOrAddBlob(new byte[] { 0x20, 0, 1 });
        var objCtor = md.AddMemberReference(objRef, md.GetOrAddString(".ctor"), voidCtorSig);
        var exactAttrCtor = md.AddMemberReference(exactAttrRef, md.GetOrAddString(".ctor"), voidCtorSig);
        var bindingAttrCtor = md.AddMemberReference(bindingAttrRef, md.GetOrAddString(".ctor"), voidCtorSig);
        var byRefLikeAttrCtor = md.AddMemberReference(byRefLikeAttrRef, md.GetOrAddString(".ctor"), voidCtorSig);
        var assocAttrCtor = md.AddMemberReference(assocAttrRef, md.GetOrAddString(".ctor"),
            md.GetOrAddBlob(new byte[] { 0x20, 4, 1, 0x0E, 0x08, 0x02, 0x08 }));

        var getTypeFromHandleSig = new BlobBuilder();
        new BlobEncoder(getTypeFromHandleSig).MethodSignature().Parameters(
            1,
            r => r.Type().Type(typeRef, isValueType: false),
            p => p.AddParameter().Type().Type(rtHandleRef, isValueType: true));
        var getTypeFromHandle = md.AddMemberReference(typeRef, md.GetOrAddString("GetTypeFromHandle"), md.GetOrAddBlob(getTypeFromHandleSig));

        var il = new BlobBuilder();
        var bodies = new MethodBodyStreamEncoder(il);

        var throwNullIl = new InstructionEncoder(new BlobBuilder());
        throwNullIl.OpCode(ILOpCode.Ldnull);
        throwNullIl.OpCode(ILOpCode.Throw);
        int throwNullBody = bodies.AddMethodBody(throwNullIl);

        var defaultCtorIl = new InstructionEncoder(new BlobBuilder());
        defaultCtorIl.OpCode(ILOpCode.Ldarg_0);
        defaultCtorIl.Call(objCtor);
        defaultCtorIl.OpCode(ILOpCode.Ret);
        int defaultCtorBody = bodies.AddMethodBody(defaultCtorIl);

        var retZeroIl = new InstructionEncoder(new BlobBuilder());
        retZeroIl.LoadConstantI4(0);
        retZeroIl.OpCode(ILOpCode.Ret);
        int retZeroBody = bodies.AddMethodBody(retZeroIl);

        var retVoidIl = new InstructionEncoder(new BlobBuilder());
        retVoidIl.OpCode(ILOpCode.Ret);
        int retVoidBody = bodies.AddMethodBody(retVoidIl);

        var nextParam = MetadataTokens.ParameterHandle(1);
        var emptyAttrBlob = md.GetOrAddBlob(new byte[] { 1, 0, 0, 0 });
        var genericParams = new List<(EntityHandle Owner, ushort Index, string Name, bool Exact, EntityHandle Constraint)>();

        TypeDefinitionHandle addType(string typeName, TypeAttributes attrs, EntityHandle parent) =>
            md.AddTypeDefinition(attrs, default, md.GetOrAddString(typeName), parent,
                MetadataTokens.FieldDefinitionHandle(md.GetRowCount(TableIndex.Field) + 1),
                MetadataTokens.MethodDefinitionHandle(md.GetRowCount(TableIndex.MethodDef) + 1));

        void addDefaultCtor() =>
            md.AddMethodDefinition(
                MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName,
                0, md.GetOrAddString(".ctor"), voidCtorSig, defaultCtorBody, nextParam);

        void addAssocAttr(EntityHandle descHandle, string assocName, int arity)
        {
            var blob = new BlobBuilder();
            blob.WriteUInt16(1);
            blob.WriteSerializedString(assocName);
            blob.WriteInt32(arity);
            blob.WriteBoolean(true);
            blob.WriteInt32(0);
            md.AddCustomAttribute(descHandle, assocAttrCtor, md.GetOrAddBlob(blob));
        }

        int makeTypeOfBody(EntityHandle typeToken)
        {
            var enc = new InstructionEncoder(new BlobBuilder());
            enc.OpCode(ILOpCode.Ldtoken);
            enc.Token(typeToken);
            enc.Call(getTypeFromHandle);
            enc.OpCode(ILOpCode.Ret);
            return bodies.AddMethodBody(enc);
        }

        TypeSpecificationHandle addTypeSpec(Action<SignatureTypeEncoder> encode)
        {
            var b = new BlobBuilder();
            encode(new BlobEncoder(b).TypeSpecificationSignature());
            return md.AddTypeSpecification(md.GetOrAddBlob(b));
        }

        MethodDefinitionHandle addPackMapMethod(Action<SignatureTypeEncoder> encodeRet)
        {
            var b = new BlobBuilder();
            new BlobEncoder(b).MethodSignature(genericParameterCount: 1).Parameters(0, r => encodeRet(r.Type()), _ => { });
            var mh = md.AddMethodDefinition(
                MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.SpecialName | MethodAttributes.HideBySig,
                0, md.GetOrAddString("Project"), md.GetOrAddBlob(b), throwNullBody, nextParam);
            md.AddCustomAttribute(mh, bindingAttrCtor, emptyAttrBlob);
            genericParams.Add((mh, 0, "TElem", false, default));
            return mh;
        }

        MethodDefinitionHandle addGatBinding(string bindName, int gatArity, Action<SignatureTypeEncoder> encodeRet, Action<SignatureTypeEncoder> encodeParamDesc)
        {
            var b = new BlobBuilder();
            new BlobEncoder(b).MethodSignature(genericParameterCount: gatArity).Parameters(
                1,
                r => encodeRet(r.Type()),
                p => encodeParamDesc(p.AddParameter().Type()));
            var mh = md.AddMethodDefinition(
                MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.SpecialName | MethodAttributes.HideBySig,
                0, md.GetOrAddString(bindName), md.GetOrAddBlob(b), throwNullBody, nextParam);
            md.AddCustomAttribute(mh, bindingAttrCtor, emptyAttrBlob);
            for (ushort i = 0; i < gatArity; i++)
                genericParams.Add((mh, i, "TArg" + i, false, default));
            return mh;
        }

        void addVoidField(string fieldName, FieldAttributes attrs, Action<SignatureTypeEncoder> encodeType)
        {
            var b = new BlobBuilder();
            encodeType(new BlobEncoder(b).FieldSignature());
            md.AddFieldDefinition(attrs, md.GetOrAddString(fieldName), md.GetOrAddBlob(b));
        }

        const MethodAttributes IfaceMethodAttrs = MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.Abstract | MethodAttributes.HideBySig | MethodAttributes.NewSlot;
        const MethodAttributes ImplMethodAttrs = MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.Final | MethodAttributes.HideBySig | MethodAttributes.NewSlot;

        addType("<Module>", 0, default);

        // Helper structs: Pair`2<T1, T2>, Box`1<T>
        var pairType = addType("Pair`2", TypeAttributes.Public | TypeAttributes.Sealed | TypeAttributes.SequentialLayout, valueTypeRef);
        addVoidField("First", FieldAttributes.Public, t => t.GenericTypeParameter(0));
        addVoidField("Second", FieldAttributes.Public, t => t.GenericTypeParameter(1));
        genericParams.Add((pairType, 0, "T1", false, default));
        genericParams.Add((pairType, 1, "T2", false, default));

        var boxType = addType("Box`1", TypeAttributes.Public | TypeAttributes.Sealed | TypeAttributes.SequentialLayout, valueTypeRef);
        addVoidField("Value", FieldAttributes.Public, t => t.GenericTypeParameter(0));
        genericParams.Add((boxType, 0, "T", false, default));

        // ============================================================
        // [B-2a] IFoo`1<Ts>.Bar<U>(TypeProjection<Ts, <PackMap>Pair<U>>)
        // ============================================================
        var packMapPair = addType("<PackMap>Pair`1", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        genericParams.Add((packMapPair, 0, "TOuter", false, default));
        addPackMapMethod(t =>
        {
            var inst = t.GenericInstantiation(pairType, 2, isValueType: true);
            inst.AddArgument().GenericTypeParameter(0);
            inst.AddArgument().GenericMethodTypeParameter(0);
        });

        var iFoo = addType("IFoo`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        genericParams.Add((iFoo, 0, "Ts", false, default));
        var iFooBarSig = new BlobBuilder();
        new BlobEncoder(iFooBarSig).MethodSignature(genericParameterCount: 1, isInstanceMethod: true).Parameters(
            1,
            r => r.Type().Type(typeRef, isValueType: false),
            p =>
            {
                var proj = p.AddParameter().Type().GenericInstantiation(projRef, 2, isValueType: true);
                proj.AddArgument().GenericTypeParameter(0);
                proj.AddArgument().GenericInstantiation(packMapPair, 1, isValueType: false).AddArgument().GenericMethodTypeParameter(0);
            });
        var iFooBarSigBlob = md.GetOrAddBlob(iFooBarSig);
        var iFooBar = md.AddMethodDefinition(IfaceMethodAttrs, 0, md.GetOrAddString("Bar"), iFooBarSigBlob, -1, nextParam);
        genericParams.Add((iFooBar, 0, "U", false, default));

        var iFooIntLongSpec = addTypeSpec(t =>
        {
            var inst = t.GenericInstantiation(iFoo, 1, isValueType: false);
            var pk = inst.AddArgument().GenericInstantiation(pack2Ref, 2, isValueType: true);
            pk.AddArgument().Int32();
            pk.AddArgument().Int64();
        });

        var goodFooArgSpec = addTypeSpec(t =>
        {
            var pk = t.GenericInstantiation(pack2Ref, 2, isValueType: true);
            var p1 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
            p1.AddArgument().GenericMethodTypeParameter(0);
            p1.AddArgument().Int32();
            var p2 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
            p2.AddArgument().GenericMethodTypeParameter(0);
            p2.AddArgument().Int64();
        });

        var goodFoo = addType("GoodFoo", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(goodFoo, iFooIntLongSpec);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(genericParameterCount: 1, isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    var pk = p.AddParameter().Type().GenericInstantiation(pack2Ref, 2, isValueType: true);
                    var p1 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
                    p1.AddArgument().GenericMethodTypeParameter(0);
                    p1.AddArgument().Int32();
                    var p2 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
                    p2.AddArgument().GenericMethodTypeParameter(0);
                    p2.AddArgument().Int64();
                });
            var m = md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Bar"), md.GetOrAddBlob(sig), makeTypeOfBody(goodFooArgSpec), nextParam);
            genericParams.Add((m, 0, "U", false, default));
        }

        var evilFoo = addType("EvilFoo", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(evilFoo, iFooIntLongSpec);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(genericParameterCount: 1, isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    var pk = p.AddParameter().Type().GenericInstantiation(pack2Ref, 2, isValueType: true);
                    var p1 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
                    p1.AddArgument().Int32();
                    p1.AddArgument().Int32();
                    var p2 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
                    p2.AddArgument().Int64();
                    p2.AddArgument().Int64();
                });
            var m = md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Bar"), md.GetOrAddBlob(sig), makeTypeOfBody(goodFooArgSpec), nextParam);
            genericParams.Add((m, 0, "U", false, default));
        }

        // ============================================================
        // [B-2b] Generic GAT owner GatImpl<!!0> with gatArity > 0
        // ============================================================
        var iGatOwner = addType("IGatOwner`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        genericParams.Add((iGatOwner, 0, "<Self>", true, default));
        var gatMakePairDesc = addType("<Assoc>0_MakePair`2", TypeAttributes.NestedPublic | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        md.AddNestedType(gatMakePairDesc, iGatOwner);
        genericParams.Add((gatMakePairDesc, 0, "<Self>", false, default));
        genericParams.Add((gatMakePairDesc, 1, "TArg", false, default));
        addAssocAttr(gatMakePairDesc, "MakePair", 1);

        var gatImpl = addType("GatImpl`1", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        genericParams.Add((gatImpl, 0, "T", false, default));
        md.AddInterfaceImplementation(gatImpl, addTypeSpec(t =>
        {
            t.GenericInstantiation(iGatOwner, 1, isValueType: false)
                .AddArgument().GenericInstantiation(gatImpl, 1, isValueType: false).AddArgument().GenericTypeParameter(0);
        }));
        addGatBinding("<AssociatedType>0_MakePair", 1,
            r =>
            {
                var inst = r.GenericInstantiation(pairType, 2, isValueType: true);
                inst.AddArgument().GenericTypeParameter(0);
                inst.AddArgument().GenericMethodTypeParameter(0);
            },
            p =>
            {
                var inst = p.GenericInstantiation(gatMakePairDesc, 2, isValueType: false);
                inst.AddArgument().GenericInstantiation(gatImpl, 1, isValueType: false).AddArgument().GenericTypeParameter(0);
                inst.AddArgument().GenericMethodTypeParameter(0);
            });

        var iGatConsumer = addType("IGatConsumer", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        var iGatUseSig = new BlobBuilder();
        new BlobEncoder(iGatUseSig).MethodSignature(genericParameterCount: 1, isInstanceMethod: true).Parameters(
            1,
            r => r.Type().Type(typeRef, isValueType: false),
            p =>
            {
                var proj = p.AddParameter().Type().GenericInstantiation(projRef, 2, isValueType: true);
                proj.AddArgument().GenericInstantiation(gatImpl, 1, isValueType: false).AddArgument().GenericMethodTypeParameter(0);
                var d = proj.AddArgument().GenericInstantiation(gatMakePairDesc, 2, isValueType: false);
                d.AddArgument().GenericInstantiation(gatImpl, 1, isValueType: false).AddArgument().GenericMethodTypeParameter(0);
                d.AddArgument().Int32();
            });
        var iGatUseSigBlob = md.GetOrAddBlob(iGatUseSig);
        var iGatUse = md.AddMethodDefinition(IfaceMethodAttrs, 0, md.GetOrAddString("Use"), iGatUseSigBlob, -1, nextParam);
        genericParams.Add((iGatUse, 0, "U", false, default));

        var goodGatArgSpec = addTypeSpec(t =>
        {
            var inst = t.GenericInstantiation(pairType, 2, isValueType: true);
            inst.AddArgument().GenericMethodTypeParameter(0);
            inst.AddArgument().Int32();
        });

        var goodGatConsumer = addType("GoodGatConsumer", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(goodGatConsumer, iGatConsumer);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(genericParameterCount: 1, isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    var inst = p.AddParameter().Type().GenericInstantiation(pairType, 2, isValueType: true);
                    inst.AddArgument().GenericMethodTypeParameter(0);
                    inst.AddArgument().Int32();
                });
            var m = md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Use"), md.GetOrAddBlob(sig), makeTypeOfBody(goodGatArgSpec), nextParam);
            genericParams.Add((m, 0, "U", false, default));
        }

        var evilGatConsumer = addType("EvilGatConsumer", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(evilGatConsumer, iGatConsumer);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(genericParameterCount: 1, isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    var inst = p.AddParameter().Type().GenericInstantiation(pairType, 2, isValueType: true);
                    inst.AddArgument().Int32();
                    inst.AddArgument().Int32();
                });
            var m = md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Use"), md.GetOrAddBlob(sig), makeTypeOfBody(goodGatArgSpec), nextParam);
            genericParams.Add((m, 0, "U", false, default));
        }

        // ============================================================
        // [B-3.1] Nested PackMap & GAT-returning-pack & RefTypePack
        // ============================================================
        var packMapBox = addType("<PackMap>Box", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        addPackMapMethod(t => t.GenericInstantiation(boxType, 1, isValueType: true).AddArgument().GenericMethodTypeParameter(0));

        var packMapPairByte = addType("<PackMap>PairByte", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        addPackMapMethod(t =>
        {
            var inst = t.GenericInstantiation(pairType, 2, isValueType: true);
            inst.AddArgument().GenericMethodTypeParameter(0);
            inst.AddArgument().Byte();
        });

        var packMapRefWrap = addType("<PackMap>RefWrap", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        addPackMapMethod(t => t.GenericInstantiation(ref1Ref, 1, isValueType: true).AddArgument().GenericMethodTypeParameter(0));

        var iNestedPack = addType("INestedPack`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        genericParams.Add((iNestedPack, 0, "Ts", false, default));
        var iNestedTakeSig = new BlobBuilder();
        new BlobEncoder(iNestedTakeSig).MethodSignature(isInstanceMethod: true).Parameters(
            1,
            r => r.Type().Type(typeRef, isValueType: false),
            p =>
            {
                var outer = p.AddParameter().Type().GenericInstantiation(projRef, 2, isValueType: true);
                var inner = outer.AddArgument().GenericInstantiation(projRef, 2, isValueType: true);
                inner.AddArgument().GenericTypeParameter(0);
                inner.AddArgument().Type(packMapBox, isValueType: false);
                outer.AddArgument().Type(packMapPairByte, isValueType: false);
            });
        var iNestedTakeSigBlob = md.GetOrAddBlob(iNestedTakeSig);
        md.AddMethodDefinition(IfaceMethodAttrs, 0, md.GetOrAddString("Take"), iNestedTakeSigBlob, -1, nextParam);

        var iNestedIntStrSpec = addTypeSpec(t =>
        {
            var pk = t.GenericInstantiation(iNestedPack, 1, isValueType: false).AddArgument().GenericInstantiation(pack2Ref, 2, isValueType: true);
            pk.AddArgument().Int32();
            pk.AddArgument().String();
        });

        var expectedNestedPackSpec = addTypeSpec(t =>
        {
            var pk = t.GenericInstantiation(pack2Ref, 2, isValueType: true);
            var p1 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
            p1.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int32();
            p1.AddArgument().Byte();
            var p2 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
            p2.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().String();
            p2.AddArgument().Byte();
        });

        var goodNestedPack = addType("GoodNestedPack", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(goodNestedPack, iNestedIntStrSpec);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    var pk = p.AddParameter().Type().GenericInstantiation(pack2Ref, 2, isValueType: true);
                    var p1 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
                    p1.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int32();
                    p1.AddArgument().Byte();
                    var p2 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
                    p2.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().String();
                    p2.AddArgument().Byte();
                });
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Take"), md.GetOrAddBlob(sig), makeTypeOfBody(expectedNestedPackSpec), nextParam);
        }

        var badNestedPack = addType("BadNestedPack", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(badNestedPack, iNestedIntStrSpec);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    var pk = p.AddParameter().Type().GenericInstantiation(pack2Ref, 2, isValueType: true);
                    var p1 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
                    p1.AddArgument().Int32();
                    p1.AddArgument().Byte();
                    var p2 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
                    p2.AddArgument().String();
                    p2.AddArgument().Byte();
                });
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Take"), md.GetOrAddBlob(sig), makeTypeOfBody(expectedNestedPackSpec), nextParam);
        }

        var iNestedEmptySpec = addTypeSpec(t =>
        {
            t.GenericInstantiation(iNestedPack, 1, isValueType: false).AddArgument().Type(packEmptyRef, isValueType: true);
        });

        var goodNestedEmpty = addType("GoodNestedEmpty", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(goodNestedEmpty, iNestedEmptySpec);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p => p.AddParameter().Type().Type(packEmptyRef, isValueType: true));
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Take"), md.GetOrAddBlob(sig), makeTypeOfBody(packEmptyRef), nextParam);
        }

        // GAT-returning-pack: ..Box<PackProvider.Pack>
        var iHasPack = addType("IHasPack`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        genericParams.Add((iHasPack, 0, "<Self>", true, default));
        var packGatDesc = addType("<Assoc>0_Pack`1", TypeAttributes.NestedPublic | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        md.AddNestedType(packGatDesc, iHasPack);
        genericParams.Add((packGatDesc, 0, "<Self>", false, default));
        addAssocAttr(packGatDesc, "Pack", 0);

        var packProvider = addType("PackProvider", TypeAttributes.Public | TypeAttributes.Sealed | TypeAttributes.SequentialLayout, valueTypeRef);
        md.AddInterfaceImplementation(packProvider, addTypeSpec(t => t.GenericInstantiation(iHasPack, 1, isValueType: false).AddArgument().Type(packProvider, isValueType: true)));
        addGatBinding("<AssociatedType>0_Pack", 0,
            r =>
            {
                var pk = r.GenericInstantiation(pack2Ref, 2, isValueType: true);
                pk.AddArgument().Int32();
                pk.AddArgument().Int64();
            },
            p => p.GenericInstantiation(packGatDesc, 1, isValueType: false).AddArgument().Type(packProvider, isValueType: true));

        var iGatPackConsumer = addType("IGatPackConsumer`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        genericParams.Add((iGatPackConsumer, 0, "TOwner", false, default));
        var iGatPackTakeSig = new BlobBuilder();
        new BlobEncoder(iGatPackTakeSig).MethodSignature(isInstanceMethod: true).Parameters(
            1,
            r => r.Type().Type(typeRef, isValueType: false),
            p =>
            {
                var outer = p.AddParameter().Type().GenericInstantiation(projRef, 2, isValueType: true);
                var inner = outer.AddArgument().GenericInstantiation(projRef, 2, isValueType: true);
                inner.AddArgument().GenericTypeParameter(0);
                inner.AddArgument().GenericInstantiation(packGatDesc, 1, isValueType: false).AddArgument().GenericTypeParameter(0);
                outer.AddArgument().Type(packMapBox, isValueType: false);
            });
        var iGatPackTakeSigBlob = md.GetOrAddBlob(iGatPackTakeSig);
        md.AddMethodDefinition(IfaceMethodAttrs, 0, md.GetOrAddString("Take"), iGatPackTakeSigBlob, -1, nextParam);

        var iGatPackProviderSpec = addTypeSpec(t => t.GenericInstantiation(iGatPackConsumer, 1, isValueType: false).AddArgument().Type(packProvider, isValueType: true));
        var boxIntLongPackSpec = addTypeSpec(t =>
        {
            var pk = t.GenericInstantiation(pack2Ref, 2, isValueType: true);
            pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int32();
            pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int64();
        });

        var goodGatPack = addType("GoodGatPack", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(goodGatPack, iGatPackProviderSpec);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    var pk = p.AddParameter().Type().GenericInstantiation(pack2Ref, 2, isValueType: true);
                    pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int32();
                    pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int64();
                });
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Take"), md.GetOrAddBlob(sig), makeTypeOfBody(boxIntLongPackSpec), nextParam);
        }

        var badGatPack = addType("BadGatPack", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(badGatPack, iGatPackProviderSpec);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    var pk = p.AddParameter().Type().GenericInstantiation(pack2Ref, 2, isValueType: true);
                    pk.AddArgument().Int32();
                    pk.AddArgument().Int64();
                });
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Take"), md.GetOrAddBlob(sig), makeTypeOfBody(boxIntLongPackSpec), nextParam);
        }

        // Nested PackMap with Ref<T> -> RefTypePack vs TypePack rejection
        var iNestedRefPack = addType("INestedRefPack`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        genericParams.Add((iNestedRefPack, 0, "Ts", false, default));
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Int32(),
                p =>
                {
                    var outer = p.AddParameter().Type().GenericInstantiation(projRef, 2, isValueType: true);
                    var inner = outer.AddArgument().GenericInstantiation(projRef, 2, isValueType: true);
                    inner.AddArgument().GenericTypeParameter(0);
                    inner.AddArgument().Type(packMapBox, isValueType: false);
                    outer.AddArgument().Type(packMapRefWrap, isValueType: false);
                });
            md.AddMethodDefinition(IfaceMethodAttrs, 0, md.GetOrAddString("Check"), md.GetOrAddBlob(sig), -1, nextParam);
        }
        var iNestedRefIntLongSpec = addTypeSpec(t =>
        {
            var pk = t.GenericInstantiation(iNestedRefPack, 1, isValueType: false).AddArgument().GenericInstantiation(pack2Ref, 2, isValueType: true);
            pk.AddArgument().Int32();
            pk.AddArgument().Int64();
        });

        var goodNestedRefPack = addType("GoodNestedRefPack", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(goodNestedRefPack, iNestedRefIntLongSpec);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Int32(),
                p =>
                {
                    var pk = p.AddParameter().Type().GenericInstantiation(refPack2Ref, 2, isValueType: true);
                    pk.AddArgument().GenericInstantiation(ref1Ref, 1, isValueType: true).AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int32();
                    pk.AddArgument().GenericInstantiation(ref1Ref, 1, isValueType: true).AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int64();
                });
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Check"), md.GetOrAddBlob(sig), retZeroBody, nextParam);
        }

        var badNestedRefPack = addType("BadNestedRefPack", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(badNestedRefPack, iNestedRefIntLongSpec);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Int32(),
                p =>
                {
                    var pk = p.AddParameter().Type().GenericInstantiation(pack2Ref, 2, isValueType: true);
                    pk.AddArgument().GenericInstantiation(ref1Ref, 1, isValueType: true).AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int32();
                    pk.AddArgument().GenericInstantiation(ref1Ref, 1, isValueType: true).AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int64();
                });
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Check"), md.GetOrAddBlob(sig), retZeroBody, nextParam);
        }

        // ============================================================
        // [B-3.2] Non-generic GAT (gatArity == 0) on generic derived receiver inside PackMap
        // ============================================================
        var iHasRow = addType("IHasRow`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        genericParams.Add((iHasRow, 0, "<Self>", true, default));
        var rowDesc = addType("<Assoc>0_Row`1", TypeAttributes.NestedPublic | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        md.AddNestedType(rowDesc, iHasRow);
        genericParams.Add((rowDesc, 0, "<Self>", false, default));
        addAssocAttr(rowDesc, "Row", 0);

        var baseRowWrapper = addType("BaseRowWrapper`1", TypeAttributes.Public, objRef);
        genericParams.Add((baseRowWrapper, 0, "T", false, default));
        md.AddInterfaceImplementation(baseRowWrapper, addTypeSpec(t =>
        {
            t.GenericInstantiation(iHasRow, 1, isValueType: false)
                .AddArgument().GenericInstantiation(baseRowWrapper, 1, isValueType: false).AddArgument().GenericTypeParameter(0);
        }));
        addGatBinding("<AssociatedType>0_Row", 0,
            r => r.GenericInstantiation(boxType, 1, isValueType: true).AddArgument().GenericTypeParameter(0),
            p => p.GenericInstantiation(rowDesc, 1, isValueType: false)
                .AddArgument().GenericInstantiation(baseRowWrapper, 1, isValueType: false).AddArgument().GenericTypeParameter(0));

        var baseRowWrapperOfVar0 = addTypeSpec(t => t.GenericInstantiation(baseRowWrapper, 1, isValueType: false).AddArgument().GenericTypeParameter(0));
        var derivedRowWrapper = addType("DerivedRowWrapper`1", TypeAttributes.Public | TypeAttributes.Sealed, baseRowWrapperOfVar0);
        genericParams.Add((derivedRowWrapper, 0, "T", false, default));

        var packMapRow = addType("<PackMap>Row", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        addPackMapMethod(t =>
        {
            var proj = t.GenericInstantiation(projRef, 2, isValueType: true);
            proj.AddArgument().GenericInstantiation(derivedRowWrapper, 1, isValueType: false).AddArgument().GenericMethodTypeParameter(0);
            proj.AddArgument().GenericInstantiation(rowDesc, 1, isValueType: false)
                .AddArgument().GenericInstantiation(derivedRowWrapper, 1, isValueType: false).AddArgument().GenericMethodTypeParameter(0);
        });

        var iRowConsumer = addType("IRowConsumer`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        genericParams.Add((iRowConsumer, 0, "Ts", false, default));
        var iRowTakeSig = new BlobBuilder();
        new BlobEncoder(iRowTakeSig).MethodSignature(isInstanceMethod: true).Parameters(
            1,
            r => r.Type().Type(typeRef, isValueType: false),
            p =>
            {
                var proj = p.AddParameter().Type().GenericInstantiation(projRef, 2, isValueType: true);
                proj.AddArgument().GenericTypeParameter(0);
                proj.AddArgument().Type(packMapRow, isValueType: false);
            });
        var iRowTakeSigBlob = md.GetOrAddBlob(iRowTakeSig);
        md.AddMethodDefinition(IfaceMethodAttrs, 0, md.GetOrAddString("Take"), iRowTakeSigBlob, -1, nextParam);

        var iRowIntStrSpec = addTypeSpec(t =>
        {
            var pk = t.GenericInstantiation(iRowConsumer, 1, isValueType: false).AddArgument().GenericInstantiation(pack2Ref, 2, isValueType: true);
            pk.AddArgument().Int32();
            pk.AddArgument().String();
        });
        var boxIntStrPackSpec = addTypeSpec(t =>
        {
            var pk = t.GenericInstantiation(pack2Ref, 2, isValueType: true);
            pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int32();
            pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().String();
        });

        var goodRowConsumer = addType("GoodRowConsumer", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(goodRowConsumer, iRowIntStrSpec);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    var pk = p.AddParameter().Type().GenericInstantiation(pack2Ref, 2, isValueType: true);
                    pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int32();
                    pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().String();
                });
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Take"), md.GetOrAddBlob(sig), makeTypeOfBody(boxIntStrPackSpec), nextParam);
        }

        var badRowConsumer = addType("BadRowConsumer", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(badRowConsumer, iRowIntStrSpec);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    var pk = p.AddParameter().Type().GenericInstantiation(pack2Ref, 2, isValueType: true);
                    pk.AddArgument().Int32();
                    pk.AddArgument().String();
                });
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Take"), md.GetOrAddBlob(sig), makeTypeOfBody(boxIntStrPackSpec), nextParam);
        }

        // ============================================================
        // [B-3.3] Generic-interface GAT (nonSelfIfaceArity > 0) inside PackMap
        // ============================================================
        var iConv = addType("IConvertible`2", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        genericParams.Add((iConv, 0, "TArg", false, default));
        genericParams.Add((iConv, 1, "<Self>", true, default));
        var convOutDesc = addType("<Assoc>0_Out`2", TypeAttributes.NestedPublic | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        md.AddNestedType(convOutDesc, iConv);
        genericParams.Add((convOutDesc, 0, "TArg", false, default));
        genericParams.Add((convOutDesc, 1, "<Self>", false, default));
        addAssocAttr(convOutDesc, "Out", 0);

        var multiConv = addType("MultiConv", TypeAttributes.Public | TypeAttributes.Sealed | TypeAttributes.SequentialLayout, valueTypeRef);
        md.AddInterfaceImplementation(multiConv, addTypeSpec(t =>
        {
            var inst = t.GenericInstantiation(iConv, 2, isValueType: false);
            inst.AddArgument().Int32();
            inst.AddArgument().Type(multiConv, isValueType: true);
        }));
        md.AddInterfaceImplementation(multiConv, addTypeSpec(t =>
        {
            var inst = t.GenericInstantiation(iConv, 2, isValueType: false);
            inst.AddArgument().Int64();
            inst.AddArgument().Type(multiConv, isValueType: true);
        }));
        addGatBinding("<AssociatedType>0_Out_Int", 0,
            r => r.String(),
            p =>
            {
                var inst = p.GenericInstantiation(convOutDesc, 2, isValueType: false);
                inst.AddArgument().Int32();
                inst.AddArgument().Type(multiConv, isValueType: true);
            });
        addGatBinding("<AssociatedType>0_Out_Long", 0,
            r => r.Double(),
            p =>
            {
                var inst = p.GenericInstantiation(convOutDesc, 2, isValueType: false);
                inst.AddArgument().Int64();
                inst.AddArgument().Type(multiConv, isValueType: true);
            });

        var genericAdapter = addType("GenericAdapter`1", TypeAttributes.Public | TypeAttributes.Sealed | TypeAttributes.SequentialLayout, valueTypeRef);
        genericParams.Add((genericAdapter, 0, "T", false, default));
        md.AddInterfaceImplementation(genericAdapter, addTypeSpec(t =>
        {
            var inst = t.GenericInstantiation(iConv, 2, isValueType: false);
            inst.AddArgument().GenericTypeParameter(0);
            inst.AddArgument().GenericInstantiation(genericAdapter, 1, isValueType: true).AddArgument().GenericTypeParameter(0);
        }));
        addGatBinding("<AssociatedType>0_Out", 0,
            r => r.GenericInstantiation(boxType, 1, isValueType: true).AddArgument().GenericTypeParameter(0),
            p =>
            {
                var inst = p.GenericInstantiation(convOutDesc, 2, isValueType: false);
                inst.AddArgument().GenericTypeParameter(0);
                inst.AddArgument().GenericInstantiation(genericAdapter, 1, isValueType: true).AddArgument().GenericTypeParameter(0);
            });

        var packMapMultiConv = addType("<PackMap>MultiConv", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        addPackMapMethod(t =>
        {
            var proj = t.GenericInstantiation(projRef, 2, isValueType: true);
            proj.AddArgument().Type(multiConv, isValueType: true);
            var d = proj.AddArgument().GenericInstantiation(convOutDesc, 2, isValueType: false);
            d.AddArgument().GenericMethodTypeParameter(0);
            d.AddArgument().Type(multiConv, isValueType: true);
        });

        var packMapAdapter = addType("<PackMap>GenericAdapter", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        addPackMapMethod(t =>
        {
            var proj = t.GenericInstantiation(projRef, 2, isValueType: true);
            proj.AddArgument().GenericInstantiation(genericAdapter, 1, isValueType: true).AddArgument().GenericMethodTypeParameter(0);
            var d = proj.AddArgument().GenericInstantiation(convOutDesc, 2, isValueType: false);
            d.AddArgument().GenericMethodTypeParameter(0);
            d.AddArgument().GenericInstantiation(genericAdapter, 1, isValueType: true).AddArgument().GenericMethodTypeParameter(0);
        });

        var iMultiConvConsumer = addType("IMultiConvConsumer`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        genericParams.Add((iMultiConvConsumer, 0, "Ts", false, default));
        var iMultiConvTakeSig = new BlobBuilder();
        new BlobEncoder(iMultiConvTakeSig).MethodSignature(isInstanceMethod: true).Parameters(
            1,
            r => r.Type().Type(typeRef, isValueType: false),
            p =>
            {
                var proj = p.AddParameter().Type().GenericInstantiation(projRef, 2, isValueType: true);
                proj.AddArgument().GenericTypeParameter(0);
                proj.AddArgument().Type(packMapMultiConv, isValueType: false);
            });
        var iMultiConvTakeSigBlob = md.GetOrAddBlob(iMultiConvTakeSig);
        md.AddMethodDefinition(IfaceMethodAttrs, 0, md.GetOrAddString("Take"), iMultiConvTakeSigBlob, -1, nextParam);

        var iMultiConvIntLongSpec = addTypeSpec(t =>
        {
            var pk = t.GenericInstantiation(iMultiConvConsumer, 1, isValueType: false).AddArgument().GenericInstantiation(pack2Ref, 2, isValueType: true);
            pk.AddArgument().Int32();
            pk.AddArgument().Int64();
        });
        var strDblPackSpec = addTypeSpec(t =>
        {
            var pk = t.GenericInstantiation(pack2Ref, 2, isValueType: true);
            pk.AddArgument().String();
            pk.AddArgument().Double();
        });

        var goodMultiConv = addType("GoodMultiConvConsumer", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(goodMultiConv, iMultiConvIntLongSpec);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    var pk = p.AddParameter().Type().GenericInstantiation(pack2Ref, 2, isValueType: true);
                    pk.AddArgument().String();
                    pk.AddArgument().Double();
                });
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Take"), md.GetOrAddBlob(sig), makeTypeOfBody(strDblPackSpec), nextParam);
        }

        var badMultiConv = addType("BadMultiConvConsumer", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(badMultiConv, iMultiConvIntLongSpec);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    var pk = p.AddParameter().Type().GenericInstantiation(pack2Ref, 2, isValueType: true);
                    pk.AddArgument().Double();
                    pk.AddArgument().String();
                });
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Take"), md.GetOrAddBlob(sig), makeTypeOfBody(strDblPackSpec), nextParam);
        }

        var iAdapterConsumer = addType("IAdapterConsumer`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        genericParams.Add((iAdapterConsumer, 0, "Ts", false, default));
        var iAdapterTakeSig = new BlobBuilder();
        new BlobEncoder(iAdapterTakeSig).MethodSignature(isInstanceMethod: true).Parameters(
            1,
            r => r.Type().Type(typeRef, isValueType: false),
            p =>
            {
                var proj = p.AddParameter().Type().GenericInstantiation(projRef, 2, isValueType: true);
                proj.AddArgument().GenericTypeParameter(0);
                proj.AddArgument().Type(packMapAdapter, isValueType: false);
            });
        var iAdapterTakeSigBlob = md.GetOrAddBlob(iAdapterTakeSig);
        md.AddMethodDefinition(IfaceMethodAttrs, 0, md.GetOrAddString("Take"), iAdapterTakeSigBlob, -1, nextParam);

        var iAdapterIntLongSpec = addTypeSpec(t =>
        {
            var pk = t.GenericInstantiation(iAdapterConsumer, 1, isValueType: false).AddArgument().GenericInstantiation(pack2Ref, 2, isValueType: true);
            pk.AddArgument().Int32();
            pk.AddArgument().Int64();
        });

        var goodAdapterConsumer = addType("GoodAdapterConsumer", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(goodAdapterConsumer, iAdapterIntLongSpec);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    var pk = p.AddParameter().Type().GenericInstantiation(pack2Ref, 2, isValueType: true);
                    pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int32();
                    pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int64();
                });
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Take"), md.GetOrAddBlob(sig), makeTypeOfBody(boxIntLongPackSpec), nextParam);
        }

        var badAdapterConsumer = addType("BadAdapterConsumer", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(badAdapterConsumer, iAdapterIntLongSpec);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    var pk = p.AddParameter().Type().GenericInstantiation(pack2Ref, 2, isValueType: true);
                    pk.AddArgument().Int32();
                    pk.AddArgument().Int64();
                });
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Take"), md.GetOrAddBlob(sig), makeTypeOfBody(boxIntLongPackSpec), nextParam);
        }

        // ============================================================
        // [B-5] & [B-6] IBuffer`1 + TypedReference field rejection + __Canon PackMap
        // ============================================================
        var iBuf = addType("IBuffer`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        genericParams.Add((iBuf, 0, "<Self>", true, default));
        var bufItemDesc = addType("<Assoc>0_Item`1", TypeAttributes.NestedPublic | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        md.AddNestedType(bufItemDesc, iBuf);
        genericParams.Add((bufItemDesc, 0, "<Self>", false, default));
        addAssocAttr(bufItemDesc, "Item", 0);

        var typedRefOwner = addType("TypedRefOwner", TypeAttributes.Public | TypeAttributes.Sealed | TypeAttributes.SequentialLayout, valueTypeRef);
        md.AddInterfaceImplementation(typedRefOwner, addTypeSpec(t => t.GenericInstantiation(iBuf, 1, isValueType: false).AddArgument().Type(typedRefOwner, isValueType: true)));
        addGatBinding("<AssociatedType>0_Item", 0,
            r => r.TypedReference(),
            p => p.GenericInstantiation(bufItemDesc, 1, isValueType: false).AddArgument().Type(typedRefOwner, isValueType: true));

        var badStaticTypedRef = addType("BadStaticTypedRef", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        addVoidField("StaticField", FieldAttributes.Public | FieldAttributes.Static, t =>
        {
            var proj = t.GenericInstantiation(projRef, 2, isValueType: true);
            proj.AddArgument().Type(typedRefOwner, isValueType: true);
            proj.AddArgument().GenericInstantiation(bufItemDesc, 1, isValueType: false).AddArgument().Type(typedRefOwner, isValueType: true);
        });

        var badInstanceTypedRef = addType("BadInstanceTypedRef", TypeAttributes.Public | TypeAttributes.Sealed | TypeAttributes.SequentialLayout, valueTypeRef);
        addVoidField("InstField", FieldAttributes.Public, t =>
        {
            var proj = t.GenericInstantiation(projRef, 2, isValueType: true);
            proj.AddArgument().Type(typedRefOwner, isValueType: true);
            proj.AddArgument().GenericInstantiation(bufItemDesc, 1, isValueType: false).AddArgument().Type(typedRefOwner, isValueType: true);
        });

        var goodInstanceTypedRef = addType("GoodInstanceTypedRef", TypeAttributes.Public | TypeAttributes.Sealed | TypeAttributes.SequentialLayout, valueTypeRef);
        md.AddCustomAttribute(goodInstanceTypedRef, byRefLikeAttrCtor, emptyAttrBlob);
        addVoidField("InstField", FieldAttributes.Public, t =>
        {
            var proj = t.GenericInstantiation(projRef, 2, isValueType: true);
            proj.AddArgument().Type(typedRefOwner, isValueType: true);
            proj.AddArgument().GenericInstantiation(bufItemDesc, 1, isValueType: false).AddArgument().Type(typedRefOwner, isValueType: true);
        });

        // [B-6] Reference-type GAT owners (eligible for __Canon sharing!)
        var refOwnerStr = addType("RefOwnerStr", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(refOwnerStr, addTypeSpec(t => t.GenericInstantiation(iBuf, 1, isValueType: false).AddArgument().Type(refOwnerStr, isValueType: false)));
        addGatBinding("<AssociatedType>0_Item", 0,
            r => r.String(),
            p => p.GenericInstantiation(bufItemDesc, 1, isValueType: false).AddArgument().Type(refOwnerStr, isValueType: false));

        var refOwnerInt = addType("RefOwnerInt", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(refOwnerInt, addTypeSpec(t => t.GenericInstantiation(iBuf, 1, isValueType: false).AddArgument().Type(refOwnerInt, isValueType: false)));
        addGatBinding("<AssociatedType>0_Item", 0,
            r => r.Int32(),
            p => p.GenericInstantiation(bufItemDesc, 1, isValueType: false).AddArgument().Type(refOwnerInt, isValueType: false));

        var refOwnerSpan = addType("RefOwnerSpan", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(refOwnerSpan, addTypeSpec(t => t.GenericInstantiation(iBuf, 1, isValueType: false).AddArgument().Type(refOwnerSpan, isValueType: false)));
        addGatBinding("<AssociatedType>0_Item", 0,
            r => r.GenericInstantiation(spanRef, 1, isValueType: true).AddArgument().Int32(),
            p => p.GenericInstantiation(bufItemDesc, 1, isValueType: false).AddArgument().Type(refOwnerSpan, isValueType: false));

        var packMapItemOfOuter = addType("<PackMap>ItemOfOuter`1", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        genericParams.Add((packMapItemOfOuter, 0, "TOuter", false, default));
        addPackMapMethod(t =>
        {
            var proj = t.GenericInstantiation(projRef, 2, isValueType: true);
            proj.AddArgument().GenericTypeParameter(0);
            proj.AddArgument().GenericInstantiation(bufItemDesc, 1, isValueType: false).AddArgument().GenericTypeParameter(0);
        });

        var packMapItemArrayOfOuter = addType("<PackMap>ItemArrayOfOuter`1", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        genericParams.Add((packMapItemArrayOfOuter, 0, "TOuter", false, default));
        addPackMapMethod(t =>
        {
            var proj = t.SZArray().GenericInstantiation(projRef, 2, isValueType: true);
            proj.AddArgument().GenericTypeParameter(0);
            proj.AddArgument().GenericInstantiation(bufItemDesc, 1, isValueType: false).AddArgument().GenericTypeParameter(0);
        });

        // ExactType<[ExactGenericParameter] T>, ExactStruct<[ExactGenericParameter] T>, ArrayHolder<T>
        var exactType = addType("ExactType`1", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        genericParams.Add((exactType, 0, "T", true, default));
        addDefaultCtor();

        var exactStruct = addType("ExactStruct`1", TypeAttributes.Public | TypeAttributes.Sealed | TypeAttributes.SequentialLayout, valueTypeRef);
        genericParams.Add((exactStruct, 0, "T", true, default));
        addVoidField("Value", FieldAttributes.Public, t => t.GenericTypeParameter(0));

        var arrayHolder = addType("ArrayHolder`1", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed, objRef);
        genericParams.Add((arrayHolder, 0, "T", false, default));
        var holderTypeOfSpec = addTypeSpec(t => t.GenericTypeParameter(0));
        var holderGetSig = new BlobBuilder();
        new BlobEncoder(holderGetSig).MethodSignature().Parameters(0, r => r.Type().Type(typeRef, isValueType: false), _ => { });
        var holderGetSigBlob = md.GetOrAddBlob(holderGetSig);
        md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, 0,
            md.GetOrAddString("GetHeldType"), holderGetSigBlob, makeTypeOfBody(holderTypeOfSpec), nextParam);

        // Derived interface override dominance in metadata GAT resolution (base listed before derived in InterfaceImpl)
        var iBaseTag = addType("IBaseTag`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        genericParams.Add((iBaseTag, 0, "<Self>", true, default));
        var tagDesc = addType("<Assoc>0_Tag`1", TypeAttributes.NestedPublic | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        md.AddNestedType(tagDesc, iBaseTag);
        genericParams.Add((tagDesc, 0, "<Self>", false, default));
        addAssocAttr(tagDesc, "Tag", 0);
        addGatBinding("<AssociatedType>0_Tag", 0,
            r => r.Int32(),
            p => p.GenericInstantiation(tagDesc, 1, isValueType: false).AddArgument().GenericTypeParameter(0));

        var iDerivedTag = addType("IDerivedTag`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        genericParams.Add((iDerivedTag, 0, "<Self>", true, default));
        md.AddInterfaceImplementation(iDerivedTag, addTypeSpec(t => t.GenericInstantiation(iBaseTag, 1, isValueType: false).AddArgument().GenericTypeParameter(0)));
        addGatBinding("<AssociatedType>0_Tag", 0,
            r => r.String(),
            p => p.GenericInstantiation(tagDesc, 1, isValueType: false).AddArgument().GenericTypeParameter(0));

        var derivedTagImpl = addType("DerivedTagImpl", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        // Intentionally add IBaseTag BEFORE IDerivedTag to test dominance over metadata row order.
        md.AddInterfaceImplementation(derivedTagImpl, addTypeSpec(t => t.GenericInstantiation(iBaseTag, 1, isValueType: false).AddArgument().Type(derivedTagImpl, isValueType: false)));
        md.AddInterfaceImplementation(derivedTagImpl, addTypeSpec(t => t.GenericInstantiation(iDerivedTag, 1, isValueType: false).AddArgument().Type(derivedTagImpl, isValueType: false)));
        addDefaultCtor();

        var iTagConsumer = addType("ITagConsumer", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        var iTagTakeSig = new BlobBuilder();
        new BlobEncoder(iTagTakeSig).MethodSignature(isInstanceMethod: true).Parameters(
            1,
            r => r.Type().Type(typeRef, isValueType: false),
            p =>
            {
                var proj = p.AddParameter().Type().GenericInstantiation(projRef, 2, isValueType: true);
                proj.AddArgument().Type(derivedTagImpl, isValueType: false);
                proj.AddArgument().GenericInstantiation(tagDesc, 1, isValueType: false).AddArgument().Type(derivedTagImpl, isValueType: false);
            });
        var iTagTakeSigBlob = md.GetOrAddBlob(iTagTakeSig);
        md.AddMethodDefinition(IfaceMethodAttrs, 0, md.GetOrAddString("Take"), iTagTakeSigBlob, -1, nextParam);

        var strTypeSpec = addTypeSpec(t => t.String());
        var intTypeSpec = addTypeSpec(t => t.Int32());

        var goodTagConsumer = addType("GoodTagConsumer", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(goodTagConsumer, iTagConsumer);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p => p.AddParameter().Type().String());
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Take"), md.GetOrAddBlob(sig), makeTypeOfBody(strTypeSpec), nextParam);
        }

        var badTagConsumer = addType("BadTagConsumer", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(badTagConsumer, iTagConsumer);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Type().Type(typeRef, isValueType: false),
                p => p.AddParameter().Type().Int32());
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("Take"), md.GetOrAddBlob(sig), makeTypeOfBody(intTypeSpec), nextParam);
        }

        // ============================================================
        // [NB-1] Abstract GAT self-comparison when ownerModule == nullptr
        // ============================================================
        var iAbsNoBind = addType("IAbstractNoBinding`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        genericParams.Add((iAbsNoBind, 0, "<Self>", true, default));
        var absItemDesc = addType("<Assoc>0_AbsItem`1", TypeAttributes.NestedPublic | TypeAttributes.Abstract | TypeAttributes.Class, objRef);
        md.AddNestedType(absItemDesc, iAbsNoBind);
        genericParams.Add((absItemDesc, 0, "<Self>", false, default));
        addAssocAttr(absItemDesc, "AbsItem", 0);
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Void(),
                p =>
                {
                    var proj = p.AddParameter().Type().GenericInstantiation(projRef, 2, isValueType: true);
                    proj.AddArgument().GenericTypeParameter(0);
                    proj.AddArgument().GenericInstantiation(absItemDesc, 1, isValueType: false).AddArgument().GenericTypeParameter(0);
                });
            md.AddMethodDefinition(IfaceMethodAttrs, 0, md.GetOrAddString("M"), md.GetOrAddBlob(sig), -1, nextParam);
        }

        var iAbsSelf = addType("IAbstractSelf", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract, default);
        md.AddInterfaceImplementation(iAbsSelf, addTypeSpec(t => t.GenericInstantiation(iAbsNoBind, 1, isValueType: false).AddArgument().Type(iAbsSelf, isValueType: false)));

        var absSelfHolder = addType("AbstractSelfHolder", TypeAttributes.Public | TypeAttributes.Sealed, objRef);
        md.AddInterfaceImplementation(absSelfHolder, iAbsSelf);
        addDefaultCtor();
        {
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(isInstanceMethod: true).Parameters(
                1,
                r => r.Void(),
                p =>
                {
                    var proj = p.AddParameter().Type().GenericInstantiation(projRef, 2, isValueType: true);
                    proj.AddArgument().Type(iAbsSelf, isValueType: false);
                    proj.AddArgument().GenericInstantiation(absItemDesc, 1, isValueType: false).AddArgument().Type(iAbsSelf, isValueType: false);
                });
            md.AddMethodDefinition(ImplMethodAttrs, 0, md.GetOrAddString("M"), md.GetOrAddBlob(sig), retVoidBody, nextParam);
        }

        // ============================================================
        // PackApi: live interface-call & shared-generic execution helpers
        // ============================================================
        addType("PackApi", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed, objRef);

        // CallIFooBar<U>(IFoo<TypePack<int, long>> target, TypePack<Pair<U, int>, Pair<U, long>> arg)
        {
            var barRef = md.AddMemberReference(iFooIntLongSpec, md.GetOrAddString("Bar"), iFooBarSigBlob);
            var mspecBlob = new BlobBuilder();
            new BlobEncoder(mspecBlob).MethodSpecificationSignature(1).AddArgument().GenericMethodTypeParameter(0);
            var barSpec = md.AddMethodSpecification(barRef, md.GetOrAddBlob(mspecBlob));

            var callIl = new InstructionEncoder(new BlobBuilder());
            callIl.OpCode(ILOpCode.Ldarg_0);
            callIl.OpCode(ILOpCode.Ldarg_1);
            callIl.OpCode(ILOpCode.Callvirt);
            callIl.Token(barSpec);
            callIl.OpCode(ILOpCode.Ret);

            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(genericParameterCount: 1).Parameters(
                2,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    var ifaceArg = p.AddParameter().Type().GenericInstantiation(iFoo, 1, isValueType: false).AddArgument().GenericInstantiation(pack2Ref, 2, isValueType: true);
                    ifaceArg.AddArgument().Int32();
                    ifaceArg.AddArgument().Int64();
                    var pk = p.AddParameter().Type().GenericInstantiation(pack2Ref, 2, isValueType: true);
                    var p1 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
                    p1.AddArgument().GenericMethodTypeParameter(0);
                    p1.AddArgument().Int32();
                    var p2 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
                    p2.AddArgument().GenericMethodTypeParameter(0);
                    p2.AddArgument().Int64();
                });
            var m = md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, 0,
                md.GetOrAddString("CallIFooBar"), md.GetOrAddBlob(sig), bodies.AddMethodBody(callIl), nextParam);
            genericParams.Add((m, 0, "U", false, default));
        }

        // CallGatUse<U>(IGatConsumer target, Pair<U, int> arg)
        {
            var useRef = md.AddMemberReference(iGatConsumer, md.GetOrAddString("Use"), iGatUseSigBlob);
            var mspecBlob = new BlobBuilder();
            new BlobEncoder(mspecBlob).MethodSpecificationSignature(1).AddArgument().GenericMethodTypeParameter(0);
            var useSpec = md.AddMethodSpecification(useRef, md.GetOrAddBlob(mspecBlob));

            var callIl = new InstructionEncoder(new BlobBuilder());
            callIl.OpCode(ILOpCode.Ldarg_0);
            callIl.OpCode(ILOpCode.Ldarg_1);
            callIl.OpCode(ILOpCode.Callvirt);
            callIl.Token(useSpec);
            callIl.OpCode(ILOpCode.Ret);

            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(genericParameterCount: 1).Parameters(
                2,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    p.AddParameter().Type().Type(iGatConsumer, isValueType: false);
                    var pr = p.AddParameter().Type().GenericInstantiation(pairType, 2, isValueType: true);
                    pr.AddArgument().GenericMethodTypeParameter(0);
                    pr.AddArgument().Int32();
                });
            var m = md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, 0,
                md.GetOrAddString("CallGatUse"), md.GetOrAddBlob(sig), bodies.AddMethodBody(callIl), nextParam);
            genericParams.Add((m, 0, "U", false, default));
        }

        // Helper to emit non-generic 2-arg callvirt wrapper
        void addCallVirt2(string helperName, EntityHandle ifaceTypeSpec, BlobHandle methodSigBlob, Action<SignatureTypeEncoder> encodeParam0, Action<SignatureTypeEncoder> encodeParam1)
        {
            var mref = md.AddMemberReference(ifaceTypeSpec, md.GetOrAddString("Take"), methodSigBlob);
            var callIl = new InstructionEncoder(new BlobBuilder());
            callIl.OpCode(ILOpCode.Ldarg_0);
            callIl.OpCode(ILOpCode.Ldarg_1);
            callIl.OpCode(ILOpCode.Callvirt);
            callIl.Token(mref);
            callIl.OpCode(ILOpCode.Ret);

            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature().Parameters(
                2,
                r => r.Type().Type(typeRef, isValueType: false),
                p =>
                {
                    encodeParam0(p.AddParameter().Type());
                    encodeParam1(p.AddParameter().Type());
                });
            md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, 0,
                md.GetOrAddString(helperName), md.GetOrAddBlob(sig), bodies.AddMethodBody(callIl), nextParam);
        }

        addCallVirt2("CallNestedPack", iNestedIntStrSpec, iNestedTakeSigBlob,
            t =>
            {
                var pk = t.GenericInstantiation(iNestedPack, 1, isValueType: false).AddArgument().GenericInstantiation(pack2Ref, 2, isValueType: true);
                pk.AddArgument().Int32();
                pk.AddArgument().String();
            },
            t =>
            {
                var pk = t.GenericInstantiation(pack2Ref, 2, isValueType: true);
                var p1 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
                p1.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int32();
                p1.AddArgument().Byte();
                var p2 = pk.AddArgument().GenericInstantiation(pairType, 2, isValueType: true);
                p2.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().String();
                p2.AddArgument().Byte();
            });

        addCallVirt2("CallNestedEmpty", iNestedEmptySpec, iNestedTakeSigBlob,
            t => t.GenericInstantiation(iNestedPack, 1, isValueType: false).AddArgument().Type(packEmptyRef, isValueType: true),
            t => t.Type(packEmptyRef, isValueType: true));

        addCallVirt2("CallGatPack", iGatPackProviderSpec, iGatPackTakeSigBlob,
            t => t.GenericInstantiation(iGatPackConsumer, 1, isValueType: false).AddArgument().Type(packProvider, isValueType: true),
            t =>
            {
                var pk = t.GenericInstantiation(pack2Ref, 2, isValueType: true);
                pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int32();
                pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int64();
            });

        addCallVirt2("CallRowConsumer", iRowIntStrSpec, iRowTakeSigBlob,
            t =>
            {
                var pk = t.GenericInstantiation(iRowConsumer, 1, isValueType: false).AddArgument().GenericInstantiation(pack2Ref, 2, isValueType: true);
                pk.AddArgument().Int32();
                pk.AddArgument().String();
            },
            t =>
            {
                var pk = t.GenericInstantiation(pack2Ref, 2, isValueType: true);
                pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int32();
                pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().String();
            });

        addCallVirt2("CallMultiConv", iMultiConvIntLongSpec, iMultiConvTakeSigBlob,
            t =>
            {
                var pk = t.GenericInstantiation(iMultiConvConsumer, 1, isValueType: false).AddArgument().GenericInstantiation(pack2Ref, 2, isValueType: true);
                pk.AddArgument().Int32();
                pk.AddArgument().Int64();
            },
            t =>
            {
                var pk = t.GenericInstantiation(pack2Ref, 2, isValueType: true);
                pk.AddArgument().String();
                pk.AddArgument().Double();
            });

        addCallVirt2("CallAdapter", iAdapterIntLongSpec, iAdapterTakeSigBlob,
            t =>
            {
                var pk = t.GenericInstantiation(iAdapterConsumer, 1, isValueType: false).AddArgument().GenericInstantiation(pack2Ref, 2, isValueType: true);
                pk.AddArgument().Int32();
                pk.AddArgument().Int64();
            },
            t =>
            {
                var pk = t.GenericInstantiation(pack2Ref, 2, isValueType: true);
                pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int32();
                pk.AddArgument().GenericInstantiation(boxType, 1, isValueType: true).AddArgument().Int64();
            });

        // TypeOfNestedRefPack() -> typeof(TypeProjection<TypeProjection<TypePack<int, long>, Box>, RefWrap>)
        {
            var nestedRefSpec = addTypeSpec(t =>
            {
                var outer = t.GenericInstantiation(projRef, 2, isValueType: true);
                var inner = outer.AddArgument().GenericInstantiation(projRef, 2, isValueType: true);
                var pk = inner.AddArgument().GenericInstantiation(pack2Ref, 2, isValueType: true);
                pk.AddArgument().Int32();
                pk.AddArgument().Int64();
                inner.AddArgument().Type(packMapBox, isValueType: false);
                outer.AddArgument().Type(packMapRefWrap, isValueType: false);
            });
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature().Parameters(0, r => r.Type().Type(typeRef, isValueType: false), _ => { });
            md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, 0,
                md.GetOrAddString("TypeOfNestedRefPack"), md.GetOrAddBlob(sig), makeTypeOfBody(nestedRefSpec), nextParam);
        }

        // [B-6] SharedReceiverPackMap<T>() (NO [ExactGenericParameter] -> shared __Canon!)
        {
            var sharedRecvSpec = addTypeSpec(t =>
            {
                var proj = t.GenericInstantiation(projRef, 2, isValueType: true);
                var pk = proj.AddArgument().GenericInstantiation(pack2Ref, 2, isValueType: true);
                pk.AddArgument().GenericMethodTypeParameter(0);
                pk.AddArgument().Int32();
                proj.AddArgument().Type(packMapBox, isValueType: false);
            });
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(genericParameterCount: 1).Parameters(0, r => r.Type().Type(typeRef, isValueType: false), _ => { });
            var m = md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, 0,
                md.GetOrAddString("SharedReceiverPackMap"), md.GetOrAddBlob(sig), makeTypeOfBody(sharedRecvSpec), nextParam);
            genericParams.Add((m, 0, "T", false, default));
        }

        // [B-6] SharedCanonicalDescPackMap<U>() & SharedCanonicalDescPackMapReverse<U>() (NO [ExactGenericParameter] -> shared __Canon!)
        {
            var sharedDescSpec = addTypeSpec(t =>
            {
                var proj = t.GenericInstantiation(projRef, 2, isValueType: true);
                proj.AddArgument().GenericInstantiation(pack1Ref, 1, isValueType: true).AddArgument().Int32();
                proj.AddArgument().GenericInstantiation(packMapItemOfOuter, 1, isValueType: false).AddArgument().GenericMethodTypeParameter(0);
            });
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(genericParameterCount: 1).Parameters(0, r => r.Type().Type(typeRef, isValueType: false), _ => { });
            var sigBlob = md.GetOrAddBlob(sig);
            var m1 = md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, 0,
                md.GetOrAddString("SharedCanonicalDescPackMap"), sigBlob, makeTypeOfBody(sharedDescSpec), nextParam);
            genericParams.Add((m1, 0, "U", false, default));

            var m2 = md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, 0,
                md.GetOrAddString("SharedCanonicalDescPackMapReverse"), sigBlob, makeTypeOfBody(sharedDescSpec), nextParam);
            genericParams.Add((m2, 0, "U", false, default));
        }

        // SharedCanonicalArrayPackMap<U>() & SharedCanonicalArrayPackMapReverse<U>() (NO [ExactGenericParameter] -> shared __Canon!)
        {
            var sharedArraySpec = addTypeSpec(t =>
            {
                var proj = t.GenericInstantiation(projRef, 2, isValueType: true);
                proj.AddArgument().GenericInstantiation(pack1Ref, 1, isValueType: true).AddArgument().Int32();
                proj.AddArgument().GenericInstantiation(packMapItemArrayOfOuter, 1, isValueType: false).AddArgument().GenericMethodTypeParameter(0);
            });
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(genericParameterCount: 1).Parameters(0, r => r.Type().Type(typeRef, isValueType: false), _ => { });
            var sigBlob = md.GetOrAddBlob(sig);
            var m1 = md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, 0,
                md.GetOrAddString("SharedCanonicalArrayPackMap"), sigBlob, makeTypeOfBody(sharedArraySpec), nextParam);
            genericParams.Add((m1, 0, "U", false, default));

            var m2 = md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, 0,
                md.GetOrAddString("SharedCanonicalArrayPackMapReverse"), sigBlob, makeTypeOfBody(sharedArraySpec), nextParam);
            genericParams.Add((m2, 0, "U", false, default));
        }

        // EchoType<T>(), SharedCanonicalExactArrayDispatch<U>(), SharedCanonicalExactArrayHolderDispatch<U>()
        {
            var echoTypeSpec = addTypeSpec(t => t.GenericMethodTypeParameter(0));
            var sig = new BlobBuilder();
            new BlobEncoder(sig).MethodSignature(genericParameterCount: 1).Parameters(0, r => r.Type().Type(typeRef, isValueType: false), _ => { });
            var sigBlob = md.GetOrAddBlob(sig);
            var echoMethod = md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, 0,
                md.GetOrAddString("EchoType"), sigBlob, makeTypeOfBody(echoTypeSpec), nextParam);
            genericParams.Add((echoMethod, 0, "T", false, default));

            var mspecBlob = new BlobBuilder();
            new BlobEncoder(mspecBlob).MethodSpecificationSignature(1)
                .AddArgument().SZArray()
                .GenericInstantiation(exactType, 1, isValueType: false)
                .AddArgument().GenericMethodTypeParameter(0);
            var echoSpec = md.AddMethodSpecification(echoMethod, md.GetOrAddBlob(mspecBlob));
            var callEchoIl = new InstructionEncoder(new BlobBuilder());
            callEchoIl.Call(echoSpec);
            callEchoIl.OpCode(ILOpCode.Ret);
            var mDispatch = md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, 0,
                md.GetOrAddString("SharedCanonicalExactArrayDispatch"), sigBlob, bodies.AddMethodBody(callEchoIl), nextParam);
            genericParams.Add((mDispatch, 0, "U", false, default));

            var holderInstSpec = addTypeSpec(t =>
                t.GenericInstantiation(arrayHolder, 1, isValueType: false)
                 .AddArgument().SZArray()
                 .GenericInstantiation(exactStruct, 1, isValueType: true)
                 .AddArgument().GenericMethodTypeParameter(0));
            var holderGetRef = md.AddMemberReference(holderInstSpec, md.GetOrAddString("GetHeldType"), holderGetSigBlob);
            var callHolderIl = new InstructionEncoder(new BlobBuilder());
            callHolderIl.Call(holderGetRef);
            callHolderIl.OpCode(ILOpCode.Ret);
            var mHolder = md.AddMethodDefinition(MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, 0,
                md.GetOrAddString("SharedCanonicalExactArrayHolderDispatch"), sigBlob, bodies.AddMethodBody(callHolderIl), nextParam);
            genericParams.Add((mHolder, 0, "U", false, default));
        }

        // CallTagConsumer(ITagConsumer target, string arg)
        addCallVirt2("CallTagConsumer", iTagConsumer, iTagTakeSigBlob,
            t => t.Type(iTagConsumer, isValueType: false),
            t => t.String());

        genericParams.Sort(static (a, b) =>
        {
            int cmp = CodedIndex.TypeOrMethodDef(a.Owner).CompareTo(CodedIndex.TypeOrMethodDef(b.Owner));
            return cmp != 0 ? cmp : a.Index.CompareTo(b.Index);
        });
        foreach (var (owner, idx, gpName, exact, constraint) in genericParams)
        {
            var gp = md.AddGenericParameter(owner, GenericParameterAttributes.None, md.GetOrAddString(gpName), idx);
            if (exact)
                md.AddCustomAttribute(gp, exactAttrCtor, emptyAttrBlob);
            if (!constraint.IsNil)
                md.AddGenericParameterConstraint(gp, constraint);
        }

        var image = new BlobBuilder();
        new ManagedPEBuilder(new PEHeaderBuilder(imageCharacteristics: Characteristics.Dll), new MetadataRootBuilder(md), il).Serialize(image);
        return Assembly.Load(image.ToArray());
    }
}
