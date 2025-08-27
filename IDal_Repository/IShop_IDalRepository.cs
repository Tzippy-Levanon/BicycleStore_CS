using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDal_Repository
{
    public interface IShop_IDalRepository
    {
        //הוספת קניה
        public Task<int> AddShoppingAsync(ShoppingDto sh);

        //עדכון קניה
        public Task<int> UpdateAsync(ShoppingDto sh);

        //שליפת הקניה לפי קוד קניה
        public Task<ShoppingDto> GetById(int sId);
    }
}
