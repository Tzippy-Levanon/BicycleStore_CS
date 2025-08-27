using Dto_Common_Enteties;
using IDal_Repository;
using IBll_Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll_Services
{
    public class CategoryBll : ICategoryBll
    {
        ICategory_IDalRepository c;

        public CategoryBll(ICategory_IDalRepository c)
        {
            this.c = c;
        }

        //שליפת כל הקטגוריות
        public async Task<List<CategoryDto>> SelectAllAsync()
        {
            return await c.SelectAllAsync();
        }

    }
}
