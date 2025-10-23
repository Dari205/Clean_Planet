using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Models
{
    public class ServiceType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal ComplexityCoefficient { get; set; }

        public List<ServiceTypeLink> ServiceTypeLinks { get; set; }
    }

}
