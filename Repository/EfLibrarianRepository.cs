using System;
using System.Collections.Generic;
using System.Linq;
using LibraryAccounting.Data;
using LibraryAccounting.Models;
using Microsoft.EntityFrameworkCore;
using ILogger = Serilog.ILogger;

namespace LibraryAccounting.Repositories
{
	public sealed class EfLibrarianRepository : ILibrarianRepository
	{
		private readonly DataContext _context;
		private readonly ILogger _logger;

		public EfLibrarianRepository(DataContext context, ILogger logger)
		{
			_context = context;
			_logger = logger;
		}

		public IReadOnlyList<Librarian> GetAll()
		{
			_logger.Information("Запрос списка библиотекарей");
			List<Librarian> librarians = _context.Librarians.AsNoTracking().OrderBy(librarian => librarian.Id).ToList();
			_logger.Information("Получено библиотекарей: {Count}", librarians.Count);
			return librarians;
		}

		public Librarian GetById(int id)
		{
			return _context.Librarians.AsNoTracking().FirstOrDefault(librarian => librarian.Id == id);
		}

		public int Add(Librarian librarian)
		{
			if (librarian == null)
				throw new ArgumentNullException(nameof(librarian));
			_logger.Information("Добавление библиотекаря {FullName}", librarian.FullName);
			_context.Librarians.Add(librarian);
			_context.SaveChanges();
			_logger.Information("Библиотекарь сохранён, Id={Id}", librarian.Id);
			return librarian.Id;
		}

		public void Update(Librarian librarian)
		{
			if (librarian == null)
				throw new ArgumentNullException(nameof(librarian));
			_logger.Information("Обновление библиотекаря Id={Id}", librarian.Id);
			_context.Librarians.Update(librarian);
			_context.SaveChanges();
			_logger.Information("Библиотекарь Id={Id} обновлён", librarian.Id);
		}

		public void Delete(int id)
		{
			Librarian librarian = _context.Librarians.Find(id);
			if (librarian == null)
				throw new InvalidOperationException("Библиотекарь с Id=" + id + " не найден.");
			_logger.Information("Удаление библиотекаря Id={Id}", id);
			_context.Librarians.Remove(librarian);
			_context.SaveChanges();
			_logger.Information("Библиотекарь Id={Id} удалён", id);
		}
	}
}