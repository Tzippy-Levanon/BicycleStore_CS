using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDal_Repository
{
    public interface IProd_IDalRepository
    {
        //שליפת 32 המוצרים שהתעדכנו אחרונים
        public Task<List<ProductDto>> SelectBasicAsync();

        //שליפת המוצרים עם סינונים
        public Task<List<ProductDto>> Filter(double? minPrice, double? maxEqPrice, string? compName, string? catName);

        //עדכון המוצר
        public Task<int> UpdateAsync(int pId, int qty);

        //שליפת מוצר לפי קוד מוצר
        public Task<ProductDto> GetById(int pId);


    }
}
