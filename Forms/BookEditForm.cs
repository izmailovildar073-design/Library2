using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryAccounting.Models;
using LibraryAccounting.Repositories;

namespace LibraryAccounting.Forms
{
	public sealed class BookEditForm : Form
	{
		private readonly IBookRepository _books;
		private readonly int _bookId;
		private readonly TextBox _titleBox;
		private readonly TextBox _authorBox;
		private readonly TextBox _subjectBox;
		private readonly ComboBox _typeCombo;

		public BookEditForm(IBookRepository books, int bookId)
		{
			_books = books;
			_bookId = bookId;

			Text = bookId == 0 ? "Новое издание" : "Редактирование издания";
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			StartPosition = FormStartPosition.CenterParent;
			ClientSize = new Size(400, 290);

			_titleBox = Ui.AddTextField(this, "Название:", 12);
			_authorBox = Ui.AddTextField(this, "Автор:", 66);
			_subjectBox = Ui.AddTextField(this, "Тематика:", 120);
			_typeCombo = Ui.AddComboField(this, "Тип издания:", 174);
			_typeCombo.Items.AddRange(new object[] { "Книга", "Журнал" });
			_typeCombo.SelectedIndex = 0;
			Controls.Add(Ui.CreateToolbar(
				Ui.CreateButton("Сохранить", OnSave),
				Ui.CreateButton("Отмена", (sender, e) => DialogResult = DialogResult.Cancel)));

			if (bookId != 0)
			{
				Book book = _books.GetById(bookId);
				if (book == null)
					throw new InvalidOperationException("Книга с Id=" + bookId + " не найдена.");
				_titleBox.Text = book.Title;
				_authorBox.Text = book.Author;
				_subjectBox.Text = book.Subject;
				_typeCombo.SelectedIndex = (int)book.Type;
			}
		}

		private void OnSave(object sender, EventArgs e)
		{
			try
			{
				Book book = Book.Create(_bookId, _titleBox.Text, _authorBox.Text, _subjectBox.Text,
					(PublicationType)_typeCombo.SelectedIndex);
				if (_bookId == 0)
					_books.Add(book);
				else
					_books.Update(book);
				DialogResult = DialogResult.OK;
			}
			catch (Exception exception) when (exception is ArgumentException || exception is InvalidOperationException)
			{
				MessageBox.Show(exception.Message, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}