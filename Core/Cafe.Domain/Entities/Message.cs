using Cafe.Domain.Entities.Common;
using Cafe.Domain.Enums;

namespace Cafe.Domain.Entities
{
    public class Message : BaseEntity
    {
        public string Name { get; set; }
        public string Content { get; set; }
        public string Email { get; set; }
        public MessageStatus MessageStatus { get; set; } = MessageStatus.Pending;




    }
}
