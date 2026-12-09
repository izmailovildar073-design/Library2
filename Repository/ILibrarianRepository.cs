using System.Collections.Generic;
using LibraryAccounting.Models;

namespace LibraryAccounting.Repositories
{
	public interface ILibrarianRepository
	{
		IReadOnlyList<Librarian> GetAll();
		Librarian GetById(int id);
		int Add(Librarian librarian);
		void Update(Librarian librarian);
		void Delete(int id);
	}
}