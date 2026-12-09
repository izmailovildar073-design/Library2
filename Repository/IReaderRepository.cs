using System.Collections.Generic;
using LibraryAccounting.Models;

namespace LibraryAccounting.Repositories
{
	public interface IReaderRepository
	{
		IReadOnlyList<Reader> GetAll();
		Reader GetById(int id);
		int Add(Reader reader);
		void Update(Reader reader);
		void Delete(int id);
	}
}