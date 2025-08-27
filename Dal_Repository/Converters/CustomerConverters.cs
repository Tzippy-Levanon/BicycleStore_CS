using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository.Converters
{
    internal class CustomerConverters
    {
        public static CustomerDto ToCustomerDto(Models.Customer c)
        {
            CustomerDto cNew = new CustomerDto();
            cNew.CustId = c.CustId;
            cNew.CustName = c.CustName;
            cNew.Phone = c.Phone;
            cNew.Email = c.Email;
            cNew.DateOfBirth = c.DateOfBirth;

            return cNew;
        }

        public static List<CustomerDto> ToListCustomerDto(List<Models.Customer> lc)
        {
            List<CustomerDto> cnew = new List<CustomerDto>();
            foreach (Models.Customer c in lc)
            {
                cnew.Add(ToCustomerDto(c));
            }
            return cnew;
        }



        public static Models.Customer ToCustomer(CustomerDto c)
        {
            Models.Customer cNew = new Models.Customer();
            //מאחר והשדה הוא מספור אוטומטי אין טעם ואפילו יגרום לשגיאה לעדכן אותו
            //    cNew.Courseid = c.Courseid;
            cNew.CustName = c.CustName;
            cNew.Phone = c.Phone;
            cNew.Email = c.Email;
            cNew.DateOfBirth = c.DateOfBirth;

            return cNew;
        }
    }
}
