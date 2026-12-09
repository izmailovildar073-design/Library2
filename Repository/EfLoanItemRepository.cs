using System;
using System.Collections.Generic;
using System.Linq;
using LibraryAccounting.Data;
using LibraryAccounting.Models;
using Microsoft.EntityFrameworkCore;
using ILogger = Serilog.ILogger;

namespace LibraryAccounting.Repositories
{
	public sealed class EfLoanItemRepository : ILoanItemRepository
	{
		private readonly DataContext _context;
		private readonly ILogger _logger;

		public EfLoanItemRepository(DataContext context, ILogger logger)
		{
			_context = context;
			_logger = logger;
		}

		public IReadOnlyList<LoanItem> GetAll()
		{
			return _context.LoanItems.AsNoTracking().OrderBy(item => item.Id).ToList();
		}

		public IReadOnlyList<LoanItem> GetByLoan(int loanId)
		{
			return _context.LoanItems.AsNoTracking().Where(item => item.LoanId == loanId).OrderBy(item => item.Id).ToList();
		}

		public int Add(LoanItem item)
		{
			if (item == null)
				throw new ArgumentNullException(nameof(item));
			_context.LoanItems.Add(item);
			_context.SaveChanges();
			_logger.Information("Запись выдачи книги сохранена, Id={Id}", item.Id);
			return item.Id;
		}

		public void MarkReturned(int itemId, DateTime returnDate)
		{
			LoanItem item = _context.LoanItems.Find(itemId);
			if (item == null)
				throw new InvalidOperationException("Запись выдачи с Id=" + itemId + " не найдена.");
			_logger.Information("Отметка возврата книги, запись Id={ItemId}", itemId);
			item.MarkReturned(returnDate);
			_context.SaveChanges();
			_logger.Information("Возврат книги по записи Id={ItemId} сохранён", itemId);
		}
	}
}