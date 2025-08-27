using Dto_Common_Enteties;
using IDal_Repository;
using IBll_Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Bll_Services
{
    public class CustomerBll : ICustomerBll
    {
        ICust_IDalRepository c;

        public CustomerBll(ICust_IDalRepository c)
        {
            this.c = c;
        }

        //הוספת לקוח
        public async Task<int> AddAsync(CustomerDto cust)
        {
            if (cust == null)
            {
                return 0;
            }

            if (cust.DateOfBirth != null && cust.DateOfBirth.Value.GetType() != typeof(DateTime))
            {
                Console.WriteLine("wrong date of birth");
                return 0;
            }

            if (cust.DateOfBirth != null && cust.DateOfBirth.Value >= DateTime.Now)
            {
                Console.WriteLine("the date of birth can't be today or later than today");
                return 0;
            }

            if (!(cust.Email.Contains('@')))
            {
                Console.WriteLine("wrong email");
                return 0;
            }

            if (cust.Phone.Length < 9 || cust.Phone.Length > 10)
            {
                Console.WriteLine("wrong phone number");
                return 0;
            }

            return await c.AddAsync(cust);
        }

        //שליפת לקוח לפי קוד הלקוח
        public async Task<CustomerDto> GetById(int cId)
        {
            return await c.GetById(cId);
        }

        //שליפת כל הלקוחות
        public async Task<List<CustomerDto>> SelectAllAsync()
        {
            return await c.SelectAllAsync();
        }

    }
}
