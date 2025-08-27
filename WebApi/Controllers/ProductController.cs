using Microsoft.AspNetCore.Mvc;
using Dto_Common_Enteties;
using IBll_Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ProductController : ControllerBase
    {
        IProductBll p;

        public ProductController(IProductBll p)
        {
            this.p = p;

        }

        [HttpGet]
        //שליפת 32 המוצרים שהתעדכנו אחרונים
        public async Task<List<ProductDto>> GetBasicAsync()
        {
            var list = await p.SelectBasicAsync();
            foreach (var item in list)
            {
                item.Image = $"{Request.Scheme}://{Request.Host}/Uploads/{item.Image}";

            }
            return list;
        }

        [HttpGet("filter")]
        //שליפת המוצרים עם סינונים
        public async Task<List<ProductDto>> Filter(double? minPrice, double? maxEqPrice, string? compName, string? catName)
        {
            var list = await p.Filter(minPrice, maxEqPrice, compName, catName);
            foreach (var item in list)
            {
                item.Image = $"{Request.Scheme}://{Request.Host}/Uploads/{item.Image}";

            }
            return list;
        }

        [HttpPatch]
        //עדכון המוצר
        public async Task<int> UpdateAsync(short pId, int qty)
        {
            return await p.UpdateAsync(pId, qty);
        }
    }
}
