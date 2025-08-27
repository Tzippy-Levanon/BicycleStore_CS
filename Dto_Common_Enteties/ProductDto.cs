namespace Dto_Common_Enteties
{
    public partial class ProductDto
    {
        public int ProdId { get; set; }

        public string ProdName { get; set; } = null!;

        public int CategoryId { get; set; }

        public int CompanyId { get; set; }

        public string ProdDesc { get; set; } = null!;

        public double Price { get; set; }

        public string? Image { get; set; }

        public int QtyInInventory { get; set; }

        public DateTime LastDateUpdate { get; set; }

        public string CategoryName { get; set; } = null!;

        public string CompanyName { get; set; } = null!;

    }

}