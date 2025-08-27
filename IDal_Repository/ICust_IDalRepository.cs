using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDal_Repository
{
    public interface ICust_IDalRepository
    {
        //שליפת כל הלקוחות
        public Task<List<CustomerDto>> SelectAllAsync();

        //הוספת לקוח
        public Task<int> AddAsync(CustomerDto c);

        //שליפת לקוח לפי קוד הלקוח
        public Task<CustomerDto> GetById(int cId);
    }
}
