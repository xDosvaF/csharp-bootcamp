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

        public bool GetState() => State;
        public void FinishPurchase() => State = false;

        public void ShowPurchaseDetail()
        {
            Total = 0;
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