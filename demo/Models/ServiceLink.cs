using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Models
{
    public class ServiceLink
    {
        public int Id { get; set; }

        public int PartnerServiceId { get; set; }
        public PartnerService PartnerService { get; set; }

        public int ServiceId { get; set; }
        public Service Service { get; set; }
    }
}
