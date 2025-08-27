using IDal_Repository;
using Dto_Common_Enteties;
using IBll_Services;
namespace Bll_Services
{
    public class ProductBll : IProductBll
    {
        IProd_IDalRepository p;

        public ProductBll(IProd_IDalRepository p)
        {
            this.p = p;
        }

        //שליפת כל המוצרים
        public async Task<List<ProductDto>> SelectBasicAsync()
        {
            return await p.SelectBasicAsync();
        }

        //שליפת מוצרים לפי סינון
        public async Task<List<ProductDto>> Filter(double? minPrice, double? maxEqPrice, string? compName, string? catName)
        {
            return await p.Filter(maxEqPrice, minPrice, compName, catName);
        }

        //עדכון מוצר
        public async Task<int> UpdateAsync(int pId, int qty)
        {
            var product = await p.GetById(pId);

            if (product == null)
                return -1;
            if (product.QtyInInventory - qty < 0)
            {
                Console.WriteLine("there are not anough qty in the inventory");
                return -1;
            }
            return await p.UpdateAsync(pId, qty);
        }

        //שליפה מוצר לפי קוד מוצר
        public async Task<ProductDto> GetById(int pId)
        {
            return await p.GetById(pId);
        }
    }
}