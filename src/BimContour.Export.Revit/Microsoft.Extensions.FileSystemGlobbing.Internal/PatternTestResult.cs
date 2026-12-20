using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.FileSystemGlobbing.Internal;

internal struct PatternTestResult
{
	public static readonly PatternTestResult Failed = new PatternTestResult(isSuccessful: false, null);

	[_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EMemberNotNullWhen(true, "Stem")]
	public bool IsSuccessful
	{
		[_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EMemberNotNullWhen(true, "Stem")]
		get;
	}

	public string? Stem { get; }

	private PatternTestResult(bool isSuccessful, string? stem)
	{
		IsSuccessful = isSuccessful;
		Stem = stem;
	}

	public static PatternTestResult Success(string? stem)
	{
		return new PatternTestResult(isSuccessful: true, stem);
	}
}
