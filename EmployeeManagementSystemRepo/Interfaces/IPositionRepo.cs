using StockApp.Core2.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystemApp.Repo2.Interfaces
{
    public interface IPositionRepo : IGenericRepo<Position>
    {
        Position? GetByName(string name);


    }
}
