// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace System.Runtime.CompilerServices
{
    /// <summary>Allows lambdas and method groups to implement an interface's Invoke method using a compiler-generated callable type.</summary>
    [AttributeUsage(AttributeTargets.Interface, Inherited = false)]
    public sealed class InlineCallableAttribute : Attribute
    {
    }
}
