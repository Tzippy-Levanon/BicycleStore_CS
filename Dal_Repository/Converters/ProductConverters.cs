using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dto_Common_Enteties;

namespace Dal_Repository.Converters
{
    internal class ProductConverters
    {
        public static ProductDto ToProductDto(Models.Product p)
        {
            ProductDto pNew = new ProductDto();
            pNew.ProdId = p.ProdId;
            pNew.ProdName = p.ProdName;
            pNew.CategoryId = p.CategoryId;
            pNew.CompanyId = p.CompanyId;
            pNew.ProdDesc = p.ProdDesc;
            pNew.Price = p.Price;
            pNew.Image = p.Image;
            pNew.QtyInInventory = p.QtyInInventory;
            pNew.LastDateUpdate = p.LastDateUpdate;
            if (p.Company != null)
            {
                pNew.CompanyName=p.Company.CompanyName;
            }

            if (p.Category != null)
            {
                pNew.CategoryName = p.Category.CategoryName;
            }

            return pNew;
        }

        public static List<ProductDto> ToListProductDto(List<Models.Product> lp)
        {
            List<ProductDto> pnew = new List<ProductDto>();
            foreach (Models.Product p in lp)
            {
                pnew.Add(ToProductDto(p));
            }
            return pnew;
        }


        public static Models.Product ToProduct(ProductDto p)
        {
            Models.Product pNew = new Models.Product();
            //מאחר והשדה הוא מספור אוטומטי אין טעם ואפילו יגרום לשגיאה לעדכן אותו
            //    cNew.Courseid = c.Courseid;
            pNew.ProdName = p.ProdName;
            pNew.CategoryId = p.CategoryId;
            pNew.CompanyId = p.CompanyId;
            pNew.ProdDesc = p.ProdDesc;
            pNew.Price = p.Price;
            pNew.Image = p.Image;
            pNew.QtyInInventory = p.QtyInInventory;
            pNew.LastDateUpdate = p.LastDateUpdate;

            return pNew;
        }
    }
}