using System.Linq.Dynamic.Core.Validation;
using System.Reflection;

namespace System.Linq.Dynamic.Core;

internal class DefaultQueryableAnalyzer : IQueryableAnalyzer
{
	public bool SupportsLinqToObjects(IQueryable query, IQueryProvider? provider = null)
	{
		Check.NotNull(query, "query");
		provider = provider ?? query.Provider;
		Type type = provider.GetType();
		bool flag = type.GetTypeInfo().BaseType == typeof(EnumerableQuery);
		if (!flag)
		{
			if (type.Name.StartsWith("QueryTranslatorProvider"))
			{
				try
				{
					PropertyInfo property = type.GetProperty("OriginalProvider");
					if (property != null)
					{
						return property.GetValue(provider, null) is IQueryProvider provider2 && SupportsLinqToObjects(query, provider2);
					}
					return SupportsLinqToObjects(query);
				}
				catch
				{
					return false;
				}
			}
			if (type.Name.StartsWith("ExpandableQuery"))
			{
				try
				{
					PropertyInfo property2 = query.GetType().GetProperty("InnerQuery", BindingFlags.Instance | BindingFlags.NonPublic);
					if (property2 != null)
					{
						return property2.GetValue(query, null) is IQueryable query2 && SupportsLinqToObjects(query2, provider);
					}
					return SupportsLinqToObjects(query);
				}
				catch
				{
					return false;
				}
			}
		}
		return flag;
	}
}
