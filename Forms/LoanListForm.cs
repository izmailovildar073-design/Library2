using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using LibraryAccounting.Repositories;

namespace LibraryAccounting.Forms
{
	public sealed class LoanListForm : Form
	{
		private readonly ILoanRepository _loans;
		private readonly ILoanItemRepository _loanItems;
		private readonly IReaderRepository _readers;
		private readonly IBookRepository _books;
		private readonly ILibrarianRepository _librarians;
		private readonly ILifetimeScope _scope;
		private readonly DataGridView _loansGrid = Ui.CreateGrid();
		private readonly DataGridView _itemsGrid = Ui.CreateGrid();

		public LoanListForm(ILoanRepository loans, ILoanItemRepository loanItems, IReaderRepository readers,
			IBookRepository books, ILibrarianRepository librarians, ILifetimeScope scope)
		{
			_loans = loans;
			_loanItems = loanItems;
			_readers = readers;
			_books = books;
			_librarians = librarians;
			_scope = scope;

			Text = "Выдачи книг и журналов";
			ClientSize = new Size(980, 620);
			StartPosition = FormStartPosition.CenterParent;

			TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
			layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
			layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

			GroupBox loansGroup = new GroupBox { Text = "Выдачи", Dock = DockStyle.Fill };
			loansGroup.Controls.Add(_loansGrid);
			GroupBox itemsGroup = new GroupBox { Text = "Книги в выбранной выдаче", Dock = DockStyle.Fill };
			itemsGroup.Controls.Add(_itemsGrid);
			layout.Controls.Add(loansGroup, 0, 0);
			layout.Controls.Add(itemsGroup, 0, 1);

			Controls.Add(layout);
			Controls.Add(Ui.CreateToolbar(
				Ui.CreateButton("Оформить выдачу", OnAdd),
				Ui.CreateButton("Изменить состояние", OnChangeStatus),
				Ui.CreateButton("Отметить возврат", OnMarkReturned),
				Ui.CreateButton("Обновить", (sender, e) => RefreshGrids())));

			_loansGrid.SelectionChanged += (sender, e) => RefreshItemsGrid();
			RefreshGrids();
		}

		private void RefreshGrids()
		{
			_loansGrid.DataSource = _loans.GetAll()
				.Select(loan => new
				{
					loan.Id,
					ReaderName = _readers.GetById(loan.ReaderId) == null ? "—" : _readers.GetById(loan.ReaderId).FullName,
					LibrarianName = _librarians.GetById(loan.LibrarianId) == null ? "—" : _librarians.GetById(loan.LibrarianId).FullName,
					IssueDate = loan.IssueDate.ToString("dd.MM.yyyy"),
					DueDate = loan.DueDate.ToString("dd.MM.yyyy"),
					StatusCode = (int)loan.Status,
					Status = LoanStatusUi.Describe(loan.Status)
				})
				.ToList();

			_loansGrid.Columns["Id"].Visible = false;
			_loansGrid.Columns["ReaderName"].HeaderText = "Читатель";
			_loansGrid.Columns["LibrarianName"].HeaderText = "Библиотекарь";
			_loansGrid.Columns["IssueDate"].HeaderText = "Дата выдачи";
			_loansGrid.Columns["DueDate"].HeaderText = "Вернуть до";
			_loansGrid.Columns["StatusCode"].HeaderText = "Код состояния";
			_loansGrid.Columns["Status"].HeaderText = "Состояние";
			RefreshItemsGrid();
		}

		private void RefreshItemsGrid()
		{
			if (_loansGrid.CurrentRow == null)
			{
				_itemsGrid.DataSource = null;
				return;
			}
			int loanId = Convert.ToInt32(_loansGrid.CurrentRow.Cells["Id"].Value);
			_itemsGrid.DataSource = _loanItems.GetByLoan(loanId)
				.Select(item => new
				{
					item.Id,
					BookTitle = _books.GetById(item.BookId) == null ? "—" : _books.GetById(item.BookId).Title,
					Returned = item.ActualReturnDate.HasValue ? item.ActualReturnDate.Value.ToString("dd.MM.yyyy") : "Не возвращена"
				})
				.ToList();
			_itemsGrid.Columns["Id"].Visible = false;
			_itemsGrid.Columns["BookTitle"].HeaderText = "Книга / журнал";
			_itemsGrid.Columns["Returned"].HeaderText = "Дата возврата";
		}

		private void OnAdd(object sender, EventArgs e)
		{
			using (ILifetimeScope scope = _scope.BeginLifetimeScope())
			using (LoanAddForm addForm = scope.Resolve<LoanAddForm>())
			{
				if (addForm.ShowDialog(this) == DialogResult.OK)
					RefreshGrids();
			}
		}

		private void OnChangeStatus(object sender, EventArgs e)
		{
			if (_loansGrid.CurrentRow == null)
			{
				MessageBox.Show("Выберите выдачу в списке.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			int loanId = Convert.ToInt32(_loansGrid.CurrentRow.Cells["Id"].Value);
			using (ILifetimeScope scope = _scope.BeginLifetimeScope())
			using (LoanStatusEditForm editor = scope.Resolve<LoanStatusEditForm>(TypedParameter.From(loanId)))
			{
				if (editor.ShowDialog(this) == DialogResult.OK)
					RefreshGrids();
			}
		}

		private void OnMarkReturned(object sender, EventArgs e)
		{
			if (_itemsGrid.CurrentRow == null)
			{
				MessageBox.Show("Выберите книгу в выбранной выдаче.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			int itemId = Convert.ToInt32(_itemsGrid.CurrentRow.Cells["Id"].Value);
			try
			{
				_loanItems.MarkReturned(itemId, DateTime.Today);
				RefreshGrids();
			}
			catch (InvalidOperationException exception)
			{
				MessageBox.Show(exception.Message, "Возврат", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}