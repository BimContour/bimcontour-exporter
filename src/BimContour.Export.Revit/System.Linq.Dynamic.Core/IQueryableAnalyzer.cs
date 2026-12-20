namespace System.Linq.Dynamic.Core;

internal interface IQueryableAnalyzer
{
	bool SupportsLinqToObjects(IQueryable query, IQueryProvider? provider = null);
}
