using EcomBackend.Domain.Entities.Home.SectionOne;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Home
{
    public interface ISectionOneRepository { Task<IEnumerable<SectionOne>> GetAsync(); }

}
