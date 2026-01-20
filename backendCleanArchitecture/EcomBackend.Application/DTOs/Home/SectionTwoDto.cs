using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Application.DTOs.Home
{
    public class SectionTwoDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Url { get; set; }
        public string? ImageUrl { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public int RowNumber { get; set; }
        public int ColumnNumber { get; set; }
    }

}
