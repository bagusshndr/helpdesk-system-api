namespace Helpdesk.Api.Models
{
    public class PagedResult<T>
    {
        public int page { get; set; }
        public int limit { get; set; }
        public int total { get; set; }
        public IEnumerable<T> data { get; set; }
    }
}
