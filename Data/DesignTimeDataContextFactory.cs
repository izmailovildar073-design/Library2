using LibraryAccounting.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LibraryAccounting.Data
{
	public sealed class DesignTimeDataContextFactory : IDesignTimeDbContextFactory<DataContext>
	{
		public DataContext CreateDbContext(string[] args)
		{
			DbContextOptionsBuilder<DataContext> builder = new DbContextOptionsBuilder<DataContext>();
			builder.UseNpgsql(AppConfiguration.Configuration["ConnectionStrings:LibraryDatabase"]);
			return new DataContext(builder.Options);
		}
	}
}