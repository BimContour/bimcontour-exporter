namespace Volo.Abp.DependencyInjection;

internal interface IObjectAccessor<out T>
{
	T? Value { get; }
}
