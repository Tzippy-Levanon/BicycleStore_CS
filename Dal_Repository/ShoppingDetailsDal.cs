using Dal_Repository.Models;
using Dto_Common_Enteties;
using IDal_Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository
{
    public class ShoppingDetailsDal : IShoppingDetails_IDalRepository
    {
        OurStoreContext db;

        public ShoppingDetailsDal(OurStoreContext db)
        {
            this.db = db;
        }

        //הוספת פרטי קניה
        public async Task<int> AddAsync(ShoppingDetailsDto s)
        {
            db.ShoppingDetails.Add(Converters.ShoppingDetailsConverters.ToShoppingDetail(s));
            int x = await db.SaveChangesAsync();
            return x;
        }

    }
}