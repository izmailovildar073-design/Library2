using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryAccounting.Models;
using LibraryAccounting.Repositories;

namespace LibraryAccounting.Forms
{
	public sealed class LibrarianEditForm : Form
	{
		private readonly ILibrarianRepository _librarians;
		private readonly int _librarianId;
		private readonly TextBox _fullNameBox;
		private readonly TextBox _positionBox;

		public LibrarianEditForm(ILibrarianRepository librarians, int librarianId)
		{
			_librarians = librarians;
			_librarianId = librarianId;

			Text = librarianId == 0 ? "Новый библиотекарь" : "Редактирование библиотекаря";
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			StartPosition = FormStartPosition.CenterParent;
			ClientSize = new Size(400, 180);

			_fullNameBox = Ui.AddTextField(this, "ФИО:", 12);
			_positionBox = Ui.AddTextField(this, "Должность:", 66);
			Controls.Add(Ui.CreateToolbar(
				Ui.CreateButton("Сохранить", OnSave),
				Ui.CreateButton("Отмена", (sender, e) => DialogResult = DialogResult.Cancel)));

			if (librarianId != 0)
			{
				Librarian librarian = _librarians.GetById(librarianId);
				if (librarian == null)
					throw new InvalidOperationException("Библиотекарь с Id=" + librarianId + " не найден.");
				_fullNameBox.Text = librarian.FullName;
				_positionBox.Text = librarian.Position;
			}
		}

		private void OnSave(object sender, EventArgs e)
		{
			try
			{
				Librarian librarian = Librarian.Create(_librarianId, _fullNameBox.Text, _positionBox.Text);
				if (_librarianId == 0)
					_librarians.Add(librarian);
				else
					_librarians.Update(librarian);
				DialogResult = DialogResult.OK;
			}
			catch (Exception exception) when (exception is ArgumentException || exception is InvalidOperationException)
			{
				MessageBox.Show(exception.Message, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}