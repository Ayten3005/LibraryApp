using LibraryApp.Entities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace LibraryApp.DataAccess
{
    public class MemberRepository : IBaseRepository<Member>
    {
        public List<Member> GetAll()
        {
            var list = new List<Member>();
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Members", conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Member
                    {
                        Id = (int)reader["Id"],
                        FullName = reader["FullName"].ToString(),
                        Email = reader["Email"].ToString(),
                        Phone = reader["Phone"].ToString(),
                        RegistrationDate = (DateTime)reader["RegistrationDate"]
                    });
                }
            }
            return list;
        }

        public Member GetById(int id)
        {
            Member member = null;
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Members WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    member = new Member
                    {
                        Id = (int)reader["Id"],
                        FullName = reader["FullName"].ToString(),
                        Email = reader["Email"].ToString(),
                        Phone = reader["Phone"].ToString(),
                        RegistrationDate = (DateTime)reader["RegistrationDate"]
                    };
                }
            }
            return member;
        }

        public void Add(Member entity)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Members (FullName, Email, Phone, RegistrationDate) VALUES (@FullName, @Email, @Phone, @RegistrationDate)", conn);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                cmd.Parameters.AddWithValue("@Email", entity.Email);
                cmd.Parameters.AddWithValue("@Phone", entity.Phone);
                cmd.Parameters.AddWithValue("@RegistrationDate", entity.RegistrationDate == default ? DateTime.Now : entity.RegistrationDate);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Member entity)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("UPDATE Members SET FullName = @FullName, Email = @Email, Phone = @Phone WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", entity.Id);
                cmd.Parameters.AddWithValue("@FullName", entity.FullName);
                cmd.Parameters.AddWithValue("@Email", entity.Email);
                cmd.Parameters.AddWithValue("@Phone", entity.Phone);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Members WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}