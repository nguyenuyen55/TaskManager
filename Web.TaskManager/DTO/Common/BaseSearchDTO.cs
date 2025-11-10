namespace Web.TaskManager.DTO.Common
{
    public class BaseSearchDTO
    {
        public string Keyword { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int Skip => (PageIndex - 1) * PageSize;
        public int Total { get; set; }
        public int PageTotalc=> PageSize==0?0:(int)Math.Ceiling((decimal)Total/PageSize);
    }
}
