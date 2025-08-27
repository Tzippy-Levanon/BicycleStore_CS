using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dto_Common_Enteties
{
    public partial class ShoppingDetailsDto
    {
        public int ShoppingDetailsId { get; set; }

        public int ShoppingId { get; set; }

        public int ProdId { get; set; }

        public int Qty { get; set; }

        public int CustId { get; set; }

        //public virtual ProductDto Prod { get; set; } = null!;

        //public virtual ShoppingDto Shopping { get; set; } = null!;
    }

}
