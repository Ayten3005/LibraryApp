using LibraryApp.DataAccess;
using LibraryApp.Entities;
using System;
using System.Collections.Generic;

namespace LibraryApp.Business
{
    public class LoanManager
    {
        private readonly IBaseRepository<Loan> _loanRepo;
        private readonly IBaseRepository<Book> _bookRepo;

        public LoanManager()
        {
            _loanRepo = new LoanRepository();
            _bookRepo = new BookRepository();
        }

        public List<Loan> GetAll() => _loanRepo.GetAll();
        public Loan GetById(int id) => _loanRepo.GetById(id);

        public void LendBook(Loan loan)
        {
            var book = _bookRepo.GetById(loan.BookId);
            if (book == null)
                throw new Exception("Kitab tapılmadı.");
            if (!book.IsAvailable)
                throw new Exception("Bu kitab hal-hazırda başqa üzvdədir (icarədədir).");

            loan.LoanDate = DateTime.Now;
            loan.ReturnDate = null;
            _loanRepo.Add(loan);
            book.IsAvailable = false;
            _bookRepo.Update(book);
        }

        public void ReturnBook(int loanId)
        {
            var loan = _loanRepo.GetById(loanId);
            if (loan == null || loan.ReturnDate != null)
                throw new Exception("Yanlış icarə qeydi və ya kitab artıq qaytarılıb.");

            loan.ReturnDate = DateTime.Now;
            _loanRepo.Update(loan);
            var book = _bookRepo.GetById(loan.BookId);
            if (book != null)
            {
                book.IsAvailable = true;
                _bookRepo.Update(book);
            }
        }

        public void Delete(int id) => _loanRepo.Delete(id);
    }
}