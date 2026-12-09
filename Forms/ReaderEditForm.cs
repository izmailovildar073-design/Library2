using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryAccounting.Models;
using LibraryAccounting.Repositories;

namespace LibraryAccounting.Forms
{
	public sealed class ReaderEditForm : Form
	{
		private readonly IReaderRepository _readers;
		private readonly int _readerId;
		private readonly TextBox _fullNameBox;
		private readonly TextBox _cardNumberBox;
		private readonly DateTimePicker _validUntilPicker;

		public ReaderEditForm(IReaderRepository readers, int readerId)
		{
			_readers = readers;
			_readerId = readerId;

			Text = readerId == 0 ? "Новый читатель" : "Редактирование читателя";
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			StartPosition = FormStartPosition.CenterParent;
			ClientSize = new Size(400, 230);

			_fullNameBox = Ui.AddTextField(this, "ФИО:", 12);
			_cardNumberBox = Ui.AddTextField(this, "Номер читательского билета:", 66);
			_validUntilPicker = Ui.AddDateField(this, "Билет действует до:", 120);
			Controls.Add(Ui.CreateToolbar(
				Ui.CreateButton("Сохранить", OnSave),
				Ui.CreateButton("Отмена", (sender, e) => DialogResult = DialogResult.Cancel)));

			if (readerId != 0)
			{
				Reader reader = _readers.GetById(readerId);
				if (reader == null)
					throw new InvalidOperationException("Читатель с Id=" + readerId + " не найден.");
				_fullNameBox.Text = reader.FullName;
				_cardNumberBox.Text = reader.CardNumber;
				_validUntilPicker.Value = reader.CardValidUntil;
			}
		}

		private void OnSave(object sender, EventArgs e)
		{
			try
			{
				Reader reader = Reader.Create(_readerId, _fullNameBox.Text, _cardNumberBox.Text, _validUntilPicker.Value);
				if (_readerId == 0)
					_readers.Add(reader);
				else
					_readers.Update(reader);
				DialogResult = DialogResult.OK;
			}
			catch (Exception exception) when (exception is ArgumentException || exception is InvalidOperationException)
			{
				MessageBox.Show(exception.Message, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}