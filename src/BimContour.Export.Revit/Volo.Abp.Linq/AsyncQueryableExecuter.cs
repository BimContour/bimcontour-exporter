using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Linq;

internal class AsyncQueryableExecuter : IAsyncQueryableExecuter, ISingletonDependency
{
	protected IEnumerable<IAsyncQueryableProvider> Providers { get; }

	public AsyncQueryableExecuter(IEnumerable<IAsyncQueryableProvider> providers)
	{
		Providers = providers;
	}

	protected virtual IAsyncQueryableProvider? FindProvider<T>(IQueryable<T> queryable)
	{
		return Providers.FirstOrDefault((IAsyncQueryableProvider p) => p.CanExecute(queryable));
	}

	public Task<bool> ContainsAsync<T>(IQueryable<T> queryable, T item, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Contains(item));
		}
		return asyncQueryableProvider.ContainsAsync(queryable, item, cancellationToken);
	}

	public Task<bool> AnyAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Any());
		}
		return asyncQueryableProvider.AnyAsync(queryable, cancellationToken);
	}

	public Task<bool> AnyAsync<T>(IQueryable<T> queryable, Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Any(predicate));
		}
		return asyncQueryableProvider.AnyAsync(queryable, predicate, cancellationToken);
	}

	public Task<bool> AllAsync<T>(IQueryable<T> queryable, Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.All(predicate));
		}
		return asyncQueryableProvider.AllAsync(queryable, predicate, cancellationToken);
	}

	public Task<int> CountAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Count());
		}
		return asyncQueryableProvider.CountAsync(queryable, cancellationToken);
	}

	public Task<int> CountAsync<T>(IQueryable<T> queryable, Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Count(predicate));
		}
		return asyncQueryableProvider.CountAsync(queryable, predicate, cancellationToken);
	}

	public Task<long> LongCountAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.LongCount());
		}
		return asyncQueryableProvider.LongCountAsync(queryable, cancellationToken);
	}

	public Task<long> LongCountAsync<T>(IQueryable<T> queryable, Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.LongCount(predicate));
		}
		return asyncQueryableProvider.LongCountAsync(queryable, predicate, cancellationToken);
	}

	public Task<T> FirstAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.First());
		}
		return asyncQueryableProvider.FirstAsync(queryable, cancellationToken);
	}

	public Task<T> FirstAsync<T>(IQueryable<T> queryable, Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.First(predicate));
		}
		return asyncQueryableProvider.FirstAsync(queryable, predicate, cancellationToken);
	}

	public Task<T?> FirstOrDefaultAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider != null)
		{
			return asyncQueryableProvider.FirstOrDefaultAsync(queryable, cancellationToken);
		}
		return Task.FromResult(queryable.FirstOrDefault());
	}

	public Task<T?> FirstOrDefaultAsync<T>(IQueryable<T> queryable, Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider != null)
		{
			return asyncQueryableProvider.FirstOrDefaultAsync(queryable, predicate, cancellationToken);
		}
		return Task.FromResult(queryable.FirstOrDefault(predicate));
	}

	public Task<T> LastAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Last());
		}
		return asyncQueryableProvider.LastAsync(queryable, cancellationToken);
	}

	public Task<T> LastAsync<T>(IQueryable<T> queryable, Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Last(predicate));
		}
		return asyncQueryableProvider.LastAsync(queryable, predicate, cancellationToken);
	}

	public Task<T?> LastOrDefaultAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider != null)
		{
			return asyncQueryableProvider.LastOrDefaultAsync(queryable, cancellationToken);
		}
		return Task.FromResult(queryable.LastOrDefault());
	}

	public Task<T?> LastOrDefaultAsync<T>(IQueryable<T> queryable, Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider != null)
		{
			return asyncQueryableProvider.LastOrDefaultAsync(queryable, predicate, cancellationToken);
		}
		return Task.FromResult(queryable.LastOrDefault(predicate));
	}

	public Task<T> SingleAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Single());
		}
		return asyncQueryableProvider.SingleAsync(queryable, cancellationToken);
	}

	public Task<T> SingleAsync<T>(IQueryable<T> queryable, Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Single(predicate));
		}
		return asyncQueryableProvider.SingleAsync(queryable, predicate, cancellationToken);
	}

	public Task<T?> SingleOrDefaultAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider != null)
		{
			return asyncQueryableProvider.SingleOrDefaultAsync(queryable, cancellationToken);
		}
		return Task.FromResult(queryable.SingleOrDefault());
	}

	public Task<T?> SingleOrDefaultAsync<T>(IQueryable<T> queryable, Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider != null)
		{
			return asyncQueryableProvider.SingleOrDefaultAsync(queryable, predicate, cancellationToken);
		}
		return Task.FromResult(queryable.SingleOrDefault(predicate));
	}

	public Task<T> MinAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider != null)
		{
			return asyncQueryableProvider.MinAsync(queryable, cancellationToken);
		}
		return Task.FromResult(queryable.Min());
	}

	public Task<TResult> MinAsync<T, TResult>(IQueryable<T> queryable, Expression<Func<T, TResult>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider != null)
		{
			return asyncQueryableProvider.MinAsync(queryable, selector, cancellationToken);
		}
		return Task.FromResult(queryable.Min(selector));
	}

	public Task<T> MaxAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider != null)
		{
			return asyncQueryableProvider.MaxAsync(queryable, cancellationToken);
		}
		return Task.FromResult(queryable.Max());
	}

	public Task<TResult> MaxAsync<T, TResult>(IQueryable<T> queryable, Expression<Func<T, TResult>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider != null)
		{
			return asyncQueryableProvider.MaxAsync(queryable, selector, cancellationToken);
		}
		return Task.FromResult(queryable.Max(selector));
	}

	public Task<decimal> SumAsync(IQueryable<decimal> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum());
		}
		return asyncQueryableProvider.SumAsync(queryable, cancellationToken);
	}

	public Task<decimal?> SumAsync(IQueryable<decimal?> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum());
		}
		return asyncQueryableProvider.SumAsync(queryable, cancellationToken);
	}

	public Task<decimal> SumAsync<T>(IQueryable<T> queryable, Expression<Func<T, decimal>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum(selector));
		}
		return asyncQueryableProvider.SumAsync(queryable, selector, cancellationToken);
	}

	public Task<decimal?> SumAsync<T>(IQueryable<T> queryable, Expression<Func<T, decimal?>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum(selector));
		}
		return asyncQueryableProvider.SumAsync(queryable, selector, cancellationToken);
	}

	public Task<int> SumAsync(IQueryable<int> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum());
		}
		return asyncQueryableProvider.SumAsync(queryable, cancellationToken);
	}

	public Task<int?> SumAsync(IQueryable<int?> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum());
		}
		return asyncQueryableProvider.SumAsync(queryable, cancellationToken);
	}

	public Task<int> SumAsync<T>(IQueryable<T> queryable, Expression<Func<T, int>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum(selector));
		}
		return asyncQueryableProvider.SumAsync(queryable, selector, cancellationToken);
	}

	public Task<int?> SumAsync<T>(IQueryable<T> queryable, Expression<Func<T, int?>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum(selector));
		}
		return asyncQueryableProvider.SumAsync(queryable, selector, cancellationToken);
	}

	public Task<long> SumAsync(IQueryable<long> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum());
		}
		return asyncQueryableProvider.SumAsync(queryable, cancellationToken);
	}

	public Task<long?> SumAsync(IQueryable<long?> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum());
		}
		return asyncQueryableProvider.SumAsync(queryable, cancellationToken);
	}

	public Task<long> SumAsync<T>(IQueryable<T> queryable, Expression<Func<T, long>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum(selector));
		}
		return asyncQueryableProvider.SumAsync(queryable, selector, cancellationToken);
	}

	public Task<long?> SumAsync<T>(IQueryable<T> queryable, Expression<Func<T, long?>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum(selector));
		}
		return asyncQueryableProvider.SumAsync(queryable, selector, cancellationToken);
	}

	public Task<double> SumAsync(IQueryable<double> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum());
		}
		return asyncQueryableProvider.SumAsync(queryable, cancellationToken);
	}

	public Task<double?> SumAsync(IQueryable<double?> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum());
		}
		return asyncQueryableProvider.SumAsync(queryable, cancellationToken);
	}

	public Task<double> SumAsync<T>(IQueryable<T> queryable, Expression<Func<T, double>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum(selector));
		}
		return asyncQueryableProvider.SumAsync(queryable, selector, cancellationToken);
	}

	public Task<double?> SumAsync<T>(IQueryable<T> queryable, Expression<Func<T, double?>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum(selector));
		}
		return asyncQueryableProvider.SumAsync(queryable, selector, cancellationToken);
	}

	public Task<float> SumAsync(IQueryable<float> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum());
		}
		return asyncQueryableProvider.SumAsync(queryable, cancellationToken);
	}

	public Task<float?> SumAsync(IQueryable<float?> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum());
		}
		return asyncQueryableProvider.SumAsync(queryable, cancellationToken);
	}

	public Task<float> SumAsync<T>(IQueryable<T> queryable, Expression<Func<T, float>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum(selector));
		}
		return asyncQueryableProvider.SumAsync(queryable, selector, cancellationToken);
	}

	public Task<float?> SumAsync<T>(IQueryable<T> queryable, Expression<Func<T, float?>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Sum(selector));
		}
		return asyncQueryableProvider.SumAsync(queryable, selector, cancellationToken);
	}

	public Task<decimal> AverageAsync(IQueryable<decimal> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average());
		}
		return asyncQueryableProvider.AverageAsync(queryable, cancellationToken);
	}

	public Task<decimal?> AverageAsync(IQueryable<decimal?> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average());
		}
		return asyncQueryableProvider.AverageAsync(queryable, cancellationToken);
	}

	public Task<decimal> AverageAsync<T>(IQueryable<T> queryable, Expression<Func<T, decimal>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average(selector));
		}
		return asyncQueryableProvider.AverageAsync(queryable, selector, cancellationToken);
	}

	public Task<decimal?> AverageAsync<T>(IQueryable<T> queryable, Expression<Func<T, decimal?>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average(selector));
		}
		return asyncQueryableProvider.AverageAsync(queryable, selector, cancellationToken);
	}

	public Task<double> AverageAsync(IQueryable<int> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average());
		}
		return asyncQueryableProvider.AverageAsync(queryable, cancellationToken);
	}

	public Task<double?> AverageAsync(IQueryable<int?> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average());
		}
		return asyncQueryableProvider.AverageAsync(queryable, cancellationToken);
	}

	public Task<double> AverageAsync<T>(IQueryable<T> queryable, Expression<Func<T, int>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average(selector));
		}
		return asyncQueryableProvider.AverageAsync(queryable, selector, cancellationToken);
	}

	public Task<double?> AverageAsync<T>(IQueryable<T> queryable, Expression<Func<T, int?>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average(selector));
		}
		return asyncQueryableProvider.AverageAsync(queryable, selector, cancellationToken);
	}

	public Task<double> AverageAsync(IQueryable<long> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average());
		}
		return asyncQueryableProvider.AverageAsync(queryable, cancellationToken);
	}

	public Task<double?> AverageAsync(IQueryable<long?> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average());
		}
		return asyncQueryableProvider.AverageAsync(queryable, cancellationToken);
	}

	public Task<double> AverageAsync<T>(IQueryable<T> queryable, Expression<Func<T, long>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average(selector));
		}
		return asyncQueryableProvider.AverageAsync(queryable, selector, cancellationToken);
	}

	public Task<double?> AverageAsync<T>(IQueryable<T> queryable, Expression<Func<T, long?>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average(selector));
		}
		return asyncQueryableProvider.AverageAsync(queryable, selector, cancellationToken);
	}

	public Task<double> AverageAsync(IQueryable<double> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average());
		}
		return asyncQueryableProvider.AverageAsync(queryable, cancellationToken);
	}

	public Task<double?> AverageAsync(IQueryable<double?> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average());
		}
		return asyncQueryableProvider.AverageAsync(queryable, cancellationToken);
	}

	public Task<double> AverageAsync<T>(IQueryable<T> queryable, Expression<Func<T, double>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average(selector));
		}
		return asyncQueryableProvider.AverageAsync(queryable, selector, cancellationToken);
	}

	public Task<double?> AverageAsync<T>(IQueryable<T> queryable, Expression<Func<T, double?>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average(selector));
		}
		return asyncQueryableProvider.AverageAsync(queryable, selector, cancellationToken);
	}

	public Task<float> AverageAsync(IQueryable<float> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average());
		}
		return asyncQueryableProvider.AverageAsync(queryable, cancellationToken);
	}

	public Task<float?> AverageAsync(IQueryable<float?> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average());
		}
		return asyncQueryableProvider.AverageAsync(queryable, cancellationToken);
	}

	public Task<float> AverageAsync<T>(IQueryable<T> queryable, Expression<Func<T, float>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average(selector));
		}
		return asyncQueryableProvider.AverageAsync(queryable, selector, cancellationToken);
	}

	public Task<float?> AverageAsync<T>(IQueryable<T> queryable, Expression<Func<T, float?>> selector, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.Average(selector));
		}
		return asyncQueryableProvider.AverageAsync(queryable, selector, cancellationToken);
	}

	public Task<List<T>> ToListAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.ToList());
		}
		return asyncQueryableProvider.ToListAsync(queryable, cancellationToken);
	}

	public Task<T[]> ToArrayAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default(CancellationToken))
	{
		IAsyncQueryableProvider asyncQueryableProvider = FindProvider(queryable);
		if (asyncQueryableProvider == null)
		{
			return Task.FromResult(queryable.ToArray());
		}
		return asyncQueryableProvider.ToArrayAsync(queryable, cancellationToken);
	}
}
