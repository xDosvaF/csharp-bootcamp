namespace SistemaPedido
{
    public class Storage
    {
        public static List<Inventory>? ListInventory {get;set;} = new List<Inventory>();

        public static void AddInventory(Inventory inventory)
        {
            ListInventory?.Add(inventory);
        }

        public static void ShowStorage()
        {
            foreach(var inventory in ListInventory)
            {
                inventory.ShowInventory();
                Console.WriteLine("");
            }
        }
    }
}