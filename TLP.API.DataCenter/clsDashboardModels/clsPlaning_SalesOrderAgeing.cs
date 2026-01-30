using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsDashboardModels
{
    public class clsPlaning_SalesOrderAgeing
    {
        public string AccountID { get; set; }
        public string AccountText { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime RequestDate { get; set; }
        public int Ageing { get; set; }
        public string AgeingRang { get; set; }
        public string SalesOrderID { get; set; }
        public string SalesOrderItemID { get; set; }
        public string ProductID { get; set; }
        public string ProductText { get; set; }
        public string OrderItemID { get; set; }
        public string PONumberID { get; set; }
        public string PlantID { get; set; }
        public decimal RequestQuantity { get; set; }
        public decimal NetValue { get; set; }
        public decimal InvoicedQuantity { get; set; }
        public decimal DiffRemain { get; set; }
        public decimal DiffRemainNetValue { get; set; }
    }
}
