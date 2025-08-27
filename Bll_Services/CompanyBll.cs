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
    public class CompanyBll : ICompanyBll
    {
        ICompany_IDalRepository c;
        public CompanyBll(ICompany_IDalRepository c)
        {
            this.c = c;
        }

        //שליפת כל החברות
        public async Task<List<CompanyDto>> SelectAllAsync()
        {
            return await c.SelectAllAsync();
        }

    }
}
