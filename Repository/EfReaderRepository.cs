using System;
using System.Collections.Generic;
using System.Linq;
using LibraryAccounting.Data;
using LibraryAccounting.Models;
using Microsoft.EntityFrameworkCore;
using ILogger = Serilog.ILogger;

namespace LibraryAccounting.Repositories
{
	public sealed class EfReaderRepository : IReaderRepository
	{
		private readonly DataContext _context;
		private readonly ILogger _logger;

		public EfReaderRepository(DataContext context, ILogger logger)
		{
			_context = context;
			_logger = logger;
		}

		public IReadOnlyList<Reader> GetAll()
		{
			_logger.Information("Запрос списка читателей");
			List<Reader> readers = _context.Readers.AsNoTracking().OrderBy(reader => reader.Id).ToList();
			_logger.Information("Получено читателей: {Count}", readers.Count);
			return readers;
		}

		public Reader GetById(int id)
		{
			return _context.Readers.AsNoTracking().FirstOrDefault(reader => reader.Id == id);
		}

		public int Add(Reader reader)
		{
			if (reader == null)
				throw new ArgumentNullException(nameof(reader));
			EnsureUniqueCardNumber(reader);
			_logger.Information("Добавление читателя {FullName}, билет {CardNumber}", reader.FullName, reader.CardNumber);
			_context.Readers.Add(reader);
			_context.SaveChanges();
			_logger.Information("Читатель сохранён, Id={Id}", reader.Id);
			return reader.Id;
		}

		public void Update(Reader reader)
		{
			if (reader == null)
				throw new ArgumentNullException(nameof(reader));
			EnsureUniqueCardNumber(reader);
			_logger.Information("Обновление читателя Id={Id}", reader.Id);
			_context.Readers.Update(reader);
			_context.SaveChanges();
			_logger.Information("Читатель Id={Id} обновлён", reader.Id);
		}

		public void Delete(int id)
		{
			Reader reader = _context.Readers.Find(id);
			if (reader == null)
				throw new InvalidOperationException("Читатель с Id=" + id + " не найден.");
			_logger.Information("Удаление читателя Id={Id}", id);
			_context.Readers.Remove(reader);
			_context.SaveChanges();
			_logger.Information("Читатель Id={Id} удалён", id);
		}

		private void EnsureUniqueCardNumber(Reader reader)
		{
			if (_context.Readers.Any(item => item.CardNumber == reader.CardNumber && item.Id != reader.Id))
				throw new InvalidOperationException("Читатель с таким номером билета уже существует.");
		}
	}
}