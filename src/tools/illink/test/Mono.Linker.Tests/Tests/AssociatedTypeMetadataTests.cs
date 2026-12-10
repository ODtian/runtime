// Copyright (c) .NET Foundation and contributors. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Xunit;

namespace Mono.Linker.Tests
{
    public class AssociatedTypeMetadataTests
    {
        [Fact]
        public void StandardEcma335GatMetadataRoundTripsThroughStockCecil()
        {
            using var module = ModuleDefinition.CreateModule("StandardGatCecilRoundTrip", ModuleKind.Dll);

            var decoy = new TypeDefinition("Test", "Decoy", TypeAttributes.Public, module.TypeSystem.Object);
            module.Types.Add(decoy);
            var unused = new MethodDefinition("Unused", MethodAttributes.Public | MethodAttributes.Static, module.TypeSystem.Void);
            unused.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            decoy.Methods.Add(unused);

            var result = new TypeDefinition("Test", "Result", TypeAttributes.Public, module.TypeSystem.Object);
            module.Types.Add(result);

            var exactAttrCtor = module.ImportReference(typeof(ExactGenericParameterAttribute).GetConstructor(Type.EmptyTypes)!);
            var bindingAttrCtor = module.ImportReference(typeof(AssociatedTypeBindingAttribute).GetConstructor(Type.EmptyTypes)!);
            var projTypeRef = module.ImportReference(typeof(TypeProjection<,>));

            var family = new TypeDefinition("Test", "IFamily`1", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract);
            var selfParam = new GenericParameter("<Self>", family);
            selfParam.CustomAttributes.Add(new CustomAttribute(exactAttrCtor));
            family.GenericParameters.Add(selfParam);
            module.Types.Add(family);

            var desc = new TypeDefinition("", "<Assoc>0_Item", TypeAttributes.NestedPublic | TypeAttributes.Abstract | TypeAttributes.Class, module.TypeSystem.Object);
            desc.GenericParameters.Add(new GenericParameter("<Self>", desc));
            family.NestedTypes.Add(desc);

            var descInst = new GenericInstanceType(desc);
            descInst.GenericArguments.Add(selfParam);
            var projInst = new GenericInstanceType(projTypeRef);
            projInst.GenericArguments.Add(selfParam);
            projInst.GenericArguments.Add(descInst);

            var read = new MethodDefinition("Read", MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.Abstract | MethodAttributes.NewSlot, projInst);
            family.Methods.Add(read);

            var binding = new MethodDefinition("<AssociatedType>0_Item",
                MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.SpecialName | MethodAttributes.HideBySig,
                result);
            binding.Parameters.Add(new ParameterDefinition("_", ParameterAttributes.None, descInst));
            binding.CustomAttributes.Add(new CustomAttribute(bindingAttrCtor));
            binding.Body.Instructions.Add(Instruction.Create(OpCodes.Ldnull));
            binding.Body.Instructions.Add(Instruction.Create(OpCodes.Throw));
            family.Methods.Add(binding);

            using var originalBytes = new MemoryStream();
            using var imported = RoundTrip(module, originalBytes);
            imported.Types.Remove(imported.GetType("Test.Decoy"));

            using var trimmedBytes = new MemoryStream();
            using var trimmed = RoundTrip(imported, trimmedBytes);
            var trimmedFamily = trimmed.GetType("Test.IFamily`1");
            Assert.NotNull(trimmedFamily);
            Assert.Equal("<Self>", Assert.Single(trimmedFamily.GenericParameters).Name);
            Assert.Equal("<Assoc>0_Item", Assert.Single(trimmedFamily.NestedTypes).Name);

            var trimmedRead = trimmedFamily.Methods.Single(m => m.Name == "Read");
            var trimmedProj = Assert.IsType<GenericInstanceType>(trimmedRead.ReturnType);
            Assert.Equal("TypeProjection`2", trimmedProj.ElementType.Name);

            var trimmedBinding = trimmedFamily.Methods.Single(m => m.Name == "<AssociatedType>0_Item");
            Assert.Equal("Result", trimmedBinding.ReturnType.Name);
            Assert.Contains(trimmedBinding.CustomAttributes, a => a.AttributeType.Name == nameof(AssociatedTypeBindingAttribute));
        }

        static ModuleDefinition RoundTrip(ModuleDefinition module, MemoryStream bytes)
        {
            module.Write(bytes);
            bytes.Position = 0;
            return ModuleDefinition.ReadModule(bytes, new ReaderParameters { InMemory = true, ReadingMode = ReadingMode.Immediate });
        }
    }
}
