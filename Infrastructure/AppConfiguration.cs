using System;
using Microsoft.Extensions.Configuration;

namespace LibraryAccounting.Infrastructure
{
	public static class AppConfiguration
	{
		public static IConfigurationRoot Configuration { get; } = new ConfigurationBuilder()
			.SetBasePath(AppContext.BaseDirectory)
			.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
			.Build();
	}
}