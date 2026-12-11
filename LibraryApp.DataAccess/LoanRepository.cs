using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class LoanRepository
    {
        private string connectionString =
            ConnectionHelper.GetConnectionString();

        public int GetActiveLoanCount(int memberId)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT COUNT(*)
                    FROM Loans
                    WHERE MemberId = @MemberId
                    AND ReturnDate IS NULL";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@MemberId", memberId);

                con.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

       
        public bool IsBookBorrowed(int bookId)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT COUNT(*)
                    FROM Loans
                    WHERE BookId = @BookId
                    AND ReturnDate IS NULL";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@BookId", bookId);

                con.Open();

                int count = Convert.ToInt32(
                    cmd.ExecuteScalar());

                return count > 0;
            }
        }

        public void Add(int bookId, int memberId)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO Loans
                    (BookId, MemberId, LoanDate, ReturnDate)
                    VALUES
                    (@BookId, @MemberId, GETDATE(), NULL)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@BookId", bookId);

                cmd.Parameters.AddWithValue(
                    "@MemberId", memberId);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

  
        public void ReturnBook(int loanId)
        {
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE Loans
                    SET ReturnDate = GETDATE()
                    WHERE LoanId = @LoanId
                    AND ReturnDate IS NULL";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@LoanId", loanId);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public List<Loan> GetAll()
        {
            List<Loan> loans = new List<Loan>();

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        l.LoanId,
                        l.BookId,
                        l.MemberId,
                        l.LoanDate,
                        l.ReturnDate,
                        b.Title AS BookTitle,
                        m.FullName AS MemberName
                    FROM Loans l
                    LEFT JOIN Books b
                        ON l.BookId = b.BookId
                    LEFT JOIN Members m
                        ON l.MemberId = m.MemberId";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Loan loan = new Loan();

                    loan.LoanId = (int)reader["LoanId"];

                    loan.BookId =
                        reader["BookId"] == DBNull.Value
                        ? (int?)null
                        : (int)reader["BookId"];

                    loan.MemberId =
                        reader["MemberId"] == DBNull.Value
                        ? (int?)null
                        : (int)reader["MemberId"];

                    loan.LoanDate =
                        reader["LoanDate"] == DBNull.Value
                        ? (DateTime?)null
                        : (DateTime)reader["LoanDate"];

                    loan.ReturnDate =
                        reader["ReturnDate"] == DBNull.Value
                        ? (DateTime?)null
                        : (DateTime)reader["ReturnDate"];

                    loan.BookTitle =
                        reader["BookTitle"].ToString();

                    loan.MemberName =
                        reader["MemberName"].ToString();

                    loans.Add(loan);
                }
            }

            return loans;
        }
    }
}