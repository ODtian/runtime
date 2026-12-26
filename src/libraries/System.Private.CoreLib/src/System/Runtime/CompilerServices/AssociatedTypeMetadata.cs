// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace System.Runtime.CompilerServices;

/// <summary>
/// Marks a generic type or method parameter that must not be canonicalized to __Canon.
/// </summary>
[AttributeUsage(AttributeTargets.GenericParameter, AllowMultiple = false, Inherited = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class ExactGenericParameterAttribute : Attribute;

/// <summary>
/// Marks an interface whose trailing generic type parameter is the synthesized implementing type (Self).
/// </summary>
[AttributeUsage(AttributeTargets.Interface, AllowMultiple = false, Inherited = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class AssociatedTypeSelfParameterAttribute : Attribute;

/// <summary>
/// Marks a nested descriptor class inside an interface as an associated type declaration.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class AssociatedTypeAttribute : Attribute
{
    public AssociatedTypeAttribute(string name, int sourceArity, bool isAbstract, int resultFlags = 0)
    {
        Name = name;
        SourceArity = sourceArity;
        IsAbstract = isAbstract;
        ResultFlags = resultFlags;
    }

    public string Name { get; }
    public int SourceArity { get; }
    public bool IsAbstract { get; }
    public int ResultFlags { get; }
}

/// <summary>
/// Marks a static metadata method whose return type is the binding formula of an associated type
/// and whose single parameter identifies the instantiated associated type descriptor.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class AssociatedTypeBindingAttribute : Attribute;

/// <summary>
/// Marks a static metadata-only helper method whose parameters carry the type signatures of declared type rules.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class TypeRuleSignatureAttribute : Attribute
{
    public TypeRuleSignatureAttribute(byte kind, int flags)
    {
        Kind = kind;
        Flags = flags;
    }

    public byte Kind { get; }
    public int Flags { get; }
}

/// <summary>
/// Associates a method with its companion static metadata-only helper method carrying declared type rules.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class TypeRuleSourceAttribute : Attribute
{
    public TypeRuleSourceAttribute(string helperMethodName)
    {
        HelperMethodName = helperMethodName;
    }

    public string HelperMethodName { get; }
}

/// <summary>
/// Standard ECMA-335 carrier representing a type-level associated type projection <c>TReceiver.TDescriptor</c>.
/// Resolved by the runtime when <typeparamref name="TReceiver"/> is instantiated to a concrete type.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct TypeProjection<TReceiver, TDescriptor>
    where TReceiver : allows ref struct
    where TDescriptor : allows ref struct
{
}
