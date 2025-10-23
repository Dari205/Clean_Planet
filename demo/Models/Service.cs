using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string ServiceType { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public decimal MinPartnerPrice { get; set; }

        public List<ServiceLink> ServiceLinks { get; set; }
        public List<ServiceTypeLink> ServiceTypeLinks { get; set; }
    }
}
