using Autofac;
using LibraryAccounting.Data;
using LibraryAccounting.Forms;
using LibraryAccounting.Repositories;
using Serilog;
using ILogger = Serilog.ILogger;
using IContainer = Autofac.IContainer;

namespace LibraryAccounting
{
	public static class CompositionRoot
	{
		public static IContainer BuildContainer()
		{
			ContainerBuilder builder = new ContainerBuilder();

			builder.RegisterType<DataContext>().InstancePerLifetimeScope();
			builder.RegisterType<EfReaderRepository>().As<IReaderRepository>().InstancePerLifetimeScope();
			builder.RegisterType<EfBookRepository>().As<IBookRepository>().InstancePerLifetimeScope();
			builder.RegisterType<EfLibrarianRepository>().As<ILibrarianRepository>().InstancePerLifetimeScope();
			builder.RegisterType<EfLoanRepository>().As<ILoanRepository>().InstancePerLifetimeScope();
			builder.RegisterType<EfLoanItemRepository>().As<ILoanItemRepository>().InstancePerLifetimeScope();
			builder.RegisterInstance(Log.Logger).As<ILogger>();

			builder.RegisterType<MainForm>();
			builder.RegisterType<ReaderListForm>();
			builder.RegisterType<ReaderEditForm>();
			builder.RegisterType<BookListForm>();
			builder.RegisterType<BookEditForm>();
			builder.RegisterType<LibrarianListForm>();
			builder.RegisterType<LibrarianEditForm>();
			builder.RegisterType<LoanListForm>();
			builder.RegisterType<LoanAddForm>();
			builder.RegisterType<LoanStatusEditForm>();

			return builder.Build();
		}
	}
}