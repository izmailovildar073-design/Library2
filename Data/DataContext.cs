using LibraryAccounting.Infrastructure;
using LibraryAccounting.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog;

namespace LibraryAccounting.Data
{
	public sealed class DataContext : DbContext
	{
		public DbSet<Reader> Readers { get; set; }
		public DbSet<Book> Books { get; set; }
		public DbSet<Librarian> Librarians { get; set; }
		public DbSet<Loan> Loans { get; set; }
		public DbSet<LoanItem> LoanItems { get; set; }

		public DataContext() { }

		public DataContext(DbContextOptions<DataContext> options) : base(options) { }

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			if (!optionsBuilder.IsConfigured)
			{
				optionsBuilder.UseNpgsql(AppConfiguration.Configuration["ConnectionStrings:LibraryDatabase"]);
				optionsBuilder.LogTo(message => Log.Logger.Debug(message), LogLevel.Debug);
			}
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Reader>(entity =>
			{
				entity.ToTable("readers");
				entity.HasIndex(reader => reader.CardNumber).IsUnique();
				entity.Property(reader => reader.FullName).HasMaxLength(200);
				entity.Property(reader => reader.CardNumber).HasMaxLength(20);
				entity.Property(reader => reader.CardValidUntil).HasColumnType("timestamp without time zone");
			});

			modelBuilder.Entity<Book>(entity =>
			{
				entity.ToTable("books");
				entity.Property(book => book.Title).HasMaxLength(300);
				entity.Property(book => book.Author).HasMaxLength(200);
				entity.Property(book => book.Subject).HasMaxLength(100);
			});

			modelBuilder.Entity<Librarian>(entity =>
			{
				entity.ToTable("librarians");
				entity.Property(librarian => librarian.FullName).HasMaxLength(200);
				entity.Property(librarian => librarian.Position).HasMaxLength(100);
			});

			modelBuilder.Entity<Loan>(entity =>
			{
				entity.ToTable("loans");
				entity.Property(loan => loan.IssueDate).HasColumnType("timestamp without time zone");
				entity.Property(loan => loan.DueDate).HasColumnType("timestamp without time zone");
				entity.HasOne(loan => loan.Reader)
					.WithMany()
					.HasForeignKey(loan => loan.ReaderId)
					.OnDelete(DeleteBehavior.Restrict);
				entity.HasOne(loan => loan.Librarian)
					.WithMany()
					.HasForeignKey(loan => loan.LibrarianId)
					.OnDelete(DeleteBehavior.Restrict);
			});

			modelBuilder.Entity<LoanItem>(entity =>
			{
				entity.ToTable("loan_items");
				entity.Property(item => item.ActualReturnDate).HasColumnType("timestamp without time zone");
				entity.HasIndex(item => new { item.LoanId, item.BookId }).IsUnique();
				entity.HasOne(item => item.Loan)
					.WithMany()
					.HasForeignKey(item => item.LoanId)
					.OnDelete(DeleteBehavior.Cascade);
				entity.HasOne(item => item.Book)
					.WithMany()
					.HasForeignKey(item => item.BookId)
					.OnDelete(DeleteBehavior.Restrict);
			});
		}
	}
}