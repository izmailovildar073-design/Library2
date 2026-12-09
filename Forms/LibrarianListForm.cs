using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using LibraryAccounting.Repositories;

namespace LibraryAccounting.Forms
{
	public sealed class LibrarianListForm : Form
	{
		private readonly ILibrarianRepository _librarians;
		private readonly ILoanRepository _loans;
		private readonly ILifetimeScope _scope;
		private readonly DataGridView _librariansGrid = Ui.CreateGrid();

		public LibrarianListForm(ILibrarianRepository librarians, ILoanRepository loans, ILifetimeScope scope)
		{
			_librarians = librarians;
			_loans = loans;
			_scope = scope;

			Text = "Справочник библиотекарей";
			ClientSize = new Size(760, 440);
			StartPosition = FormStartPosition.CenterParent;

			Controls.Add(_librariansGrid);
			Controls.Add(Ui.CreateToolbar(
				Ui.CreateButton("Добавить", OnAdd),
				Ui.CreateButton("Редактировать", OnEdit),
				Ui.CreateButton("Удалить", OnDelete)));
			RefreshGrid();
		}

		private void RefreshGrid()
		{
			_librariansGrid.DataSource = _librarians.GetAll()
				.Select(librarian => new { librarian.Id, librarian.FullName, librarian.Position })
				.ToList();
			_librariansGrid.Columns["Id"].Visible = false;
			_librariansGrid.Columns["FullName"].HeaderText = "ФИО";
			_librariansGrid.Columns["Position"].HeaderText = "Должность";
		}

		private int? SelectedLibrarianId()
		{
			return _librariansGrid.CurrentRow == null ? (int?)null : Convert.ToInt32(_librariansGrid.CurrentRow.Cells["Id"].Value);
		}

		private void OnAdd(object sender, EventArgs e)
		{
			OpenEditor(0);
		}

		private void OnEdit(object sender, EventArgs e)
		{
			int? id = SelectedLibrarianId();
			if (id == null)
			{
				MessageBox.Show("Выберите библиотекаря в списке.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			OpenEditor(id.Value);
		}

		private void OpenEditor(int librarianId)
		{
			using (ILifetimeScope scope = _scope.BeginLifetimeScope())
			using (LibrarianEditForm editor = scope.Resolve<LibrarianEditForm>(TypedParameter.From(librarianId)))
			{
				if (editor.ShowDialog(this) == DialogResult.OK)
					RefreshGrid();
			}
		}

		private void OnDelete(object sender, EventArgs e)
		{
			int? id = SelectedLibrarianId();
			if (id == null)
			{
				MessageBox.Show("Выберите библиотекаря в списке.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			if (_loans.GetAll().Any(loan => loan.LibrarianId == id.Value))
			{
				MessageBox.Show("Нельзя удалить библиотекаря, который оформлял выдачи.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			if (MessageBox.Show("Удалить выбранного библиотекаря?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				_librarians.Delete(id.Value);
				RefreshGrid();
			}
		}
	}
}