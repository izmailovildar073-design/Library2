using System;

namespace LibraryAccounting.Models
{
	[Flags]
	public enum LoanStatus
	{
		None = 0,
		Active = 1,
		Overdue = 2,
		PartiallyReturned = 4,
		Closed = 8
	}
}