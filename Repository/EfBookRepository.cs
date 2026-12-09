using System;
using System.Collections.Generic;
using System.Linq;
using LibraryAccounting.Data;
using LibraryAccounting.Models;
using Microsoft.EntityFrameworkCore;
using ILogger = Serilog.ILogger;

namespace LibraryAccounting.Repositories
{
	public sealed class EfBookRepository : IBookRepository
	{
		private readonly DataContext _context;
		private readonly ILogger _logger;

		public EfBookRepository(DataContext context, ILogger logger)
		{
			_context = context;
			_logger = logger;
		}

		public IReadOnlyList<Book> GetAll()
		{
			_logger.Information("Запрос списка изданий");
			List<Book> books = _context.Books.AsNoTracking().OrderBy(book => book.Id).ToList();
			_logger.Information("Получено изданий: {Count}", books.Count);
			return books;
		}

		public Book GetById(int id)
		{
			return _context.Books.AsNoTracking().FirstOrDefault(book => book.Id == id);
		}

		public int Add(Book book)
		{
			if (book == null)
				throw new ArgumentNullException(nameof(book));
			_logger.Information("Добавление издания {Title}", book.Title);
			_context.Books.Add(book);
			_context.SaveChanges();
			_logger.Information("Издание сохранено, Id={Id}", book.Id);
			return book.Id;
		}

		public void Update(Book book)
		{
			if (book == null)
				throw new ArgumentNullException(nameof(book));
			_logger.Information("Обновление издания Id={Id}", book.Id);
			_context.Books.Update(book);
			_context.SaveChanges();
			_logger.Information("Издание Id={Id} обновлено", book.Id);
		}

		public void Delete(int id)
		{
			Book book = _context.Books.Find(id);
			if (book == null)
				throw new InvalidOperationException("Книга с Id=" + id + " не найдена.");
			_logger.Information("Удаление издания Id={Id}", id);
			_context.Books.Remove(book);
			_context.SaveChanges();
			_logger.Information("Издание Id={Id} удалено", id);
		}
	}
}