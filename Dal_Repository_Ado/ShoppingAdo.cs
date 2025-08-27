using Dto_Common_Enteties;
using IDal_Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository_Ado
{
    public class ShoppingAdo : Shop_IDalRepository<ShoppingDto>
    {
        public Task<int> AddAsync(ShoppingDto s)
        {
            throw new NotImplementedException();
        }
    }
}
