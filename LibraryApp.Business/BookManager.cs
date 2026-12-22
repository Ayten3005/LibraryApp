using LibraryApp.DataAccess;
using LibraryApp.Entities;
using System;
using System.Collections.Generic;

namespace LibraryApp.Business
{
    public class BookManager
    {
        private readonly IBaseRepository<Book> _bookRepo;

        public BookManager()
        {
            _bookRepo = new BookRepository();
        }

        public List<Book> GetAll() => _bookRepo.GetAll();
        public Book GetById(int id) => _bookRepo.GetById(id);

        public void Add(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
                throw new Exception("Kitabın adı boş ola bilməz.");
            if (book.PageCount <= 0)
                throw new Exception("Səhifə sayı 0-dan böyük olmalıdır.");

            _bookRepo.Add(book);
        }

        public void Update(Book book) => _bookRepo.Update(book);
        public void Delete(int id) => _bookRepo.Delete(id);
    }
}