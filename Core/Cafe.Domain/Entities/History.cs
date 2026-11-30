using Cafe.Domain.Entities.Common;

namespace Cafe.Domain.Entities
{
    public class History : BaseEntity
    {
        public string Description { get; set; }
        public string CreatedYear { get; set; }
        public string CreatedMonth { get; set; }
        public string CreatedDay { get; set; }



    }
}
