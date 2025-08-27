using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository.Converters
{
    internal class CompanyConverters
    {
        public static CompanyDto ToCompanyDto(Models.Company c)
        {
            CompanyDto cNew = new CompanyDto();
            cNew.CompanyId = c.CompanyId;
            cNew.CompanyName = c.CompanyName;

            return cNew;
        }

        public static List<CompanyDto> ToListCompanyDto(List<Models.Company> lc)
        {
            List<CompanyDto> cNew = new List<CompanyDto>();
            foreach (Models.Company c in lc)
            {
                cNew.Add(ToCompanyDto(c));
            }
            return cNew;
        }

        public static Models.Company ToCategory(CompanyDto c)
        {
            Models.Company cNew = new Models.Company();
            //מאחר והשדה הוא מספור אוטומטי אין טעם ואפילו יגרום לשגיאה לעדכן אותו
            //    cNew.Courseid = c.Courseid;
            cNew.CompanyName = c.CompanyName;

            return cNew;
        }

    }
}
