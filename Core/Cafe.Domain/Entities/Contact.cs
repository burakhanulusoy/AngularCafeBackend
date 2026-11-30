using Cafe.Domain.Entities.Common;

namespace Cafe.Domain.Entities
{
    public class Contact : BaseEntity
    {
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string MapUrl { get; set; }
        public TimeOnly StartingHour { get; set; }
        public TimeOnly ClosingHour { get; set; }

    }
}
