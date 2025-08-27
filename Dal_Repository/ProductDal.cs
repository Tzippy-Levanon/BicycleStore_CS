using Dal_Repository.Models;
using Dto_Common_Enteties;
using IDal_Repository;
using Microsoft.EntityFrameworkCore;
using System;

namespace Dal_Repository
{
    public class ProductDal : IProd_IDalRepository
    {
        OurStoreContext db;

        public ProductDal(OurStoreContext db)
        {
            this.db = db;
        }

        //שליפה 32 המוצרים שהתעדכנו אחרונים
        public async Task<List<ProductDto>> SelectBasicAsync()
        {
            var q = await db.Products.Include(x => x.Category).Include(x => x.Company).OrderByDescending(x => x.LastDateUpdate).Take(32).ToListAsync();
            return Converters.ProductConverters.ToListProductDto(q);
        }

        //quaryString שליפת המוצרים עם סינונים עם שימוש ב
        public async Task<List<ProductDto>> Filter(double? minPrice, double? maxEqPrice, string? compName, string? catName)
        {
            var q = await db.Products.Include(x => x.Category).Include(x => x.Company).ToListAsync();
            var list = q;
            //מחיר מקסימלי
            if (maxEqPrice != null)
                list = list.FindAll(o => o.Price >= maxEqPrice);
            //מחיר מינימלי
            if (minPrice != null)
                list = list.FindAll(o => o.Price <= minPrice);
            //לפי חברה
            if (compName != null && catName != "")
                list = list.FindAll(o => o.Company.CompanyName == compName);
            //לפי קטגוריה
            if (catName != null && catName != "")
                list = list.FindAll(o => o.Category.CategoryName == catName);
            return Converters.ProductConverters.ToListProductDto(list);
        }

        //עדכון מוצר
        public async Task<int> UpdateAsync(int pId, int qty)
        {
            var q = await db.Products.ToListAsync();
            var product = q.FirstOrDefault(o => o.ProdId == pId);
            if (product == null)
                return -1;

            int qu = product.QtyInInventory - qty;

            product.QtyInInventory = qu;
            product.LastDateUpdate = DateTime.Now;
            int x = await db.SaveChangesAsync();
            return x;
        }

        //שליפת מוצר לפי קוד מוצר
        public async Task<ProductDto> GetById(int pId)
        {
            if (db == null)
            {
                return null;
            }
            var q = await db.Products.ToListAsync();
            var r = q.FirstOrDefault(o => o.ProdId == pId);
            if (r != null)
            {
                return Converters.ProductConverters.ToProductDto(r);
            }
            return null;
        }
    }
}