namespace SistemaPedido
{
    public class PurchaseDetail
    {
        private int PurchaseDetailId { get; set; }
        private Product? ProductRef { get; set; }
        private int Amount { get; set; }
        private decimal UnitPrice { get; set; }

        public int AddProduct(int ProductId, int amount)
        {
            var newProduct = Storage.ListInventory?
            .Where(p => p.GetProductIdRef() == ProductId && p.GetStock() >= amount)
            .Select(p => p);

            if (newProduct?.Count() == 0)
            {
                Console.WriteLine("\nProduct not found or out of stock");
                return 0;
            }

            
            foreach (var product in newProduct)
            {
                foreach(var inventory in Storage.ListInventory)
                {
                    if(inventory == product)
                        inventory.UpdateStock(amount);
                }

                ProductRef = product.GetProductRef();
                UnitPrice = product.GetProductRef().GetPrice();
                Console.WriteLine("");
            }

            Amount = amount;
            Console.WriteLine("\nSuccessfully added!\n");
            return 1;
        }

        public void ShowProduct()
        {
            Console.WriteLine("Product: " + ProductRef.GetName());
            Console.WriteLine("Unit Price: " + UnitPrice);
            Console.WriteLine("Amount: " + Amount);
        }

        public decimal GetTotal() => Convert.ToDecimal(Amount) * UnitPrice;

    }
}
