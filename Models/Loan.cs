using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryAccounting.Models
{
	public sealed class Loan
	{
		[Key]
		[Column("id")]
		public int Id { get; private set; }

		[Column("reader_id")]
		public int ReaderId { get; private set; }

		[Column("librarian_id")]
		public int LibrarianId { get; private set; }

		[Column("issue_date")]
		public DateTime IssueDate { get; private set; }

		[Column("due_date")]
		public DateTime DueDate { get; private set; }

		[Column("status")]
		public LoanStatus Status { get; private set; }

		[ForeignKey(nameof(ReaderId))]
		public Reader Reader { get; private set; }

		[ForeignKey(nameof(LibrarianId))]
		public Librarian Librarian { get; private set; }

		private Loan() { }

		private Loan(int readerId, int librarianId, DateTime issueDate, DateTime dueDate)
		{
			ReaderId = readerId;
			LibrarianId = librarianId;
			IssueDate = issueDate;
			DueDate = dueDate;
		}

		public static Loan Create(int id, int readerId, int librarianId, DateTime issueDate, DateTime dueDate, LoanStatus status)
		{
			if (readerId <= 0)
				throw new ArgumentException("Не указан читатель.", nameof(readerId));
			if (librarianId <= 0)
				throw new ArgumentException("Не указан библиотекарь.", nameof(librarianId));
			if (dueDate.Date < issueDate.Date)
				throw new ArgumentException("Дата возврата не может быть раньше даты выдачи.", nameof(dueDate));
			ValidateStatus(status);

			return new Loan(readerId, librarianId, issueDate.Date, dueDate.Date) { Id = id, Status = status };
		}

		public void ChangeStatus(LoanStatus status)
		{
			ValidateStatus(status);
			Status = status;
		}

		private static void ValidateStatus(LoanStatus status)
		{
			if (status == LoanStatus.None)
				throw new ArgumentException("Отметьте хотя бы одно состояние выдачи.", nameof(status));
			if (status.HasFlag(LoanStatus.Closed) && status != LoanStatus.Closed)
				throw new ArgumentException("Состояние «Закрыта» нельзя совмещать с другими.", nameof(status));
		}
	}
}