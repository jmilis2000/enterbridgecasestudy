namespace EnterbridgeCaseStudy.Data
{
    public class Order
    {
        public int Id { get; set; }

        public string CreatedBy { get; set; }

        public string OrderDate { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "NEW"; //NEW, APPROVED, REJECTED
    }
}
