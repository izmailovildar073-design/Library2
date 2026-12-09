using System.Drawing;
using System.Windows.Forms;
using Autofac;

namespace LibraryAccounting.Forms
{
	public sealed class MainForm : Form
	{
		private readonly ILifetimeScope _scope;

		public MainForm(ILifetimeScope scope)
		{
			_scope = scope;
			Text = "Учёт выдачи книг и журналов в библиотеке";
			ClientSize = new Size(900, 560);
			StartPosition = FormStartPosition.CenterScreen;

			Label hintLabel = new Label
			{
				Text = "Вариант 11. Выберите раздел в меню.",
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleCenter
			};

			MenuStrip menu = new MenuStrip();
			ToolStripMenuItem catalogsMenu = new ToolStripMenuItem("Справочники");
			catalogsMenu.DropDownItems.Add("Читатели", null, (sender, e) => OpenForm<ReaderListForm>());
			catalogsMenu.DropDownItems.Add("Книги и журналы", null, (sender, e) => OpenForm<BookListForm>());
			catalogsMenu.DropDownItems.Add("Библиотекари", null, (sender, e) => OpenForm<LibrarianListForm>());

			ToolStripMenuItem operationsMenu = new ToolStripMenuItem("Операции");
			operationsMenu.DropDownItems.Add("Выдачи книг и журналов", null, (sender, e) => OpenForm<LoanListForm>());

			ToolStripMenuItem reportsMenu = new ToolStripMenuItem("Отчёты");

			menu.Items.AddRange(new ToolStripItem[] { catalogsMenu, operationsMenu, reportsMenu });
			MainMenuStrip = menu;
			Controls.Add(hintLabel);
			Controls.Add(menu);
		}

		private void OpenForm<TForm>() where TForm : Form
		{
			using (ILifetimeScope scope = _scope.BeginLifetimeScope())
			using (TForm form = scope.Resolve<TForm>())
			{
				form.ShowDialog(this);
			}
		}
	}
}