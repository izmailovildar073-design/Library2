using System.Collections.Generic;
using LibraryAccounting.Models;

namespace LibraryAccounting.Repositories
{
	public interface IBookRepository
	{
		IReadOnlyList<Book> GetAll();
		Book GetById(int id);
		int Add(Book book);
		void Update(Book book);
		void Delete(int id);
	}
}