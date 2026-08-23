namespace TrainingCenterDataAccess.Common
{
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);

        public static PagedResult<T> Create(List<T> items, int totalCount, int pageNumber, int pageSize)
        {
            return new PagedResult<T>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public PagedResult<TDest> WithItems<TDest>(List<TDest> mappedItems)
        {
            return new PagedResult<TDest>
            {
                Items = mappedItems,
                TotalCount = TotalCount,
                PageNumber = PageNumber,
                PageSize = PageSize
            };
        }
    }
}
