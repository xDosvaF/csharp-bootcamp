namespace SistemaPedido
{
    public class Inventory
    {
        private int InventoryId {get;set;}
        private Product? ProductRef {get;set;}
        private int Stock {get;set;}

        public Inventory(Product _ProductRef,int _Stock)
        {
            ProductRef = _ProductRef;
            Stock = _Stock;    
        }

        public int GetProductIdRef() => ProductRef.GetProductId();
        public int GetStock() => Stock;
        public Product? GetProductRef() => ProductRef;

        public void UpdateStock(int newStock) => Stock -= newStock;
        public void ShowInventory()
        {
            Console.WriteLine("\nProduct ID: "+ProductRef.GetProductId());
            ProductRef?.ShowProduct();
            Console.WriteLine("Stock: "+Stock);
        }
    }
}