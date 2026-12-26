// Copyright (c) .NET Foundation and contributors. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System;
using System.IO;
using Mono.Cecil;
using Xunit;

namespace Mono.Linker.Tests
{
    public class ConstAndPackMetadataTests
    {
        [Fact]
        public void ConstAndPackMetadataRoundTripsThroughStockCecil()
        {
            using var module = ModuleDefinition.CreateModule("ConstAndPackCecilRoundTrip", ModuleKind.Dll);

            var valueTypeRef = module.ImportReference(typeof(ValueType));
            var intTypeRef = module.TypeSystem.Int32;
            var typeRef = module.ImportReference(typeof(Type));
            var systemRuntimeScope = module.TypeSystem.CoreLibrary;

            var inlineArrayConstAttrRef = new TypeReference("System.Runtime.CompilerServices", "InlineArrayConstAttribute", module, systemRuntimeScope);
            var inlineArrayConstCtor = new MethodReference(".ctor", module.TypeSystem.Void, inlineArrayConstAttrRef) { HasThis = true };
            inlineArrayConstCtor.Parameters.Add(new ParameterDefinition(intTypeRef));

            var constParamAttrRef = new TypeReference("System.Runtime.CompilerServices", "ConstGenericParameterAttribute", module, systemRuntimeScope);
            var constParamCtor = new MethodReference(".ctor", module.TypeSystem.Void, constParamAttrRef) { HasThis = true };
            constParamCtor.Parameters.Add(new ParameterDefinition(typeRef));

            var typePackParamAttrRef = new TypeReference("System.Runtime.CompilerServices", "TypePackParameterAttribute", module, systemRuntimeScope);
            var typePackParamCtor = new MethodReference(".ctor", module.TypeSystem.Void, typePackParamAttrRef) { HasThis = true };

            var scopedRefAttrRef = new TypeReference("System.Runtime.CompilerServices", "ScopedRefAttribute", module, systemRuntimeScope);
            var scopedRefCtor = new MethodReference(".ctor", module.TypeSystem.Void, scopedRefAttrRef) { HasThis = true };

            var exactParamAttrRef = new TypeReference("System.Runtime.CompilerServices", "ExactGenericParameterAttribute", module, systemRuntimeScope);
            var exactParamCtor = new MethodReference(".ctor", module.TypeSystem.Void, exactParamAttrRef) { HasThis = true };

            var refKindRef = new TypeReference("System.Runtime.CompilerServices", "RefKind", module, systemRuntimeScope) { IsValueType = true };
            var projectionAttribute = new TypeReference("System.Runtime.CompilerServices", "InlineParameterAttribute", module, systemRuntimeScope);
            var projectionCtor = new MethodReference(".ctor", module.TypeSystem.Void, projectionAttribute) { HasThis = true };
            projectionCtor.Parameters.Add(new ParameterDefinition(refKindRef));

            var inlineParamInfoRef = new TypeReference("System.Runtime.CompilerServices", "InlineParameterInfo", module, systemRuntimeScope) { IsValueType = true };
            var iInlineParametersRef = new TypeReference("System.Runtime.CompilerServices", "IInlineParameters", module, systemRuntimeScope);
            var iTypePackMapperRef = new TypeReference("System.Runtime.CompilerServices", "ITypePackMapper", module, systemRuntimeScope);

            var fixedBuf = new TypeDefinition("Test", "FixedBuf`2", TypeAttributes.Public | TypeAttributes.SequentialLayout | TypeAttributes.Sealed, valueTypeRef);
            var tElem = new GenericParameter("T", fixedBuf);
            var tLen = new GenericParameter("TLen", fixedBuf);
            var constParamCa = new CustomAttribute(constParamCtor);
            constParamCa.ConstructorArguments.Add(new CustomAttributeArgument(typeRef, intTypeRef));
            tLen.CustomAttributes.Add(constParamCa);
            fixedBuf.GenericParameters.Add(tElem);
            fixedBuf.GenericParameters.Add(tLen);

            var inlineArrayConstCa = new CustomAttribute(inlineArrayConstCtor);
            inlineArrayConstCa.ConstructorArguments.Add(new CustomAttributeArgument(intTypeRef, 1));
            fixedBuf.CustomAttributes.Add(inlineArrayConstCa);
            fixedBuf.Fields.Add(new FieldDefinition("_element0", FieldAttributes.Private, tElem));
            module.Types.Add(fixedBuf);

            var variadic = new TypeDefinition("Test", "Query`1", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed, module.TypeSystem.Object);
            var ts = new GenericParameter("Ts", variadic);
            ts.CustomAttributes.Add(new CustomAttribute(typePackParamCtor));
            variadic.GenericParameters.Add(ts);
            module.Types.Add(variadic);

            var refCarrier = new TypeDefinition("Test", "ScopedFieldCarrier", TypeAttributes.Public | TypeAttributes.SequentialLayout | TypeAttributes.Sealed, valueTypeRef);
            var scopedField = new FieldDefinition("_scopedRef", FieldAttributes.Public, new ByReferenceType(intTypeRef));
            scopedField.CustomAttributes.Add(new CustomAttribute(scopedRefCtor));
            refCarrier.Fields.Add(scopedField);
            module.Types.Add(refCarrier);

            var inlineCallable = new TypeDefinition("Test", "SampleInlineCallable", TypeAttributes.Public | TypeAttributes.SequentialLayout | TypeAttributes.Sealed, valueTypeRef);
            inlineCallable.Interfaces.Add(new InterfaceImplementation(iInlineParametersRef));
            inlineCallable.Interfaces.Add(new InterfaceImplementation(iTypePackMapperRef));

            var getLength = new MethodDefinition("get_Length", MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig | MethodAttributes.SpecialName, intTypeRef);
            inlineCallable.Methods.Add(getLength);

            var getParam = new MethodDefinition("Get", MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, inlineParamInfoRef);
            getParam.Parameters.Add(new ParameterDefinition("index", ParameterAttributes.None, intTypeRef));
            inlineCallable.Methods.Add(getParam);

            var readProj = new MethodDefinition("Read", MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, module.TypeSystem.Void);
            var readProjCa = new CustomAttribute(projectionCtor);
            readProjCa.ConstructorArguments.Add(new CustomAttributeArgument(refKindRef, (byte)3));
            readProj.CustomAttributes.Add(readProjCa);
            inlineCallable.Methods.Add(readProj);

            var mapMethod = new MethodDefinition("Map", MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.Virtual, module.TypeSystem.Object);
            var mapTIn = new GenericParameter("TIn", mapMethod);
            var mapTOut = new GenericParameter("TOut", mapMethod);
            mapTIn.CustomAttributes.Add(new CustomAttribute(exactParamCtor));
            mapTOut.CustomAttributes.Add(new CustomAttribute(exactParamCtor));
            mapMethod.GenericParameters.Add(mapTIn);
            mapMethod.GenericParameters.Add(mapTOut);
            mapMethod.ReturnType = mapTOut;
            mapMethod.Parameters.Add(new ParameterDefinition("ordinal", ParameterAttributes.None, intTypeRef));
            inlineCallable.Methods.Add(mapMethod);
            module.Types.Add(inlineCallable);

            using var bytes = new MemoryStream();
            module.Write(bytes);
            bytes.Position = 0;
            using var roundTripped = ModuleDefinition.ReadModule(bytes, new ReaderParameters { InMemory = true, ReadingMode = ReadingMode.Immediate });

            var rtFixedBuf = roundTripped.GetType("Test.FixedBuf`2");
            Assert.NotNull(rtFixedBuf);
            Assert.Contains(rtFixedBuf.CustomAttributes, a => a.AttributeType.Name == "InlineArrayConstAttribute" && (int)a.ConstructorArguments[0].Value == 1);
            Assert.Single(rtFixedBuf.Fields, f => f.Name == "_element0");
            Assert.Contains(rtFixedBuf.GenericParameters[1].CustomAttributes, a => a.AttributeType.Name == "ConstGenericParameterAttribute");

            var rtQuery = roundTripped.GetType("Test.Query`1");
            Assert.NotNull(rtQuery);
            Assert.Contains(rtQuery.GenericParameters[0].CustomAttributes, a => a.AttributeType.Name == "TypePackParameterAttribute");

            var rtCarrier = roundTripped.GetType("Test.ScopedFieldCarrier");
            Assert.NotNull(rtCarrier);
            var rtField = Assert.Single(rtCarrier.Fields, f => f.Name == "_scopedRef");
            Assert.Contains(rtField.CustomAttributes, a => a.AttributeType.Name == "ScopedRefAttribute");

            var rtInline = roundTripped.GetType("Test.SampleInlineCallable");
            Assert.NotNull(rtInline);
            Assert.Contains(rtInline.Interfaces, i => i.InterfaceType.Name == "IInlineParameters");
            Assert.Contains(rtInline.Interfaces, i => i.InterfaceType.Name == "ITypePackMapper");
            var rtRead = Assert.Single(rtInline.Methods, m => m.Name == "Read");
            Assert.Contains(rtRead.CustomAttributes, a => a.AttributeType.Name == "InlineParameterAttribute");
            var rtMap = Assert.Single(rtInline.Methods, m => m.Name == "Map");
            Assert.Contains(rtMap.GenericParameters[0].CustomAttributes, a => a.AttributeType.Name == "ExactGenericParameterAttribute");
            Assert.Contains(rtMap.GenericParameters[1].CustomAttributes, a => a.AttributeType.Name == "ExactGenericParameterAttribute");
        }
    }
}
