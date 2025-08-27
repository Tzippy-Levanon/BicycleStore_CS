using Dto_Common_Enteties;
using IBll_Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class CompanyController : ControllerBase
    {
        ICompanyBll c;

        public CompanyController(ICompanyBll c)
        {
            this.c = c;

        }

        [HttpGet]
        //שליפת כל החברות
        public async Task<List<CompanyDto>> GetAllAsync()
        {
            return await c.SelectAllAsync();
        }

    }
}
