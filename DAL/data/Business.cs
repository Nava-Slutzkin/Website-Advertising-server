using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.data
{
    public class Business
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public decimal PriceStart { get; set; }
        public decimal PriceEnd { get; set; }
        public int CategoryId { get; set; }
        public string link { get; set; }
        public User managerID { get; set; }

        public BusinessCategory Category { get; set; }
        public List<ServiceOrder> ServiceOrders { get; set; } // לוח שנה
        public List<Review> Reviews { get; set; }
    }
}
