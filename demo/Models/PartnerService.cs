using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Models
{
    public class PartnerService
    {
        public int Id { get; set; }
        public string ServiceName { get; set; }
        public string PartnerName { get; set; }
        public int Quantity { get; set; }
        public DateTime ExecutionDate { get; set; }

        public List<PartnerServiceLink> PartnerServiceLinks { get; set; }
        public List<ServiceLink> ServiceLinks { get; set; }
    }
}
