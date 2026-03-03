using ahlatciapp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace ahlatciapp.Context
{
	public class AhlContext:DbContext
	{

		public DbSet<AboneKsBilgi> AboneBilgi { get; set; }
		public DbSet<AboneAdres> AboneAdres { get; set; }
		public DbSet<Fatura> Faturalar { get; set; }
		public DbSet<Personel> Personel { get; set; }
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			if (!optionsBuilder.IsConfigured)
			{
				IConfigurationRoot configuration = new ConfigurationBuilder()
					.SetBasePath(Directory.GetCurrentDirectory())
					.AddJsonFile("appsettings.json")
					.AddJsonFile("appsettings.Development.json", optional: true)
					.Build();
					
				var connectionString = configuration.GetConnectionString("DefaultConnection");
				optionsBuilder.UseSqlServer(connectionString);
			}
			base.OnConfiguring(optionsBuilder);
		}

	}
}
