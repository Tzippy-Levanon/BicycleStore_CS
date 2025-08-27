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
    public class CompanyDal : ICompany_IDalRepository
    {
        OurStoreContext db;

        public CompanyDal(OurStoreContext db)
        {
            this.db = db;
        }

        //שליפת כל החברות
        public async Task<List<CompanyDto>> SelectAllAsync()
        {
            var q = await db.Companies.ToListAsync();
            return Converters.CompanyConverters.ToListCompanyDto(q);

        }
    }
}