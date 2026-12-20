namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = true)]
internal sealed class _003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003EUnconditionalSuppressMessageAttribute : Attribute
{
	public string Category { get; }

	public string CheckId { get; }

	public string? Scope { get; set; }

	public string? Target { get; set; }

	public string? MessageId { get; set; }

	public string? Justification { get; set; }

	public _003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003EUnconditionalSuppressMessageAttribute(string category, string checkId)
	{
		Category = category;
		CheckId = checkId;
	}
}
