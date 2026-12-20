using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Interface)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class CqrsExcludeFromAnalysisAttribute : Attribute
{
}
