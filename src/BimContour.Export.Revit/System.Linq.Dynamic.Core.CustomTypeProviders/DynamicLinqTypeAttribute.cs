namespace System.Linq.Dynamic.Core.CustomTypeProviders;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface, AllowMultiple = false, Inherited = false)]
internal sealed class DynamicLinqTypeAttribute : Attribute
{
}
