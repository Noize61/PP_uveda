namespace PP_uveda
{
    public class CartItem
    {
        public string PartId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int MaxQuantity { get; set; }
        public decimal TotalPrice => Price * Quantity;
    }
}