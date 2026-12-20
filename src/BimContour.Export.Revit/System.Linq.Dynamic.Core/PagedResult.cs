namespace System.Linq.Dynamic.Core;

internal class PagedResult
{
	public IQueryable Queryable { get; set; }

	public int CurrentPage { get; set; }

	public int PageCount { get; set; }

	public int PageSize { get; set; }

	public int RowCount { get; set; }
}
internal class PagedResult<TSource> : PagedResult
{
	public new IQueryable<TSource> Queryable { get; set; }
}
