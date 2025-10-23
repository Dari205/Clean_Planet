using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Models
{
    public class PartnerServiceLink
    {
        public int Id { get; set; }

        public int PartnerServiceId { get; set; }
        public PartnerService PartnerService { get; set; }

        public int PartnerId { get; set; }
        public Partners Partner { get; set; }
    }
}
