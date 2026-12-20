using System;
using System.Diagnostics;

namespace JetBrains.Annotations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
[Conditional("JETBRAINS_ANNOTATIONS")]
internal sealed class LanguageInjectionAttribute : Attribute
{
	public InjectedLanguage InjectedLanguage { get; }

	[_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ECanBeNull]
	public string InjectedLanguageName { get; }

	[_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ECanBeNull]
	public string Prefix { get; set; }

	[_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ECanBeNull]
	public string Suffix { get; set; }

	public LanguageInjectionAttribute(InjectedLanguage injectedLanguage)
	{
		InjectedLanguage = injectedLanguage;
	}

	public LanguageInjectionAttribute([_003Cb216625e_002D66dd_002D4a47_002D99a4_002D43d37df27a0d_003ENotNull] string injectedLanguage)
	{
		InjectedLanguageName = injectedLanguage;
	}
}
