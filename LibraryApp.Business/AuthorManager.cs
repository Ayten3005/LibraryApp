using LibraryApp.DataAccess;
using LibraryApp.Entities;
using System;
using System.Collections.Generic;

namespace LibraryApp.Business
{
    public class AuthorManager
    {
        private readonly IBaseRepository<Author> _authorRepo;

        public AuthorManager()
        {
            _authorRepo = new AuthorRepository();
        }

        public List<Author> GetAll() => _authorRepo.GetAll();
        public Author GetById(int id) => _authorRepo.GetById(id);

        public void Add(Author author)
        {
            if (string.IsNullOrWhiteSpace(author.FirstName) || string.IsNullOrWhiteSpace(author.LastName))
                throw new Exception("Müəllifin adı və soyadı boş ola bilməz.");
            _authorRepo.Add(author);
        }

        public void Update(Author author) => _authorRepo.Update(author);
        public void Delete(int id) => _authorRepo.Delete(id);
    }
}