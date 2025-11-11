namespace PricingTool.API.Models.Strategy
{
    public class Customer : BaseModel<Customer>
    {
        public Customer()
        {

        }

        public Customer(Customer customer) : base(customer)
        {

        }
        public bool Select { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Segment { get; set; }
        public string CustomerNumber { get; set; }
        public string PartyNumber { get; set; }
        public string City { get; set; }
        public string Type { get; set; }
        public string SubType { get; set; }
        public decimal GrossSales { get; set; }
        public decimal GM { get; set; }
        public decimal GMPerc { get; set; }
        public decimal ItemsSold { get; set; }
        public decimal GrossSalesAcc { get; set; }
        public decimal GMAcc { get; set; }
        public decimal GMPercAcc { get; set; }
        public decimal ItemsSoldAcc { get; set; }

        public string Account { get; set; }
        public decimal NetSales { get; set; }
        public decimal GrossSalesNonGroup { get; set; }
        public int AccountId { get; set; }
    }
}
