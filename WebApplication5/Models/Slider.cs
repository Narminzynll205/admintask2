using WebApplication5.Models.Common;

namespace WebApplication5.Models
{
    public class Slider : BaseEntity
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; }

        public IFormFile ImageFile { get; set; }

    }
}
