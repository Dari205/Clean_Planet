using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=Connection")
        {
        }

        public DbSet<Partners> Partners { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<MaterialType> MaterialTypes { get; set; }
        public DbSet<PartnerService> PartnerServices { get; set; }
    }
}
