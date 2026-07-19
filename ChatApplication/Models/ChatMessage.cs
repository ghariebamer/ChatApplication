using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ChatApplication.Models
{
    [PrimaryKey(nameof(MessageId))]
    public class ChatMessage: BaseEntity
    {
        public int MessageId { get; set; }
        [MaxLength(200)]
        public string UserName { get; set; }
        public string Message { get; set; }

    }
}
