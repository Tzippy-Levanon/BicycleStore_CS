using Microsoft.AspNetCore.Mvc;
using Dto_Common_Enteties;
using IBll_Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class CustomerController : ControllerBase
    {
        ICustomerBll c;

        public CustomerController(ICustomerBll c)
        {
            this.c = c;

        }

        [HttpPost]
        //הוספת לקוח
        public async Task<int> PostAsync(CustomerDto cust)
        {
            return await c.AddAsync(cust);
        }

        [HttpGet]
        //שליפת כל הלקוחות
        public async Task<List<CustomerDto>> GetAllAsync()
        {
            return await c.SelectAllAsync();
        }
    }
}
