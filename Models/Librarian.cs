using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryAccounting.Models
{
	public sealed class Librarian
	{
		[Key]
		[Column("id")]
		public int Id { get; private set; }

		[Required]
		[Column("full_name")]
		public string FullName { get; private set; }

		[Required]
		[Column("position")]
		public string Position { get; private set; }

		private Librarian() { }

		private Librarian(string fullName, string position)
		{
			FullName = fullName;
			Position = position;
		}

		public static Librarian Create(int id, string fullName, string position)
		{
			if (string.IsNullOrWhiteSpace(fullName))
				throw new ArgumentException("ФИО библиотекаря не может быть пустым.", nameof(fullName));
			if (string.IsNullOrWhiteSpace(position))
				throw new ArgumentException("Должность не может быть пустой.", nameof(position));

			return new Librarian(fullName.Trim(), position.Trim()) { Id = id };
		}
	}
}