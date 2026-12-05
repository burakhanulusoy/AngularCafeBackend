using Cafe.Domain.Entities.Common;

namespace Cafe.Domain.Entities
{
    public class History : BaseEntity
    {
        public string Description { get; set; }
        public string CreatedYear { get; set; }
        public string MainDescription { get; set; }
        public string ImageUrl { get; set; }
        public string? Description2 { get; set; }


    }
}
