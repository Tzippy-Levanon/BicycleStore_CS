using Dal_Repository.Models;
using Dto_Common_Enteties;
using IDal_Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository
{
    public class CustomerDal : ICust_IDalRepository
    {
        OurStoreContext db;

        public CustomerDal(OurStoreContext db)
        {
            this.db = db;
        }

        //הוספת לקוח
        public async Task<int> AddAsync(CustomerDto c)
        {
            db.Customers.Add(Converters.CustomerConverters.ToCustomer(c));
            int x = await db.SaveChangesAsync();
            return x;
        }

        //שליפת לקוח לפי קוד הלקוח
        public async Task<CustomerDto> GetById(int pId)
        {
            if (db == null)
            {
                throw new NullReferenceException("The database context (db) is not initialized.");
            }
            var q = await db.Customers.ToListAsync();
            var r = q.FirstOrDefault(o => o.CustId == pId);
            if (r != null)
            {
                return Converters.CustomerConverters.ToCustomerDto(r);
            }
            return null;
        }

        //שליפת כל הלקוחות
        public async Task<List<CustomerDto>> SelectAllAsync()
        {
            var q = await db.Customers.ToListAsync();

            return Converters.CustomerConverters.ToListCustomerDto(q);
        }
    }
}