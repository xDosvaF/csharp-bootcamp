using System;
using System.Collections.Generic;

namespace SistemaPedido
{
    public class Client
    {
        private string? Name {get;set;}
        private List<Purchase>? ListPurchase {get;set;} 

        public Client(string _Name)
        {
            Name = _Name; 
            ListPurchase = new List<Purchase>();           
        }

        public void ShowPurchase()
        {
            foreach(var purchase in ListPurchase)
            {
                purchase.ShowPurchaseDetail();
            }
        } 

        public void AddPurchase(Purchase newPurchase)
        {
            ListPurchase?.Add(newPurchase);
        }      
    }
}