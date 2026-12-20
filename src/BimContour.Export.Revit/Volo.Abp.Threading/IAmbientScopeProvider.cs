using System;

namespace Volo.Abp.Threading;

internal interface IAmbientScopeProvider<T>
{
	T? GetValue(string contextKey);

	IDisposable BeginScope(string contextKey, T value);
}
