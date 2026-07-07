using EnterbridgeCaseStudy.Data;
using Microsoft.EntityFrameworkCore;

namespace EnterbridgeCaseStudy.Services
{
    public class OrderService
    {
        private readonly AppDbContext _context;
        private readonly ApiClient _api;

        public OrderService(AppDbContext context, ApiClient api)
        {
            _context = context;
            _api = api;
        }

        public async Task<Order> CreateOrderAsync(
            string userName,
            DateTime orderDate,
            List<OrderLineDto> cart)
        {

            var order = new Order
            {
                CreatedBy = userName,
                OrderDate = orderDate.ToString("yyyy-MM-dd"),
                TotalPrice = cart.Sum(item => item.Price * item.Quantity),
                Status = "NEW"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            var orderLines = cart.Select(s => new OrderLine
            {
                OrderId = order.Id,
                Quantity = s.Quantity,
                Description = s.Description,
                Price = s.Price
            });

            _context.OrderLines.AddRange(orderLines);
            await _context.SaveChangesAsync();

            return order;
        }

        public async Task<List<Order>> GetAllOrders()
        {
            var orders = await _context.Orders
                .OrderBy(o => o.Id)
                .ToListAsync();

            return orders;
        }

        public async Task<(Order, IEnumerable<OrderLine>)> GetOrder(int orderId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
            {
                throw new Exception("No order has been found.");
            }

            var orderLines = await _context.OrderLines
                .Where(ol => ol.OrderId == orderId)
                .ToListAsync();

            return (order, orderLines);
        }

        public async Task<Order?> RejectOrder(User user, int orderId)
        {
            if (user.AccessLevel != 0)
            {
                throw new Exception("User is not able to reject orders.");
            }

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order != null)
            {
                order.Status = "REJECTED";

                _context.Update(order);
                await _context.SaveChangesAsync();

                return order;
            }

            return null;
        }

        public async Task<Order?> ApproveOrder(User user, int orderId)
        {
            if (user.AccessLevel != 0)
            {
                throw new Exception("User is not able to accept orders.");
            }

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order != null)
            {
                order.Status = "APPROVED";

                _context.Update(order);
                await _context.SaveChangesAsync();

                return order;
            }

            return null;
        }
    }
}
