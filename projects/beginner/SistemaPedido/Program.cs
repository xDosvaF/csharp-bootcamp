using System;

namespace SistemaPedido
{
    public class Program
    {

        public static int productId { get; set; }
        public static int amount { get; set; }
        public static void Main(string[] args)
        {
            AddProductStorage();

            Console.Write("Name: ");
            string? name = Console.ReadLine();
            var newClient = new Client(name!);
            while (true)
            {
                try
                {
                    Console.WriteLine("\n1. Start Purchase");
                    Console.WriteLine("2. List Purchases");
                    Console.WriteLine("3. End\n");

                    Console.Write("Option: ");
                    int option = Convert.ToInt32(Console.ReadLine());

                    switch (option)
                    {
                        case 1:
                            var newPurchase = new Purchase();
                            
                            while (newPurchase.GetState() == true)
                            {
                                // Show Products in Storage
                                Storage.ShowStorage();

                                // Ask the user for the product and the amount
                                Console.Write("ID of Product: ");
                                productId = Convert.ToInt32(Console.ReadLine());
                                Console.Write("Amount: ");
                                amount = Convert.ToInt32(Console.ReadLine());

                                var newPurchaseDetail = new PurchaseDetail();
                                int a = newPurchaseDetail.AddProduct(productId, amount);

                                if (a == 1)
                                {
                                    newPurchase.AddPurchaseDetail(newPurchaseDetail);
                                    newPurchase.ShowPurchaseDetail();

                                    Console.Write("Do you want to continue (y/n)? ");
                                    string? choose = Console.ReadLine();

                                    while (choose != "y" && choose != "n")
                                    {
                                        Console.Write("Choose a correct option (y/n): ");
                                        choose = Console.ReadLine();
                                    }

                                    if(choose == "n")
                                        newPurchase.FinishPurchase();
                                        newClient.AddPurchase(newPurchase);
                                }
                            }

                            break;

                        case 2:
                            newClient.ShowPurchase();
                            return;
                        case 3:
                            return;
                    }
                }

                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        public static void AddProductStorage()
        {
            var CocaCola = new Product(1, "Coca Cola", "Gaseosa", 8.00m);
            var CocaColaInventory = new Inventory(CocaCola, 14);
            Storage.AddInventory(CocaColaInventory);
        }
    }
}