using EcomBackend.Domain.Entities.Home.SectionSeven;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Home
{
    public interface ISectionSevenRepository { 
        Task<IEnumerable<SectionSeven>> GetAsync(); 
        }
}
