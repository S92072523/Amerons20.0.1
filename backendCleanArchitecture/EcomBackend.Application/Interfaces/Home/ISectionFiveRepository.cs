using EcomBackend.Domain.Entities.Home.SectionFive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Home
{
    public interface ISectionFiveRepository { Task<IEnumerable<SectionFive>> GetAsync(); }

}
