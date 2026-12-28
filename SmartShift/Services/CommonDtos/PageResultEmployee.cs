using SmartShift.Models;

namespace SmartShift.Services.CommonDtos
{
    public class PageResultEmployee
    {
        public List<Employee>? Items { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int Totalcount { get; set; }
        public int Totalpage { get; set; }
    }
}
