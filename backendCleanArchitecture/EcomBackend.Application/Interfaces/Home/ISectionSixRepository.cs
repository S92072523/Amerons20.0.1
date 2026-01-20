using EcomBackend.Domain.Entities.Home.SectionSix;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Home
{
    public interface ISectionSixRepository { Task<IEnumerable<SectionSix>> GetAsync(); }

}
