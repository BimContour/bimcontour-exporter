using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class XamlOneWayBindingModeByDefaultAttribute : Attribute
{
}
