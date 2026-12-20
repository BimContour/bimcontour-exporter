namespace Volo.Abp.EventBus;

internal interface IEventDataWithInheritableGenericArgument
{
	object[] GetConstructorArgs();
}
