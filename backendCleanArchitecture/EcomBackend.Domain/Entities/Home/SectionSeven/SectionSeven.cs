using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Domain.Entities.Home.SectionSeven
{
    public class SectionSeven
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = null!;
        public int RowNumber { get; set; }
        public int ColumnNumber { get; set; }
        public string? Url { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
