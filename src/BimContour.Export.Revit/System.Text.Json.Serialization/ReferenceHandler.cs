namespace System.Text.Json.Serialization;

internal abstract class ReferenceHandler
{
	internal JsonKnownReferenceHandler HandlingStrategy = JsonKnownReferenceHandler.Preserve;

	public static ReferenceHandler Preserve { get; } = new PreserveReferenceHandler();

	public static ReferenceHandler IgnoreCycles { get; } = new IgnoreReferenceHandler();

	public abstract ReferenceResolver CreateResolver();

	internal virtual ReferenceResolver CreateResolver(bool writing)
	{
		return CreateResolver();
	}
}
internal sealed class ReferenceHandler<T> : ReferenceHandler where T : ReferenceResolver, new()
{
	public override ReferenceResolver CreateResolver()
	{
		return new T();
	}
}
