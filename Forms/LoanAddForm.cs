using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryAccounting.Models;
using LibraryAccounting.Repositories;

namespace LibraryAccounting.Forms
{
	public sealed class LoanAddForm : Form
	{
		private readonly ILoanRepository _loans;
		private readonly ILoanItemRepository _loanItems;
		private readonly IReaderRepository _readers;
		private readonly IBookRepository _books;
		private readonly ComboBox _readerCombo;
		private readonly ComboBox _librarianCombo;
		private readonly DateTimePicker _issueDatePicker;
		private readonly DateTimePicker _dueDatePicker;
		private readonly CheckBox _activeBox;
		private readonly CheckBox _overdueBox;
		private readonly CheckBox _partiallyReturnedBox;
		private readonly CheckBox _closedBox;
		private readonly DataGridView _booksGrid;

		public LoanAddForm(ILoanRepository loans, ILoanItemRepository loanItems, IReaderRepository readers,
			IBookRepository books, ILibrarianRepository librarians)
		{
			_loans = loans;
			_loanItems = loanItems;
			_readers = readers;
			_books = books;

			Text = "Оформление выдачи";
			ClientSize = new Size(760, 560);
			StartPosition = FormStartPosition.CenterParent;

			_readerCombo = Ui.AddComboField(this, "Читатель (только с действующим билетом):", 12);
			_librarianCombo = Ui.AddComboField(this, "Библиотекарь:", 66);
			_issueDatePicker = Ui.AddDateField(this, "Дата выдачи:", 120);
			_dueDatePicker = Ui.AddDateField(this, "Вернуть до:", 120, 250);
			_dueDatePicker.Value = DateTime.Today.AddDays(14);

			Controls.Add(new Label { Text = "Состояние выдачи (можно несколько):", Left = 400, Top = 12, AutoSize = true });
			_activeBox = new CheckBox { Text = "Активна", Left = 400, Top = 32, AutoSize = true, Checked = true };
			_overdueBox = new CheckBox { Text = "Просрочена", Left = 400, Top = 54, AutoSize = true };
			_partiallyReturnedBox = new CheckBox { Text = "Частично возвращена", Left = 400, Top = 76, AutoSize = true };
			_closedBox = new CheckBox { Text = "Закрыта", Left = 400, Top = 98, AutoSize = true };
			Controls.Add(_activeBox);
			Controls.Add(_overdueBox);
			Controls.Add(_partiallyReturnedBox);
			Controls.Add(_closedBox);

			Controls.Add(new Label { Text = "Отметьте книги и журналы к выдаче:", Left = 16, Top = 178, AutoSize = true });
			_booksGrid = Ui.CreateGrid();
			_booksGrid.Dock = DockStyle.None;
			_booksGrid.ReadOnly = false;
			_booksGrid.AutoGenerateColumns = false;
			_booksGrid.Left = 16;
			_booksGrid.Top = 200;
			_booksGrid.Width = 712;
			_booksGrid.Height = 300;
			_booksGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			_booksGrid.Columns.Add(new DataGridViewCheckBoxColumn { Name = "Issue", HeaderText = "Выдать", FillWeight = 15 });
			_booksGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Title", HeaderText = "Название", ReadOnly = true, FillWeight = 45 });
			_booksGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Author", HeaderText = "Автор", ReadOnly = true, FillWeight = 25 });
			_booksGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Type", HeaderText = "Тип", ReadOnly = true, FillWeight = 15 });
			foreach (Book book in _books.GetAll())
			{
				int rowIndex = _booksGrid.Rows.Add(false, book.Title, book.Author, book.TypeName);
				_booksGrid.Rows[rowIndex].Tag = book.Id;
			}
			Controls.Add(_booksGrid);
			Controls.Add(Ui.CreateToolbar(
				Ui.CreateButton("Оформить", OnSave),
				Ui.CreateButton("Отмена", (sender, e) => DialogResult = DialogResult.Cancel)));
		}

		private void OnSave(object sender, EventArgs e)
		{
			try
			{
				_booksGrid.EndEdit();
				ComboItem readerItem = _readerCombo.SelectedItem as ComboItem;
				if (readerItem == null)
					throw new ArgumentException("Выберите читателя.");
				ComboItem librarianItem = _librarianCombo.SelectedItem as ComboItem;
				if (librarianItem == null)
					throw new ArgumentException("Выберите библиотекаря.");

				Reader reader = _readers.GetById(readerItem.Id);
				if (reader == null)
					throw new InvalidOperationException("Читатель не найден.");
				if (!reader.HasValidCard(DateTime.Today))
					throw new ArgumentException("Выдача запрещена: читательский билет просрочен.");

				List<int> selectedBookIds = _booksGrid.Rows.Cast<DataGridViewRow>()
					.Where(row => Equals(row.Cells["Issue"].Value, true))
					.Select(row => Convert.ToInt32(row.Tag))
					.ToList();
				if (selectedBookIds.Count == 0)
					throw new ArgumentException("Отметьте хотя бы одну книгу или журнал.");

				HashSet<int> busyBookIds = new HashSet<int>(
					_loanItems.GetAll().Where(item => !item.IsReturned).Select(item => item.BookId));
				foreach (int bookId in selectedBookIds)
				{
					if (busyBookIds.Contains(bookId))
					{
						Book busyBook = _books.GetById(bookId);
						throw new ArgumentException("Издание «" + (busyBook == null ? "?" : busyBook.Title) + "» уже на руках и не возвращено.");
					}
				}

				LoanStatus status = LoanStatusUi.GetChecked(_activeBox, _overdueBox, _partiallyReturnedBox, _closedBox);
				Loan loan = Loan.Create(0, readerItem.Id, librarianItem.Id, _issueDatePicker.Value, _dueDatePicker.Value, status);
				_loans.AddWithBooks(loan, selectedBookIds);

				DialogResult = DialogResult.OK;
			}
			catch (Exception exception) when (exception is ArgumentException || exception is InvalidOperationException)
			{
				MessageBox.Show(exception.Message, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}