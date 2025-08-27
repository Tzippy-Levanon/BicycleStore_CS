using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDal_Repository
{
    public interface ICategory_IDalRepository
    {
        //שליפת כל הקטגוריות
        public Task<List<CategoryDto>> SelectAllAsync();
    }
}
