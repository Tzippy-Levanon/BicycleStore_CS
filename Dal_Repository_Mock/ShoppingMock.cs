using Dto_Common_Enteties;
using IDal_Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository_Mock
{
    public class ShoppingMock : Shop_IDalRepository<ShoppingDto>
    {
        public static List<ShoppingDto> ls = new List<ShoppingDto>();
        static ShoppingMock()
        {
            ls.Add(new ShoppingDto() { ShoppingId = 1, ShoppingDate = new DateTime(), CustId = 1, SumToPay = 10, Note = "nj" });
            ls.Add(new ShoppingDto() { ShoppingId = 2, ShoppingDate = new DateTime(), CustId = 2, SumToPay = 15 });
            ls.Add(new ShoppingDto() { ShoppingId = 3, ShoppingDate = new DateTime(), CustId = 3, SumToPay = 20 });
        }

        public async Task<int> AddAsync(ShoppingDto s)
        {
            ls.Add(s);
            return 1;
        }
    }
}
