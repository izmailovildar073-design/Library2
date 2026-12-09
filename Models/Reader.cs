using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryAccounting.Models
{
	public sealed class Reader
	{
		[Key]
		[Column("id")]
		public int Id { get; private set; }

		[Required]
		[Column("full_name")]
		public string FullName { get; private set; }

		[Required]
		[Column("card_number")]
		public string CardNumber { get; private set; }

		[Column("card_valid_until")]
		public DateTime CardValidUntil { get; private set; }

		private Reader() { }

		private Reader(string fullName, string cardNumber)
		{
			FullName = fullName;
			CardNumber = cardNumber;
		}

		public static Reader Create(int id, string fullName, string cardNumber, DateTime cardValidUntil)
		{
			if (string.IsNullOrWhiteSpace(fullName))
				throw new ArgumentException("ФИО читателя не может быть пустым.", nameof(fullName));
			if (string.IsNullOrWhiteSpace(cardNumber))
				throw new ArgumentException("Номер читательского билета не может быть пустым.", nameof(cardNumber));

			return new Reader(fullName.Trim(), cardNumber.Trim()) { Id = id, CardValidUntil = cardValidUntil.Date };
		}

		public bool HasValidCard(DateTime today)
		{
			return CardValidUntil.Date >= today.Date;
		}
	}
}