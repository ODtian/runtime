// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using Internal.TypeSystem;
using Internal.TypeSystem.Ecma;

using Debug = System.Diagnostics.Debug;

namespace Internal.IL
{
    public sealed partial class InstantiatedMethodIL : MethodIL
    {
        private MethodDesc _method;
        private MethodIL _methodIL;
        private Instantiation _typeInstantiation;
        private Instantiation _methodInstantiation;
        private readonly TypeDesc _associatedSelf;
        private readonly Func<MethodDesc, MethodDesc> _bindInterfaceHelper;

        public InstantiatedMethodIL(MethodDesc owningMethod, MethodIL methodIL)
            : this(owningMethod, methodIL, owningMethod, null)
        {
            Debug.Assert(owningMethod.HasInstantiation || owningMethod.OwningType.HasInstantiation);
        }

        public InstantiatedMethodIL(MethodDesc owningMethod, MethodIL methodIL, MethodDesc bodyOwner, TypeDesc associatedSelf,
            Func<MethodDesc, MethodDesc> bindInterfaceHelper = null)
        {
            Debug.Assert(methodIL.GetMethodILDefinition() == methodIL);

            _methodIL = methodIL;
            _method = owningMethod;

            _typeInstantiation = bodyOwner.OwningType.Instantiation;
            _methodInstantiation = bodyOwner.Instantiation;
            _associatedSelf = associatedSelf;
            _bindInterfaceHelper = bindInterfaceHelper;
        }

        public static MethodSignature BindInterfaceBodySignature(MethodSignature signature, TypeDesc associatedSelf)
        {
            using var context = new AssociatedSignatureType.InterfaceBodyContext(associatedSelf);
            var builder = new MethodSignatureBuilder(signature);
            builder.ReturnType = signature.ReturnType.InstantiateSignature(default, default);
            for (int i = 0; i < signature.Length; i++)
                builder[i] = signature[i].InstantiateSignature(default, default);
            return builder.ToSignature();
        }

        public override MethodDesc OwningMethod
        {
            get
            {
                return _method;
            }
        }

        public override byte[] GetILBytes()
        {
            return _methodIL.GetILBytes();
        }

        public override int MaxStack
        {
            get
            {
                return _methodIL.MaxStack;
            }
        }

        public override ILExceptionRegion[] GetExceptionRegions()
        {
            return _methodIL.GetExceptionRegions();
        }

        public override bool IsInitLocals
        {
            get
            {
                return _methodIL.IsInitLocals;
            }
        }

        public override LocalVariableDefinition[] GetLocals()
        {
            LocalVariableDefinition[] locals = _methodIL.GetLocals();
            LocalVariableDefinition[] clone = null;
            using var self = new AssociatedSignatureType.InterfaceBodyContext(_associatedSelf);

            for (int i = 0; i < locals.Length; i++)
            {
                TypeDesc uninst = locals[i].Type;
                TypeDesc inst = uninst.InstantiateSignature(_typeInstantiation, _methodInstantiation);
                if (uninst != inst)
                {
                    if (clone == null)
                    {
                        clone = new LocalVariableDefinition[locals.Length];
                        for (int j = 0; j < clone.Length; j++)
                        {
                            clone[j] = locals[j];
                        }
                    }
                    clone[i] = new LocalVariableDefinition(inst, locals[i].IsPinned);
                }
            }

            return clone ?? locals;
        }

        public override object GetObject(int token, NotFoundBehavior notFoundBehavior)
        {
            object o = _methodIL.GetObject(token, notFoundBehavior);
            using var self = new AssociatedSignatureType.InterfaceBodyContext(_associatedSelf);

            if (o is MethodDesc method)
            {
                method = method.InstantiateSignature(_typeInstantiation, _methodInstantiation);
                o = _bindInterfaceHelper?.Invoke(method) ?? method;
            }
            else if (o is TypeDesc)
            {
                o = ((TypeDesc)o).InstantiateSignature(_typeInstantiation, _methodInstantiation);
            }
            else if (o is FieldDesc)
            {
                o = ((FieldDesc)o).InstantiateSignature(_typeInstantiation, _methodInstantiation);
            }
            else if (o is MethodSignature template)
            {
                MethodSignatureBuilder builder = new MethodSignatureBuilder(template);

                builder.ReturnType = template.ReturnType.InstantiateSignature(_typeInstantiation, _methodInstantiation);
                for (int i = 0; i < template.Length; i++)
                    builder[i] = template[i].InstantiateSignature(_typeInstantiation, _methodInstantiation);

                o = builder.ToSignature();
            }


            return o;
        }

        public override MethodIL GetMethodILDefinition()
        {
            return _associatedSelf == null ? _methodIL : this;
        }
    }
}
