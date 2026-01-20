using EcomBackend.Domain.Entities.Home.SectionFour;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Home
{
    public interface ISectionFourRepository { Task<IEnumerable<SectionFour>> GetAsync(); }

}
