namespace Volo.Abp.DependencyInjection;

internal class ObjectAccessor<T> : IObjectAccessor<T>
{
	public T? Value { get; set; }

	public ObjectAccessor()
	{
	}

	public ObjectAccessor(T? obj)
	{
		Value = obj;
	}
}
