using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDal_Repository
{
    public interface IShoppingDetails_IDalRepository
    {
        //הוספת פרטי קניה
        public Task<int> AddAsync(ShoppingDetailsDto sh);
    }
}
