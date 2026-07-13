using BusinessLogicLayer.Models;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDb _context;

        public OrderRepository(AppDb context)
        {
            _context = context;
        }

        public IEnumerable<Orders> GetAllOrders() => _context.Orders.ToList();

        public Orders GetOrderById(int id) => _context.Orders.Find(id);

        public void AddOrder(Orders order)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();
        }

        public void UpdateOrder(Orders order)
        {
            _context.Orders.Update(order);
            _context.SaveChanges();
        }

        public void DeleteOrder(int id)
        {
            var order = _context.Orders.Find(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                _context.SaveChanges();
            }
        }
    }
}
