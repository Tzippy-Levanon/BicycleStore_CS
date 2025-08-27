using Dto_Common_Enteties;
using IBll_Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ShoppingDetailsController : ControllerBase
    {
        IShoppingDetailsBll s;

        public ShoppingDetailsController(IShoppingDetailsBll s)
        {
            this.s = s;

        }

        [HttpPost]
        //הוספת פרטי קניה
        public async Task<int> PostAsync(ShoppingDetailsDto sh)
        {
            return await s.AddAsync(sh);
        }

    }
}
