// Copyright (c) .NET Foundation and contributors. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using System;
using System.IO;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Collections.Generic;
using Xunit;

namespace Mono.Linker.Tests
{
    public class AssociatedTypeMetadataTests
    {
        [Fact]
        public void TypeRulesAndAssociatedMethodTokensAreRemappedAfterRemovingTypes()
        {
            using var module = ModuleDefinition.CreateModule("AssociatedTypeRules", ModuleKind.Dll);
            var decoy = new TypeDefinition("Test", "Decoy", TypeAttributes.Public, module.TypeSystem.Object);
            module.Types.Add(decoy);
            var unused = new MethodDefinition("Unused", MethodAttributes.Public | MethodAttributes.Static, module.TypeSystem.Void);
            unused.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            decoy.Methods.Add(unused);

            var result = new TypeDefinition("Test", "Result", TypeAttributes.Public, module.TypeSystem.Object);
            module.Types.Add(result);
            var family = new TypeDefinition("Test", "IFamily", TypeAttributes.Public | TypeAttributes.Interface | TypeAttributes.Abstract);
            module.Types.Add(family);
            var declaration = new MethodDefinition("<AssociatedType>0_Item",
                MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.Virtual | MethodAttributes.NewSlot | MethodAttributes.SpecialName,
                module.TypeSystem.Void);
            declaration.Body.Instructions.Add(Instruction.Create(OpCodes.Ret));
            family.Methods.Add(declaration);
            var binding = new TypeRule(declaration, 1, 0, null, result);
            binding.CustomAttributes.Add(new CustomAttribute(module.ImportReference(typeof(ObsoleteAttribute).GetConstructor(Type.EmptyTypes)!)));
            declaration.TypeRules.Add(binding);

            var projection = new AssociatedProjectionType(new AssociatedSelfType(module), declaration, new Collection<TypeReference>());
            var read = new MethodDefinition("Read", MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.Abstract, projection);
            family.Methods.Add(read);

            using var originalBytes = new MemoryStream();
            using var imported = RoundTrip(module, originalBytes);
            var originalToken = imported.GetType("Test.IFamily").Methods[0].MetadataToken;
            imported.Types.Remove(imported.GetType("Test.Decoy"));

            using var trimmedBytes = new MemoryStream();
            using var trimmed = RoundTrip(imported, trimmedBytes);
            var methods = trimmed.GetType("Test.IFamily").Methods;
            var rewrittenBinding = Assert.Single(methods[0].TypeRules);
            Assert.Equal(trimmed.GetType("Test.Result").MetadataToken, rewrittenBinding.Right.MetadataToken);
            Assert.Equal("ObsoleteAttribute", Assert.Single(rewrittenBinding.CustomAttributes).AttributeType.Name);

            var rewrittenProjection = Assert.IsType<AssociatedProjectionType>(methods[1].ReturnType);
            Assert.IsType<AssociatedSelfType>(rewrittenProjection.Receiver);
            Assert.NotEqual(originalToken, methods[0].MetadataToken);
            Assert.Equal(methods[0].MetadataToken, rewrittenProjection.Declaration.MetadataToken);
        }

        static ModuleDefinition RoundTrip(ModuleDefinition module, MemoryStream bytes)
        {
            module.Write(bytes);
            bytes.Position = 0;
            return ModuleDefinition.ReadModule(bytes, new ReaderParameters { InMemory = true, ReadingMode = ReadingMode.Immediate });
        }
    }
}
