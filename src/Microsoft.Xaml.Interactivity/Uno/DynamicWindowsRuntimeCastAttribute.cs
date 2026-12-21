// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System;

namespace WinRT;

/// <summary>
/// No-op stand-in for the CsWinRT trimming annotation, which the shared code uses and Uno does not ship.
/// </summary>
[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
internal sealed class DynamicWindowsRuntimeCastAttribute(Type type) : Attribute
{
    public Type Type { get; } = type;
}
