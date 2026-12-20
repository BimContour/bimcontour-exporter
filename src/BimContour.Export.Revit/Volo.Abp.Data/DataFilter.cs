using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Data;

internal class DataFilter : IDataFilter, ISingletonDependency
{
	private readonly ConcurrentDictionary<Type, object> _filters;

	private readonly IServiceProvider _serviceProvider;

	public DataFilter(IServiceProvider serviceProvider)
	{
		_serviceProvider = serviceProvider;
		_filters = new ConcurrentDictionary<Type, object>();
	}

	public IDisposable Enable<TFilter>() where TFilter : class
	{
		return GetFilter<TFilter>().Enable();
	}

	public IDisposable Disable<TFilter>() where TFilter : class
	{
		return GetFilter<TFilter>().Disable();
	}

	public bool IsEnabled<TFilter>() where TFilter : class
	{
		return GetFilter<TFilter>().IsEnabled;
	}

	private IDataFilter<TFilter> GetFilter<TFilter>() where TFilter : class
	{
		return _filters.GetOrAdd(typeof(TFilter), () => _serviceProvider.GetRequiredService<IDataFilter<TFilter>>()) as IDataFilter<TFilter>;
	}
}
internal class DataFilter<TFilter> : IDataFilter<TFilter> where TFilter : class
{
	private readonly AbpDataFilterOptions _options;

	private readonly AsyncLocal<DataFilterState> _filter;

	public bool IsEnabled
	{
		get
		{
			EnsureInitialized();
			return _filter.Value.IsEnabled;
		}
	}

	public DataFilter(IOptions<AbpDataFilterOptions> options)
	{
		_options = options.Value;
		_filter = new AsyncLocal<DataFilterState>();
	}

	public IDisposable Enable()
	{
		if (IsEnabled)
		{
			return NullDisposable.Instance;
		}
		_filter.Value.IsEnabled = true;
		return new DisposeAction(() =>
		{
			Disable();
		});
	}

	public IDisposable Disable()
	{
		if (!IsEnabled)
		{
			return NullDisposable.Instance;
		}
		_filter.Value.IsEnabled = false;
		return new DisposeAction(() =>
		{
			Enable();
		});
	}

	private void EnsureInitialized()
	{
		if (_filter.Value == null)
		{
			_filter.Value = _options.DefaultStates.GetOrDefault(typeof(TFilter))?.Clone() ?? new DataFilterState(isEnabled: true);
		}
	}
}
