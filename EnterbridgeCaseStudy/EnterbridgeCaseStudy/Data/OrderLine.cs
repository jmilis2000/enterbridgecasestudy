namespace EnterbridgeCaseStudy.Data
{
    public class OrderLine
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public string Quantity { get; set; }

        public string Description { get; set; }

        public string Price { get; set; }
    }
}
