using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository.Converters
{
    internal class ShoppingDetailsConverters
    {
        public static ShoppingDetailsDto ToShoppingDetailsDto(Models.ShoppingDetail s)
        {
            ShoppingDetailsDto sNew = new ShoppingDetailsDto();
            sNew.ShoppingDetailsId = s.ShoppingDetailsId;
            sNew.ShoppingId = s.ShoppingId;
            sNew.ProdId = s.ProdId;
            sNew.Qty = s.Qty;

            //var customer = await _context.Customers.FirstOrDefaultAsync(c => c.CustId == someId)
            
            //if(s.Customer!=null)
            //{
            //    sNew.CustId=s.Customer.CustId;
            //}
            
            return sNew;
        }

        public static List<ShoppingDetailsDto> ToListShoppingDetailDto(List<Models.ShoppingDetail> ls)
        {
            List<ShoppingDetailsDto> snew = new List<ShoppingDetailsDto>();
            foreach (Models.ShoppingDetail s in ls)
            {
                snew.Add(ToShoppingDetailsDto(s));
            }
            return snew;
        }


        public static Models.ShoppingDetail ToShoppingDetail(ShoppingDetailsDto s)
        {
            Models.ShoppingDetail sNew = new Models.ShoppingDetail();
            //מאחר והשדה הוא מספור אוטומטי אין טעם ואפילו יגרום לשגיאה לעדכן אותו
            //    cNew.Courseid = c.Courseid;
            sNew.ShoppingId = s.ShoppingId;
            sNew.ProdId = s.ProdId;
            sNew.Qty = s.Qty;

            return sNew;
        }
    }
}
