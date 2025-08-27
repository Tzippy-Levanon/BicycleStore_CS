
using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBll_Services
{
    public interface IShoppingBll
    {
        //הוספת קניה
        public Task<(int shoppingId, double totalPrice, List<ShoppingDetailsDto> outOfStock)> AddShoppingAsync(List<ShoppingDetailsDto> details);
        //עדכון קניה
        public Task<int> UpdateAsync(List<ShoppingDetailsDto> details);
        //שליפת הקניה לפי קוד קניה
        public Task<ShoppingDto> GetById(int id);
    }
}

