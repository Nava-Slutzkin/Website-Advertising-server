using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.data
{
    [ComplexType]
    public class Location
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int Number { get; set; }
        public string HallName { get; set; }


    }
}
