using System;
using System.ComponentModel.DataAnnotations;

namespace BusinessLogicLayer.Models
{
    public class Orders
    {
        [Key]
        public int OrderID { get; set; }
        public string Name { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int Qty { get; set; }
    }
}