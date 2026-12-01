public class PurchaseDetail
    {
        private int PurchaseDetailId {get;set;}
        private Product? ProductRef {get;set;}
        private int Amount {get;set;}
        private decimal UnitPrice {get;set;}

        public void AddProduct(int ProductId, int amount)
        {
            var  newProduct = Storage.ListInventory?
            .Where(p => p.GetProductIdRef() == ProductId && p.GetStock() <= amount)
            .Select(p => p);

            if(newProduct == null)
            {
                Console.WriteLine("Product not found or out of stock");
                return;    
            }

            foreach(var product in newProduct)
            {
                ProductRef = product.GetProductRef();
                UnitPrice = product.GetProductRef().GetPrice();
                Console.WriteLine("");
            }

            Amount = amount;
        }

        public void ShowProduct()
        {
            Console.WriteLine("Product: "+ProductRef.GetName());
            Console.WriteLine("Unit Price: "+UnitPrice);
            Console.WriteLine("Amount: "+Amount);
        }

        public decimal GetTotal() => Convert.ToDecimal(Amount)*UnitPrice;
        
    }