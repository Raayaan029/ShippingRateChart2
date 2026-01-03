namespace ShippingRatePortal.Application.Dto
{
    public class PageResult<T>
    {
        public IEnumerable<T> Data { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalData { get; set; }
        public int CurrentPage { get; set; }
    }

    public class PagedRequestDto
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
        public string? SortColumn { get; set; }
        public bool IsAscending { get; set; } = false;
    }

}

