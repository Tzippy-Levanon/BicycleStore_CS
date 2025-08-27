
using Bll_Services;
using Dto_Common_Enteties;
using IBll_Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ShoppingController : ControllerBase
    {
        IShoppingBll s;

        public ShoppingController(IShoppingBll s)
        {
            this.s = s;
        }

        [HttpPost]
        //הוספת קניה
        public async Task<IActionResult> PostAsync(List<ShoppingDetailsDto> details)
        {
            var (shoppingId, totalPrice, outOfStock) = await s.AddShoppingAsync(details);

            if (shoppingId == -1)
            {
                return BadRequest(new { message = "Some items are out of stock or invalid input" });
            }

            return Ok(new { shoppingId, totalPrice, outOfStock });
        }

        [HttpPatch]
        //עדכון קניה
        public async Task<int> PatchAsync(List<ShoppingDetailsDto> l)
        {
            return await s.UpdateAsync(l);
        }


    }
}

