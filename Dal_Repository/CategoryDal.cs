using Dal_Repository.Models;
using Dto_Common_Enteties;
using IDal_Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository
{
    public class CategoryDal : ICategory_IDalRepository
    {
        OurStoreContext db;

        public CategoryDal(OurStoreContext db)
        {
            this.db = db;
        }

        //שליפת כל הקטגוריות
        public async Task<List<CategoryDto>> SelectAllAsync()
        {
            var q = await db.Categories.ToListAsync();
            return Converters.CategoryConverters.ToListCategoryDto(q);
        }
    }
}
