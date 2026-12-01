namespace SistemaPedido
{
    public class Product
    {
        private int ProductId {get;set;}
        private string? Name {get;set;}
        private string? Category {get;set;}
        private decimal Price {get;set;}
        private bool State {get;set;}

        public Product(int _ProductId, string _Name, string _Category,
        decimal _Price)
        {
            ProductId = _ProductId;
            Name = _Name;
            Category = _Category;
            Price = _Price;
            State = true;
        }

        public decimal GetPrice() => Price;
        public string? GetName() => Name;
        public int GetProductId() => ProductId;
        public void ShowProduct()
        {
            Console.WriteLine("Name: "+Name);
            Console.WriteLine("Category: "+Category);
            Console.WriteLine("Price: "+Price);
            Console.WriteLine("State: "+State);
        }
    }
}