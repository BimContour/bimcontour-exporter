using System.Threading.Tasks;

namespace Volo.Abp.DynamicProxy;

internal interface IAbpInterceptor
{
	Task InterceptAsync(IAbpMethodInvocation invocation);
}
