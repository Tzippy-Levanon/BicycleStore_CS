using Dto_Common_Enteties;
using IBll_Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class CategoryController : ControllerBase
    {
        ICategoryBll c;

        public CategoryController(ICategoryBll c)
        {
            this.c = c;
        }

        [HttpGet]
        //שליפת כל הקטגוריות
        public async Task<List<CategoryDto>> GetAllAsync()
        {
            return await c.SelectAllAsync();
        }

    }
}
