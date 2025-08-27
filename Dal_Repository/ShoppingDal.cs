using Dal_Repository.Models;
using Dto_Common_Enteties;
using IDal_Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository
{
    public class ShoppingDal : IShop_IDalRepository
    {
        OurStoreContext db;

        public ShoppingDal(OurStoreContext db)
        {
            this.db = db;
        }

        //הוספת קניה
        public async Task<int> AddShoppingAsync(ShoppingDto s)
        {
            var x = Converters.ShoppingConverters.ToShopping(s);
            db.Shoppings.Add(x);
            int y = await db.SaveChangesAsync();
            if (y == 1)
            {
                return x.ShoppingId;
            }
            return 0;
        }

        //שליפת קניה לפי קוד קניה
        public async Task<ShoppingDto> GetById(int sId)
        {
            if (db == null)
            {
                return null;
            }
            var q = await db.Shoppings.ToListAsync();
            var r = q.FirstOrDefault(o => o.ShoppingId == sId);
            if (r != null)
            {
                return Converters.ShoppingConverters.ToShoppingDto(r);
            }
            return null;
        }

        //עדכון קניה
        public async Task<int> UpdateAsync(ShoppingDto t)
        {
            var existing = await db.Shoppings.FindAsync(t.ShoppingId);
            if (existing != null)
            {
                existing.IsPayed = t.IsPayed;
                return await db.SaveChangesAsync();
            }
            return 0;
        }
    }
}