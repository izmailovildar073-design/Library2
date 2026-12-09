using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using LibraryAccounting.Models;
using LibraryAccounting.Repositories;

namespace LibraryAccounting.Forms
{
	public sealed class ReaderListForm : Form
	{
		private readonly IReaderRepository _readers;
		private readonly ILoanRepository _loans;
		private readonly ILifetimeScope _scope;
		private readonly DataGridView _readersGrid = Ui.CreateGrid();

		public ReaderListForm(IReaderRepository readers, ILoanRepository loans, ILifetimeScope scope)
		{
			_readers = readers;
			_loans = loans;
			_scope = scope;

			Text = "Справочник читателей";
			ClientSize = new Size(920, 480);
			StartPosition = FormStartPosition.CenterParent;

			Controls.Add(_readersGrid);
			Controls.Add(Ui.CreateToolbar(
				Ui.CreateButton("Добавить", OnAdd),
				Ui.CreateButton("Редактировать", OnEdit),
				Ui.CreateButton("Удалить", OnDelete)));
			RefreshGrid();
		}

		private void RefreshGrid()
		{
			DateTime today = DateTime.Today;
			HashSet<int> debtorIds = new HashSet<int>(
				_loans.GetAll()
					.Where(loan => loan.Status.HasFlag(LoanStatus.Overdue))
					.Select(loan => loan.ReaderId));

			_readersGrid.DataSource = _readers.GetAll()
				.Select(reader => new
				{
					reader.Id,
					reader.FullName,
					reader.CardNumber,
					ValidUntil = reader.CardValidUntil.ToString("dd.MM.yyyy"),
					CardState = reader.HasValidCard(today) ? "Действителен" : "Просрочен",
					IsDebtor = debtorIds.Contains(reader.Id) ? "Да" : "Нет"
				})
				.ToList();

			_readersGrid.Columns["Id"].Visible = false;
			_readersGrid.Columns["FullName"].HeaderText = "ФИО";
			_readersGrid.Columns["CardNumber"].HeaderText = "Номер билета";
			_readersGrid.Columns["ValidUntil"].HeaderText = "Билет действует до";
			_readersGrid.Columns["CardState"].HeaderText = "Состояние билета";
			_readersGrid.Columns["IsDebtor"].HeaderText = "Должник";
		}

		private int? SelectedReaderId()
		{
			return _readersGrid.CurrentRow == null ? (int?)null : Convert.ToInt32(_readersGrid.CurrentRow.Cells["Id"].Value);
		}

		private void OnAdd(object sender, EventArgs e)
		{
			OpenEditor(0);
		}

		private void OnEdit(object sender, EventArgs e)
		{
			int? id = SelectedReaderId();
			if (id == null)
			{
				MessageBox.Show("Выберите читателя в списке.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			OpenEditor(id.Value);
		}

		private void OpenEditor(int readerId)
		{
			using (ILifetimeScope scope = _scope.BeginLifetimeScope())
			using (ReaderEditForm editor = scope.Resolve<ReaderEditForm>(TypedParameter.From(readerId)))
			{
				if (editor.ShowDialog(this) == DialogResult.OK)
					RefreshGrid();
			}
		}

		private void OnDelete(object sender, EventArgs e)
		{
			int? id = SelectedReaderId();
			if (id == null)
			{
				MessageBox.Show("Выберите читателя в списке.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			if (_loans.GetAll().Any(loan => loan.ReaderId == id.Value))
			{
				MessageBox.Show("Нельзя удалить читателя, у которого есть выдачи.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			if (MessageBox.Show("Удалить выбранного читателя?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				_readers.Delete(id.Value);
				RefreshGrid();
			}
		}
	}
}