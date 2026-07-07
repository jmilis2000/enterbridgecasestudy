namespace EnterbridgeCaseStudy.Data
{
    public class User
    {
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the access level of the user.
        /// Access Level 1: Regular User that can create and see orders
        /// Access Level 0: Admin User that can see all orders and approve/reject them
        /// </summary>
        public int AccessLevel { get; set; } = 1; 
    }
}
