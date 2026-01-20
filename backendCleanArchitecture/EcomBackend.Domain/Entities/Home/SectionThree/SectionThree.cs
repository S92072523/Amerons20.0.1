using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Domain.Entities.Home.SectionThree
{
    public class SectionThree
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = null!;
        public string? Url { get; set; }
        public int RowNumber { get; set; }
        public int ColumnNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
