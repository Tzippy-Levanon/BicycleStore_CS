using Dto_Common_Enteties;
using IDal_Repository;

namespace Dal_Repository_Ado
{
    public class ProductAdo: Prod_IDalRepository<ProductDto>
    {
        public Task<List<ProductDto>> SelectBasicAsync()
        {
            throw new NotImplementedException();
        }

        //public Task<ProductDto> SelectByIdAsync(short pId)
        //{
        //    throw new NotImplementedException();
        //}

        public Task<List<ProductDto>> SelectByPriceAsync(double price, int type)
        {
            throw new NotImplementedException();
        }

        public Task<List<ProductDto>> SelectByCategoryAsync(short catId)
        {
            throw new NotImplementedException();
        }

        public Task<List<ProductDto>> SelectByCompanyAsync(short compId)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateAsync(short pId, int qty)
        {
            throw new NotImplementedException();
        }
    }
}