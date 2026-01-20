using EcomBackend.Domain.Entities.Home.SectionTwo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Home
{
    public interface ISectionTwoRepository { Task<IEnumerable<SectionTwo>> GetAsync(); Task<IEnumerable<string?>> GetCategoriesAsync(); }

}
