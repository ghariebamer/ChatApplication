using System.Data;

namespace ChatApplication.Models
{
    public class BaseEntity
    {
        public string CreatedBy { get; set; }
        public DateTimeOffset CreatedOn { get; set; } = DateTime.Now;
        public DateTimeOffset UpdateOn  { get; set; }= DateTime.Now;
    }
}
