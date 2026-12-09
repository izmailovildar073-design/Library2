using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryAccounting.Models
{
	public sealed class Book
	{
		[Key]
		[Column("id")]
		public int Id { get; private set; }

		[Required]
		[Column("title")]
		public string Title { get; private set; }

		[Required]
		[Column("author")]
		public string Author { get; private set; }

		[Required]
		[Column("subject")]
		public string Subject { get; private set; }

		[Column("type")]
		public PublicationType Type { get; private set; }

		private Book() { }

		private Book(string title, string author, string subject)
		{
			Title = title;
			Author = author;
			Subject = subject;
		}

		public static Book Create(int id, string title, string author, string subject, PublicationType type)
		{
			if (string.IsNullOrWhiteSpace(title))
				throw new ArgumentException("Название издания не может быть пустым.", nameof(title));
			if (string.IsNullOrWhiteSpace(author))
				throw new ArgumentException("Автор не может быть пустым.", nameof(author));
			if (string.IsNullOrWhiteSpace(subject))
				throw new ArgumentException("Тематика не может быть пустой.", nameof(subject));

			return new Book(title.Trim(), author.Trim(), subject.Trim()) { Id = id, Type = type };
		}

		[NotMapped]
		public string TypeName
		{
			get
			{
				switch (Type)
				{
					case PublicationType.Book: return "Книга";
					case PublicationType.Journal: return "Журнал";
					default: return "Неизвестно";
				}
			}
		}
	}
}