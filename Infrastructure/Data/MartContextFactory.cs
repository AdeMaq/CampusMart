using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class MartContextFactory : IDesignTimeDbContextFactory<MartContext>
    {
        public MartContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MartContext>();

            // Match this with your actual appsettings.json or hardcoded for now
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CampusMart;Integrated Security=True;");

            return new MartContext(optionsBuilder.Options);
        }
    }
}
