using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryAccounting.Models;
using LibraryAccounting.Repositories;

namespace LibraryAccounting.Forms
{
	public sealed class LoanStatusEditForm : Form
	{
		private readonly ILoanRepository _loans;
		private readonly int _loanId;
		private readonly CheckBox _activeBox;
		private readonly CheckBox _overdueBox;
		private readonly CheckBox _partiallyReturnedBox;
		private readonly CheckBox _closedBox;

		public LoanStatusEditForm(ILoanRepository loans, int loanId)
		{
			_loans = loans;
			_loanId = loanId;

			Text = "Состояние выдачи №" + loanId;
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			StartPosition = FormStartPosition.CenterParent;
			ClientSize = new Size(400, 220);

			Controls.Add(new Label { Text = "Отметьте состояния (хранятся вместе):", Left = 16, Top = 12, AutoSize = true });
			_activeBox = new CheckBox { Text = "Активна", Left = 16, Top = 36, AutoSize = true };
			_overdueBox = new CheckBox { Text = "Просрочена", Left = 16, Top = 60, AutoSize = true };
			_partiallyReturnedBox = new CheckBox { Text = "Частично возвращена", Left = 16, Top = 84, AutoSize = true };
			_closedBox = new CheckBox { Text = "Закрыта", Left = 16, Top = 108, AutoSize = true };
			Controls.Add(_activeBox);
			Controls.Add(_overdueBox);
			Controls.Add(_partiallyReturnedBox);
			Controls.Add(_closedBox);

			Loan loan = _loans.GetById(loanId);
			if (loan == null)
				throw new InvalidOperationException("Выдача с Id=" + loanId + " не найдена.");
			LoanStatusUi.SetChecked(loan.Status, _activeBox, _overdueBox, _partiallyReturnedBox, _closedBox);

			Controls.Add(Ui.CreateToolbar(
				Ui.CreateButton("Сохранить", OnSave),
				Ui.CreateButton("Отмена", (sender, e) => DialogResult = DialogResult.Cancel)));
		}

		private void OnSave(object sender, EventArgs e)
		{
			try
			{
				LoanStatus status = LoanStatusUi.GetChecked(_activeBox, _overdueBox, _partiallyReturnedBox, _closedBox);
				_loans.UpdateStatus(_loanId, status);
				DialogResult = DialogResult.OK;
			}
			catch (Exception exception) when (exception is ArgumentException || exception is InvalidOperationException)
			{
				MessageBox.Show(exception.Message, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}