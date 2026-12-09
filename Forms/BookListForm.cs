using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using LibraryAccounting.Repositories;

namespace LibraryAccounting.Forms
{
	public sealed class BookListForm : Form
	{
		private readonly IBookRepository _books;
		private readonly ILoanItemRepository _loanItems;
		private readonly ILifetimeScope _scope;
		private readonly DataGridView _booksGrid = Ui.CreateGrid();

		public BookListForm(IBookRepository books, ILoanItemRepository loanItems, ILifetimeScope scope)
		{
			_books = books;
			_loanItems = loanItems;
			_scope = scope;

			Text = "Справочник книг и журналов";
			ClientSize = new Size(920, 480);
			StartPosition = FormStartPosition.CenterParent;

			Controls.Add(_booksGrid);
			Controls.Add(Ui.CreateToolbar(
				Ui.CreateButton("Добавить", OnAdd),
				Ui.CreateButton("Редактировать", OnEdit),
				Ui.CreateButton("Удалить", OnDelete)));
			RefreshGrid();
		}

		private void RefreshGrid()
		{
			_booksGrid.DataSource = _books.GetAll()
				.Select(book => new { book.Id, book.Title, book.Author, book.Subject, book.TypeName })
				.ToList();
			_booksGrid.Columns["Id"].Visible = false;
			_booksGrid.Columns["Title"].HeaderText = "Название";
			_booksGrid.Columns["Author"].HeaderText = "Автор";
			_booksGrid.Columns["Subject"].HeaderText = "Тематика";
			_booksGrid.Columns["TypeName"].HeaderText = "Тип издания";
		}

		private int? SelectedBookId()
		{
			return _booksGrid.CurrentRow == null ? (int?)null : Convert.ToInt32(_booksGrid.CurrentRow.Cells["Id"].Value);
		}

		private void OnAdd(object sender, EventArgs e)
		{
			OpenEditor(0);
		}

		private void OnEdit(object sender, EventArgs e)
		{
			int? id = SelectedBookId();
			if (id == null)
			{
				MessageBox.Show("Выберите издание в списке.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			OpenEditor(id.Value);
		}

		private void OpenEditor(int bookId)
		{
			using (ILifetimeScope scope = _scope.BeginLifetimeScope())
			using (BookEditForm editor = scope.Resolve<BookEditForm>(TypedParameter.From(bookId)))
			{
				if (editor.ShowDialog(this) == DialogResult.OK)
					RefreshGrid();
			}
		}

		private void OnDelete(object sender, EventArgs e)
		{
			int? id = SelectedBookId();
			if (id == null)
			{
				MessageBox.Show("Выберите издание в списке.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			if (_loanItems.GetAll().Any(item => item.BookId == id.Value))
			{
				MessageBox.Show("Нельзя удалить издание, которое участвует в выдачах.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			if (MessageBox.Show("Удалить выбранное издание?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				_books.Delete(id.Value);
				RefreshGrid();
			}
		}
	}
}