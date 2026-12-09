using System.Collections.Generic;
using System.Windows.Forms;
using LibraryAccounting.Models;

namespace LibraryAccounting.Forms
{
	internal static class LoanStatusUi
	{
		public static void SetChecked(LoanStatus status, CheckBox active, CheckBox overdue, CheckBox partiallyReturned, CheckBox closed)
		{
			active.Checked = status.HasFlag(LoanStatus.Active);
			overdue.Checked = status.HasFlag(LoanStatus.Overdue);
			partiallyReturned.Checked = status.HasFlag(LoanStatus.PartiallyReturned);
			closed.Checked = status.HasFlag(LoanStatus.Closed);
		}

		public static LoanStatus GetChecked(CheckBox active, CheckBox overdue, CheckBox partiallyReturned, CheckBox closed)
		{
			LoanStatus result = LoanStatus.None;
			if (active.Checked)
				result |= LoanStatus.Active;
			if (overdue.Checked)
				result |= LoanStatus.Overdue;
			if (partiallyReturned.Checked)
				result |= LoanStatus.PartiallyReturned;
			if (closed.Checked)
				result |= LoanStatus.Closed;
			return result;
		}

		public static string Describe(LoanStatus status)
		{
			if (status == LoanStatus.None)
				return "Не отмечено";
			if (status == LoanStatus.Closed)
				return "Закрыта (всё возвращено)";
			List<string> parts = new List<string>();
			if (status.HasFlag(LoanStatus.Active))
				parts.Add("Активна");
			if (status.HasFlag(LoanStatus.Overdue))
				parts.Add("Просрочена");
			if (status.HasFlag(LoanStatus.PartiallyReturned))
				parts.Add("частично возвращена");
			return string.Join(", ", parts);
		}
	}
}