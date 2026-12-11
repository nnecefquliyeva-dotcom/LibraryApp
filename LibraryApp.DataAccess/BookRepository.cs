
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class BookRepository
    {
        private string connectionString =
            ConnectionHelper.GetConnectionString();

        public List<Book> GetAll()
        {
            List<Book> books = new List<Book>();

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT
                        b.BookId,
                        b.Title,
                        b.PublishYear,
                        b.AuthorId,
                        b.Price,
                        a.FullName AS AuthorName
                    FROM Books b
                    LEFT JOIN Authors a
                    ON b.AuthorId = a.AuthorId";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Book book = new Book();

                    book.BookId =
                        Convert.ToInt32(reader["BookId"]);

                    book.Title =
                        reader["Title"].ToString();

                    book.PublishYear =
                        reader["PublishYear"] == DBNull.Value
                        ? (int?)null
                        : Convert.ToInt32(reader["PublishYear"]);

                    book.AuthorId =
                        reader["AuthorId"] == DBNull.Value
                        ? (int?)null
                        : Convert.ToInt32(reader["AuthorId"]);

                    book.Price =
                        reader["Price"] == DBNull.Value
                        ? (decimal?)null
                        : Convert.ToDecimal(reader["Price"]);

                    book.AuthorName =
                        reader["AuthorName"].ToString();

                    books.Add(book);
                }
            }

            return books;
        }
    }
}
