using System;
using System.Collections.Generic;
using LibraryAccounting.Models;

namespace LibraryAccounting.Repositories
{
	public interface ILoanItemRepository
	{
		IReadOnlyList<LoanItem> GetAll();
		IReadOnlyList<LoanItem> GetByLoan(int loanId);
		int Add(LoanItem item);
		void MarkReturned(int itemId, DateTime returnDate);
	}
}