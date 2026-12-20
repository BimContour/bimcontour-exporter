namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = true)]
internal sealed class _003C21bf1609_002D54f0_002D456f_002D954f_002D4e2ea82b8019_003EUnconditionalSuppressMessageAttribute : Attribute
{
	public string Category { get; }

	public string CheckId { get; }

	public string Scope { get; set; }

	public string Target { get; set; }

	public string MessageId { get; set; }

	public string Justification { get; set; }

	public _003C21bf1609_002D54f0_002D456f_002D954f_002D4e2ea82b8019_003EUnconditionalSuppressMessageAttribute(string category, string checkId)
	{
		Category = category;
		CheckId = checkId;
	}
}
