using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryAccounting.Models
{
	public sealed class LoanItem
	{
		[Key]
		[Column("id")]
		public int Id { get; private set; }

		[Column("loan_id")]
		public int LoanId { get; private set; }

		[Column("book_id")]
		public int BookId { get; private set; }

		[Column("actual_return_date")]
		public DateTime? ActualReturnDate { get; private set; }

		[ForeignKey(nameof(LoanId))]
		public Loan Loan { get; private set; }

		[ForeignKey(nameof(BookId))]
		public Book Book { get; private set; }

		[NotMapped]
		public bool IsReturned => ActualReturnDate.HasValue;

		private LoanItem() { }

		private LoanItem(int loanId, int bookId, DateTime? actualReturnDate)
		{
			LoanId = loanId;
			BookId = bookId;
			ActualReturnDate = actualReturnDate;
		}

		public static LoanItem Create(int id, int loanId, int bookId, DateTime? actualReturnDate = null)
		{
			if (loanId <= 0)
				throw new ArgumentException("Не указана выдача.", nameof(loanId));
			if (bookId <= 0)
				throw new ArgumentException("Не указана книга.", nameof(bookId));

			return new LoanItem(loanId, bookId, actualReturnDate) { Id = id };
		}

		public void MarkReturned(DateTime returnDate)
		{
			if (IsReturned)
				throw new InvalidOperationException("Эта книга уже возвращена.");
			ActualReturnDate = returnDate.Date;
		}
	}
}