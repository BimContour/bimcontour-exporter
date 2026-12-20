namespace System.Reflection;

internal static class CustomIntrospectionExtensions
{
	public static Type[] GetGenericTypeArguments(this TypeInfo typeInfo)
	{
		return typeInfo.GenericTypeArguments;
	}
}
