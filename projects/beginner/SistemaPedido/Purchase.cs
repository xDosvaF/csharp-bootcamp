namespace SistemaPedido
{
    public class Purchase
    {
        private int PurchaseId {get;set;}
        private List<PurchaseDetail>? ListPurchaseDatail {get;set;}
        private DateTime DateNow {get;set;}
        private decimal Total {get;set;}
        private bool State {get;set;}

        public Purchase()
        {
            DateNow = DateTime.Today;
            Total = 0;
            State = true;

            ListPurchaseDatail = new List<PurchaseDetail>();
        }

        public void AddPurchaseDetail(PurchaseDetail purchaseDetail)
        {
            ListPurchaseDatail?.Add(purchaseDetail);
        }

        public void FinishPurchase() => State = false;

        public void ShowPurchaseDetail()
        {
            foreach(var purchaseDetail in ListPurchaseDatail)
            {
                purchaseDetail.ShowProduct();
                Total += purchaseDetail.GetTotal();
            }
            Console.WriteLine("\nTotal: "+Total);
            Console.WriteLine("");
        }
    }
}