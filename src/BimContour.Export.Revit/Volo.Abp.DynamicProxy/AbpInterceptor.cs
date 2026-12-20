using System.Threading.Tasks;

namespace Volo.Abp.DynamicProxy;

internal abstract class AbpInterceptor : IAbpInterceptor
{
	public abstract Task InterceptAsync(IAbpMethodInvocation invocation);
}
