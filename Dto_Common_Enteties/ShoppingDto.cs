using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dto_Common_Enteties
{
    public partial class ShoppingDto
    {
        public int ShoppingId { get; set; }

        public int CustId { get; set; }

        public DateTime ShoppingDate { get; set; }

        public double SumToPay { get; set; }

        public Boolean IsPayed { get; set; } = false;

        public string? Note { get; set; }

        public string CustomerName { get; set; } = null!;

        //public List<ShoppingDetailDto> Details { get; set; }

    }
}
