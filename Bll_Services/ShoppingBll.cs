using Dto_Common_Enteties;
using IDal_Repository;
using IBll_Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll_Services
{
    public class ShoppingBll : IShoppingBll
    {

        IShop_IDalRepository sh;
        IShoppingDetails_IDalRepository sd;
        IProd_IDalRepository p;
        ICust_IDalRepository c;

        public ShoppingBll(IShop_IDalRepository sh, IShoppingDetails_IDalRepository sd, IProd_IDalRepository p, ICust_IDalRepository c)
        {
            this.sh = sh;
            this.sd = sd;
            this.p = p;
            this.c = c;
        }

        //פונקציה להוספת קניה שמחזירה קוד קניה,המחיר הסופי של הקניה,רשימה של מוצרים שאין אפשרות לקנות כי אין מספיק במלאי, 
        public async Task<(int shoppingId, double totalPrice, List<ShoppingDetailsDto> outOfStock)> AddShoppingAsync(List<ShoppingDetailsDto> details)
        {
            if (details == null || !details.Any())
                return (-1, 0, null);

            // בדיקה אם יש חוסרים במלאי
            var outOfStock = await IsInInventory(details);
            if (outOfStock.Count > 0)
            {
                return (-1, 0, outOfStock);
            }

            // חישוב מחיר הקניה
            double totalPrice = await CalcPrice(details);

            // יצירת קניה חדשה
            ShoppingDto shopping = new ShoppingDto
            {
                ShoppingDate = DateTime.Now,
                CustId = details[0].CustId,
                SumToPay = totalPrice
            };
            var shoppingId = await sh.AddShoppingAsync(shopping);
            foreach (var item in details)
            {
                if (item != null)
                {
                    item.ShoppingId = shoppingId;
                    await sd.AddAsync(item);
                }
            }
            return (shoppingId, totalPrice, outOfStock);
        }

        //פונקציה לחישוב מחיר הקניה
        public async Task<double> CalcPrice(List<ShoppingDetailsDto> details)
        {
            double price = 0;
            //מעבר אל כל המוצרים של הקניה
            foreach (var item in details)
            {
                if (item != null)
                {
                    //קבלת המוצר לפי קוד מוצר
                    var prod = await p.GetById(item.ProdId);
                    if (prod != null)
                    {
                        double pr = prod.Price * item.Qty;
                        //הנחה 15% למוצר שהכמות ממנו גדולה מ-5 והמחיר גדול מ-150
                        if (item.Qty >= 5 && prod.Price >= 150)
                            pr *= 0.85;
                        price += pr;
                    }
                }
            }
            //קבלת הלקוח לפי קוד הלקוח
            var d = await c.GetById(details[0].CustId);
            //הנחה ללקוח בחודש יום ההולדת -30%
            if (d.DateOfBirth.HasValue && d.DateOfBirth.Value.Month == DateTime.Now.Month)
                price *= 0.7;

            return price;
        }

        //פונקציה המקבלת קוד ומחזירה קניה לפי קוד הקניה
        public async Task<ShoppingDto> GetById(int id)
        {
            return await sh.GetById(id);
        }

        //פונקציה המקבלת רשימה של פרטי הקניה ומחזירה רשימה של כל פרטי הקניה שאין מספיק מהם במלאי
        public async Task<List<ShoppingDetailsDto>> IsInInventory(List<ShoppingDetailsDto> details)
        {
            if (details == null || !details.Any())
                return null;
            List<ShoppingDetailsDto> list = new List<ShoppingDetailsDto>();
            foreach (var item in details)
            {
                var prod = await p.GetById(item.ProdId);
                if (prod.QtyInInventory < item.Qty)
                    list.Add(item);
            }
            return list;
        }

        //פונקציה המקבלת רשימה של פרטי הקניה ומעדכנת את הקניה 
        public async Task<int> UpdateAsync(List<ShoppingDetailsDto> details)
        {
            if (details == null || !details.Any())
                return -1;
            //עובר על כל המוצרים של פרטי הקניה ומעדכן את הכמות הנותרה במלאי 
            foreach (var item in details)
            {
                var x = await p.UpdateAsync(item.ProdId, item.Qty);
                if (x == 0)
                    return 0;
            }
            //קבלת הקניה לפי קוד הקניה 
            var shopping = await GetById(details[0].ShoppingId);
            if (shopping == null)
            {
                Console.WriteLine("Shopping ID not found.");
                return 0;
            }
            //עדכון ששולם הקניה
            shopping.IsPayed = true;
            var updateResult = await sh.UpdateAsync(shopping);
            if (updateResult == 0)
            {
                Console.WriteLine("Failed to update ShoppingDto.");
            }
            return updateResult;
        }
    }
}