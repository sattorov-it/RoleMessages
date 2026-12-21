namespace Application.Common;

public class PageQuery
{
    private int _page = 1;
    private int _pageSize = 20;

    public int Page
    {
        get => _page;
        set => _page = Math.Clamp(value, 1, 1_000_000);
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = Math.Clamp(value, 1, 100);
    }

    public int Skip => (Page - 1) * PageSize;

    public PagedResult<T> ToResult<T>(List<T> items, int totalCount)
    {
        return new PagedResult<T> { Items = items, Page = Page, PageSize = PageSize, TotalCount = totalCount };
    }
}
