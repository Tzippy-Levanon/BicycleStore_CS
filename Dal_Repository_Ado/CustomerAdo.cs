using Dto_Common_Enteties;
using IDal_Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository_Ado
{
    public class CustomerAdo : Cust_IDalRepository<CustomerDto>
    {
        public Task<int> AddAsync(CustomerDto c)
        {
            throw new NotImplementedException();
        }
    }
}
