using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Domain.Entities.Home.SectionFive
{
    public class SectionFive
    {
        public int Id { get; set; }
        public string? ImageUrl { get; set; }
        public string? Heading { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
