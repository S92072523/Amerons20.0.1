using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Application.DTOs.Home
{
    public class SectionOneDto
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = "";
        public int RowNumber { get; set; }
        public int ColumnNumber { get; set; }
        public string? Url { get; set; }
    }

}
