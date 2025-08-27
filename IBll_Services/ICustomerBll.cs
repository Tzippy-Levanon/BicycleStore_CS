using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBll_Services
{
    public interface ICustomerBll
    {
        //שליפת כל הלקוחות
        public Task<List<CustomerDto>> SelectAllAsync();

        //הוספת לקוח
        public Task<int> AddAsync(CustomerDto c);

        //שליפת לקוח לפי קוד הלקוח
        public Task<CustomerDto> GetById(int cId);
    }
}
