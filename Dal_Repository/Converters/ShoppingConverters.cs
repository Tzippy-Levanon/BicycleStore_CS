using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository.Converters
{
    internal class ShoppingConverters
    {
        public static ShoppingDto ToShoppingDto(Models.Shopping s)
        {
            ShoppingDto sNew = new ShoppingDto();
            sNew.ShoppingId = s.ShoppingId;
            sNew.ShoppingDate = s.ShoppingDate;
            sNew.SumToPay = s.SumToPay;
            sNew.CustId = s.CustId;
            sNew.IsPayed = s.IsPayed;
            sNew.Note = s.Note;
            //if (s.Cust != null)
            //{
            //    sNew.CustomerName = s.Cust.CustName;
            //}

            return sNew;
        }


        public static Models.Shopping ToShopping(ShoppingDto s)
        {
            Models.Shopping sNew = new Models.Shopping();
            //מאחר והשדה הוא מספור אוטומטי אין טעם ואפילו יגרום לשגיאה לעדכן אותו
            //    cNew.Courseid = c.Courseid;
            sNew.ShoppingDate = s.ShoppingDate;
            sNew.SumToPay = s.SumToPay;
            sNew.CustId = s.CustId;
            sNew.IsPayed = s.IsPayed;
            sNew.Note = s.Note;

            return sNew;
        }
    }
}
