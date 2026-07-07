using EnterbridgeCaseStudy.Data;
using EnterbridgeCaseStudy.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EnterbridgeCaseStudy.Pages
{
    public class CreateOrderModel : PageModel
    {
        private readonly OrderService _orders;
        private readonly UserService _users;

        public CreateOrderModel(OrderService orders, UserService users)
        {
            _orders = orders;
            _users = users;
        }

        [BindProperty] public List<int> ProductIds { get; set; }

        [BindProperty] public DateTime OrderDate { get; set; }

        public Order? CreatedOrder { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _users.GetUser(User.Identity!.Name!);

            if (user == null)
            {
                user = await _users.CreateUser("Test Name", 1);
            }

            CreatedOrder = await _orders.CreateOrderAsync(user.Name, OrderDate, ProductIds);

            return Page();
        }

        public void OnGet()
        {
        }
    }
}
