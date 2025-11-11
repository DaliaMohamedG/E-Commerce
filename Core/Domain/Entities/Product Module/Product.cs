namespace Domain.Entities.Product_Module
{
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string PictureUrl { get; set; } = null!;
        public decimal Price { get; set; }
        //1:m product->productType
        public ProductType ProductType { get; set; }//navgational prop
        public int TypeId { get; set; } //fk
                                        //1:m product->productBrand
        public ProductBrand ProductBrand { get; set; }//navgational prop
        public int BrandId { get; set; } //fk
    }
}
