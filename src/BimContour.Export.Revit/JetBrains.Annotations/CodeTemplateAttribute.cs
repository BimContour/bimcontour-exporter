using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class CodeTemplateAttribute : Attribute
{
	public string SearchTemplate { get; }

	public string Message { get; set; }

	public string ReplaceTemplate { get; set; }

	public string ReplaceMessage { get; set; }

	public bool FormatAfterReplace { get; set; } = true;

	public bool MatchSimilarConstructs { get; set; }

	public bool ShortenReferences { get; set; }

	public string SuppressionKey { get; set; }

	public CodeTemplateAttribute(string searchTemplate)
	{
		SearchTemplate = searchTemplate;
	}
}
