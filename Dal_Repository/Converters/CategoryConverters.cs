using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository.Converters
{
    internal class CategoryConverters
    {
        public static CategoryDto ToCategoryDto(Models.Category c)
        {
            CategoryDto cNew = new CategoryDto();
            cNew.CategoryId = c.CategoryId;
            cNew.CategoryName = c.CategoryName;

            return cNew;
        }

        public static List<CategoryDto> ToListCategoryDto(List<Models.Category> lc)
        {
            List<CategoryDto> cNew = new List<CategoryDto>();
            foreach (Models.Category c in lc)
            {
                cNew.Add(ToCategoryDto(c));
            }
            return cNew;
        }

        public static Models.Category ToCategory(CategoryDto c)
        {
            Models.Category cNew = new Models.Category();
            //מאחר והשדה הוא מספור אוטומטי אין טעם ואפילו יגרום לשגיאה לעדכן אותו
            //    cNew.Courseid = c.Courseid;
            cNew.CategoryName = c.CategoryName;

            return cNew;
        }

    }
}
