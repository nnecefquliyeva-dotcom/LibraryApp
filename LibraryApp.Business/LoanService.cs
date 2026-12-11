
using System;
using System.Collections.Generic;
using LibraryApp.Entities;
using LibraryApp.DataAccess;

namespace LibraryApp.Business
{
    public class LoanService
    {
        private BookRepository bookRepository;
        private MemberRepository memberRepository;
        private LoanRepository loanRepository;

        public LoanService()
        {
            bookRepository = new BookRepository();
            memberRepository = new MemberRepository();
            loanRepository = new LoanRepository();
        }

       
        public List<Book> GetBooks()
        {
            return bookRepository.GetAll();
        }

        public List<Member> GetMembers()
        {
            return memberRepository.GetAll();
        }

        public List<Loan> GetLoans()
        {
            return loanRepository.GetAll();
        }

        public void BorrowBook(int bookId, int memberId)
        {
            if (loanRepository.IsBookBorrowed(bookId))
            {
                throw new Exception(
                    "Bu kitab artıq icarəyə verilib!");
            }

         
            int activeCount =
                loanRepository.GetActiveLoanCount(memberId);

            if (activeCount >= 3)
            {
                throw new Exception(
                    "Bir üzv eyni anda maksimum 3 kitab götürə bilər!");
            }

        
            loanRepository.Add(bookId, memberId);
        }

        
        public void ReturnBook(int loanId)
        {
            loanRepository.ReturnBook(loanId);
        }
    }
}
