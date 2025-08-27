using Dto_Common_Enteties;
using IDal_Repository;
namespace Dal_Repository_Mock
{
    public class ProductMock : Prod_IDalRepository<ProductDto>
    {
        public static List<ProductDto> lp = new List<ProductDto>();
        static ProductMock()
        {
            lp.Add(new ProductDto() { ProdId = 1, ProdName = "aaa", ProdDesc = "bbb", Price = 1, CategoryId = 1, CompanyId = 1, Image = "", LastDateUpdate = new DateTime(2000 - 10 - 10), QtyInInventory = 3 });
            lp.Add(new ProductDto() { ProdId = 2, ProdName = "bbb", ProdDesc = "bbb", Price = 1, CategoryId = 1, CompanyId = 1, Image = "", LastDateUpdate = new DateTime(2000 - 10 - 10), QtyInInventory = 3 });
            lp.Add(new ProductDto() { ProdId = 2, ProdName = "ccc", ProdDesc = "bbb", Price = 1, CategoryId = 1, CompanyId = 1, Image = "", LastDateUpdate = new DateTime(2000 - 10 - 10), QtyInInventory = 3 });
        }

        public async Task<List<ProductDto>> SelectBasicAsync()
        {
            return lp;
        }

        //public async Task<ProductDto> SelectByIdAsync(short pId)
        //{
        //    return lp.FirstOrDefault(x => x.ProdId == pId);
        //}

        public async Task<List<ProductDto>> SelectByPriceAsync(double price, int type)
        {
            if (type == -1)
                return lp.FindAll(x => x.Price < price);
            if (type == -1)
                return lp.FindAll(x => x.Price == price);
            if (type == 1)
                return lp.FindAll(x => x.Price > price);
            return null;
        }

        public async Task<List<ProductDto>> SelectByCategoryAsync(short catId)
        {
            return lp.FindAll(x => x.CategoryId == catId);
        }

        public async Task<List<ProductDto>> SelectByCompanyAsync(short compId)
        {
            return lp.FindAll(x => x.CompanyId == compId);
        }

        public async Task<int> UpdateAsync(short pId, int qty)
        {
            ProductDto p = lp.FirstOrDefault(x => x.ProdId == pId);
            if (p == null)
                return 0;
            return 1;
        }
    }
}