using System.Collections.Generic;
using System.Data.Entity;

namespace AutoInsuranceQuote.Models
{
    public class AutoInsuranceEntities : DbContext
    {
        public AutoInsuranceEntities() : base("AutoInsuranceEntities")
        {
        }

        public DbSet<Customer> Customers { get; set; }
    }
}