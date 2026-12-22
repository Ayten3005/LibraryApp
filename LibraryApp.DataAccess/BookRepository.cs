using LibraryApp.Entities;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace LibraryApp.DataAccess
{
    public class BookRepository : IBaseRepository<Book>
    {
        public List<Book> GetAll()
        {
            var list = new List<Book>();
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Books", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Book
                    {
                        Id = (int)reader["Id"],
                        Title = reader["Title"].ToString(),
                        AuthorId = (int)reader["AuthorId"],
                        PublishYear = (int)reader["PublishYear"],
                        PageCount = (int)reader["PageCount"],
                        IsAvailable = (bool)reader["IsAvailable"]
                    });
                }
            }
            return list;
        }

        public Book GetById(int id)
        {
            Book book = null;
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Books WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    book = new Book
                    {
                        Id = (int)reader["Id"],
                        Title = reader["Title"].ToString(),
                        AuthorId = (int)reader["AuthorId"],
                        PublishYear = (int)reader["PublishYear"],
                        PageCount = (int)reader["PageCount"],
                        IsAvailable = (bool)reader["IsAvailable"]
                    };
                }
            }
            return book;
        }

        public void Add(Book entity)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Books (Title, AuthorId, PublishYear, PageCount, IsAvailable) VALUES (@Title, @AuthorId, @PublishYear, @PageCount, @IsAvailable)", conn);
                cmd.Parameters.AddWithValue("@Title", entity.Title);
                cmd.Parameters.AddWithValue("@AuthorId", entity.AuthorId);
                cmd.Parameters.AddWithValue("@PublishYear", entity.PublishYear);
                cmd.Parameters.AddWithValue("@PageCount", entity.PageCount);
                cmd.Parameters.AddWithValue("@IsAvailable", entity.IsAvailable);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Book entity)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Books SET Title = @Title, AuthorId = @AuthorId, PublishYear = @PublishYear, PageCount = @PageCount, IsAvailable = @IsAvailable WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", entity.Id);
                cmd.Parameters.AddWithValue("@Title", entity.Title);
                cmd.Parameters.AddWithValue("@AuthorId", entity.AuthorId);
                cmd.Parameters.AddWithValue("@PublishYear", entity.PublishYear);
                cmd.Parameters.AddWithValue("@PageCount", entity.PageCount);
                cmd.Parameters.AddWithValue("@IsAvailable", entity.IsAvailable);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Books WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}