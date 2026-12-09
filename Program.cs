using Autofac;
using LibraryAccounting.Forms;
using LibraryAccounting.Infrastructure;
using Serilog;
using System;
using System.Windows.Forms;

namespace LibraryAccounting
{
	internal static class Program
	{
		[STAThread]
		private static void Main()
		{
			Log.Logger = new LoggerConfiguration()
				.ReadFrom.Configuration(AppConfiguration.Configuration)
				.CreateLogger();
			try
			{
				Log.Information("Запуск приложения учёта выдачи книг и журналов");
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);
				using (var container = CompositionRoot.BuildContainer())
				{
					Application.Run(container.Resolve<MainForm>());
				}
			}
			catch (Exception exception)
			{
				Log.Fatal(exception, "Критическая ошибка приложения");
				MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			finally
			{
				Log.CloseAndFlush();
			}
		}
	}
}