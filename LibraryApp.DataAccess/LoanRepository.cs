using LibraryApp.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace LibraryApp.DataAccess
{
    public class LoanRepository : IBaseRepository<Loan>
    {
        public List<Loan> GetAll()
        {
            var list = new List<Loan>();
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Loans", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Loan
                    {
                        Id = (int)reader["Id"],
                        BookId = (int)reader["BookId"],
                        MemberId = (int)reader["MemberId"],
                        LoanDate = (DateTime)reader["LoanDate"],
                        ReturnDate = reader["ReturnDate"] == DBNull.Value ? null : (DateTime?)reader["ReturnDate"]
                    });
                }
            }
            return list;
        }

        public Loan GetById(int id)
        {
            Loan loan = null;
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Loans WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    loan = new Loan
                    {
                        Id = (int)reader["Id"],
                        BookId = (int)reader["BookId"],
                        MemberId = (int)reader["MemberId"],
                        LoanDate = (DateTime)reader["LoanDate"],
                        ReturnDate = reader["ReturnDate"] == DBNull.Value ? null : (DateTime?)reader["ReturnDate"]
                    };
                }
            }
            return loan;
        }

        public void Add(Loan entity)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Loans (BookId, MemberId, LoanDate, ReturnDate) VALUES (@BookId, @MemberId, @LoanDate, @ReturnDate)", conn);
                cmd.Parameters.AddWithValue("@BookId", entity.BookId);
                cmd.Parameters.AddWithValue("@MemberId", entity.MemberId);
                cmd.Parameters.AddWithValue("@LoanDate", entity.LoanDate == default ? DateTime.Now : entity.LoanDate);
                cmd.Parameters.AddWithValue("@ReturnDate", (object)entity.ReturnDate ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Loan entity)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Loans SET BookId = @BookId, MemberId = @MemberId, LoanDate = @LoanDate, ReturnDate = @ReturnDate WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", entity.Id);
                cmd.Parameters.AddWithValue("@BookId", entity.BookId);
                cmd.Parameters.AddWithValue("@MemberId", entity.MemberId);
                cmd.Parameters.AddWithValue("@LoanDate", entity.LoanDate);
                cmd.Parameters.AddWithValue("@ReturnDate", (object)entity.ReturnDate ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Loans WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}