using BusinessLogicLayer.Models;
using System.Collections.Generic;

namespace BusinessLogicLayer.Repositories
{
    public interface IOrderRepository
    {
        IEnumerable<Orders> GetAllOrders();
        Orders GetOrderById(int id);
        void AddOrder(Orders order);
        void UpdateOrder(Orders order);
        void DeleteOrder(int id);
    }
}
