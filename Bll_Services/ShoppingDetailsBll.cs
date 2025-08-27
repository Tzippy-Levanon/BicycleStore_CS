using Dto_Common_Enteties;
using IBll_Services;
using IDal_Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll_Services
{
    public class ShoppingDetailsBll : IShoppingDetailsBll
    {
        IShoppingDetails_IDalRepository s;

        public ShoppingDetailsBll(IShoppingDetails_IDalRepository s)
        {
            this.s = s;
        }

        //הוספת פרטי קניה
        public async Task<int> AddAsync(ShoppingDetailsDto sh)
        {
            return await s.AddAsync(sh);
        }

    }
}