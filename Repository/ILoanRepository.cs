using System.Collections.Generic;
using LibraryAccounting.Models;

namespace LibraryAccounting.Repositories
{
	public interface ILoanRepository
	{
		IReadOnlyList<Loan> GetAll();
		Loan GetById(int id);
		int Add(Loan loan);
		int AddWithBooks(Loan loan, IList<int> bookIds);
		void UpdateStatus(int loanId, LoanStatus status);
	}
}