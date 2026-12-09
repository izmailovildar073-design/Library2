using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryAccounting.Forms
{
	internal static class Ui
	{
		public static DataGridView CreateGrid()
		{
			return new DataGridView
			{
				Dock = DockStyle.Fill,
				ReadOnly = true,
				AllowUserToAddRows = false,
				AllowUserToDeleteRows = false,
				RowHeadersVisible = false,
				SelectionMode = DataGridViewSelectionMode.FullRowSelect,
				MultiSelect = false,
				AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
			};
		}

		public static Button CreateButton(string text, EventHandler onClick)
		{
			Button button = new Button { Text = text, Width = 150, Height = 30 };
			button.Click += onClick;
			return button;
		}

		public static FlowLayoutPanel CreateToolbar(params Button[] buttons)
		{
			FlowLayoutPanel panel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(8) };
			panel.Controls.AddRange(buttons);
			return panel;
		}

		public static TextBox AddTextField(Form form, string labelText, int top)
		{
			form.Controls.Add(new Label { Text = labelText, Left = 16, Top = top, AutoSize = true });
			TextBox textBox = new TextBox { Left = 16, Top = top + 22, Width = 360 };
			form.Controls.Add(textBox);
			return textBox;
		}

		public static ComboBox AddComboField(Form form, string labelText, int top)
		{
			form.Controls.Add(new Label { Text = labelText, Left = 16, Top = top, AutoSize = true });
			ComboBox comboBox = new ComboBox { Left = 16, Top = top + 22, Width = 360, DropDownStyle = ComboBoxStyle.DropDownList };
			form.Controls.Add(comboBox);
			return comboBox;
		}

		public static DateTimePicker AddDateField(Form form, string labelText, int top, int left = 16)
		{
			form.Controls.Add(new Label { Text = labelText, Left = left, Top = top, AutoSize = true });
			DateTimePicker picker = new DateTimePicker { Left = left, Top = top + 22, Width = 200, Format = DateTimePickerFormat.Short };
			form.Controls.Add(picker);
			return picker;
		}
	}

	internal sealed class ComboItem
	{
		public int Id { get; private set; }
		public string Text { get; private set; }

		public ComboItem(int id, string text)
		{
			Id = id;
			Text = text;
		}

		public override string ToString()
		{
			return Text;
		}
	        public static CheckedListBox AddCheckedListField(Form form, string labelText, int top, int left, int width, int height)
		{
			form.Controls.Add(new Label { Text = labelText, Left = left, Top = top, AutoSize = true });
			CheckedListBox list = new CheckedListBox
			{
				Left = left,
				Top = top + 22,
				Width = width,
				Height = height,
				CheckOnClick = true
			};
			form.Controls.Add(list);
			return list;
		}
	}
}