using EcomBackend.Domain.Entities.Home.SectionThree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Home
{
    public interface ISectionThreeRepository { Task<IEnumerable<SectionThree>> GetAsync(); }

}
