using System;

namespace Volo.Abp.Data;

internal interface IDataFilter<TFilter> where TFilter : class
{
	bool IsEnabled { get; }

	IDisposable Enable();

	IDisposable Disable();
}
internal interface IDataFilter
{
	IDisposable Enable<TFilter>() where TFilter : class;

	IDisposable Disable<TFilter>() where TFilter : class;

	bool IsEnabled<TFilter>() where TFilter : class;
}
