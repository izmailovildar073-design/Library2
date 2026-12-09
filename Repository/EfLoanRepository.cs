using System;
using System.Collections.Generic;
using System.Linq;
using LibraryAccounting.Data;
using LibraryAccounting.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ILogger = Serilog.ILogger;

namespace LibraryAccounting.Repositories
{
	public sealed class EfLoanRepository : ILoanRepository
	{
		private readonly DataContext _context;
		private readonly ILogger _logger;

		public EfLoanRepository(DataContext context, ILogger logger)
		{
			_context = context;
			_logger = logger;
		}

		public IReadOnlyList<Loan> GetAll()
		{
			_logger.Information("Запрос списка выдач");
			List<Loan> loans = _context.Loans.AsNoTracking().OrderBy(loan => loan.Id).ToList();
			_logger.Information("Получено выдач: {Count}", loans.Count);
			return loans;
		}

		public Loan GetById(int id)
		{
			return _context.Loans.AsNoTracking().FirstOrDefault(loan => loan.Id == id);
		}

		public int Add(Loan loan)
		{
			if (loan == null)
				throw new ArgumentNullException(nameof(loan));
			_context.Loans.Add(loan);
			_context.SaveChanges();
			_logger.Information("Выдача сохранена, Id={Id}", loan.Id);
			return loan.Id;
		}

		public int AddWithBooks(Loan loan, IList<int> bookIds)
		{
			if (loan == null)
				throw new ArgumentNullException(nameof(loan));
			if (bookIds == null)
				throw new ArgumentNullException(nameof(bookIds));
			if (bookIds.Count == 0)
				throw new ArgumentException("Не переданы книги для выдачи.", nameof(bookIds));

			_logger.Information("Оформление выдачи: читатель {ReaderId}, книг {Count}", loan.ReaderId, bookIds.Count);
			using (IDbContextTransaction transaction = _context.Database.BeginTransaction())
			{
				try
				{
					_context.Loans.Add(loan);
					_context.SaveChanges();

					foreach (int bookId in bookIds)
						_context.LoanItems.Add(LoanItem.Create(0, loan.Id, bookId));
					_context.SaveChanges();

					transaction.Commit();
					_logger.Information("Выдача Id={LoanId} оформлена, книг {Count}", loan.Id, bookIds.Count);
					return loan.Id;
				}
				catch (Exception exception)
				{
					transaction.Rollback();
					_logger.Error(exception, "Ошибка оформления выдачи, транзакция откачена");
					throw;
				}
			}
		}

		public void UpdateStatus(int loanId, LoanStatus status)
		{
			Loan loan = _context.Loans.Find(loanId);
			if (loan == null)
				throw new InvalidOperationException("Выдача с Id=" + loanId + " не найдена.");
			_logger.Information("Изменение состояния выдачи Id={LoanId} на {Status}", loanId, status);
			loan.ChangeStatus(status);
			_context.SaveChanges();
			_logger.Information("Состояние выдачи Id={LoanId} сохранено", loanId);
		}
	}
}