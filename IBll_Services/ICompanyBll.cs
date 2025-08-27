using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBll_Services
{
    public interface ICompanyBll
    {
        //שליפת כל החברות
        public Task<List<CompanyDto>> SelectAllAsync();
    }
}
