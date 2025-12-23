using System;

namespace PP_uveda
{
    public class AutoPart
    {
        public string PartId { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Supplier { get; set; }
        public decimal Price { get; set; }          // Цена продажи
        public decimal PricePurchase { get; set; }  // Цена закупки
        public int Quantity { get; set; }
        public int MinStock { get; set; }
        public DateTime ReceiptDate { get; set; }
        public int WarrantyMonths { get; set; }
        public string Description { get; set; }

        public string StockStatus
        {
            get
            {
                if (Quantity <= 0) return "Нет в наличии";
                if (Quantity < MinStock) return "Мало на складе";
                return "В наличии";
            }
        }
    }
}