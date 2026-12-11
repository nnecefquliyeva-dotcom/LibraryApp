using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class MemberRepository
    {
        private string connectionString =
            ConnectionHelper.GetConnectionString();

        public List<Member> GetAll()
        {
            List<Member> members = new List<Member>();

            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT MemberId, FullName, Email
                    FROM Members";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Member member = new Member();

                    member.MemberId =
                        (int)reader["MemberId"];

                    member.FullName =
                        reader["FullName"].ToString();

                    member.Email =
                        reader["Email"].ToString();

                    members.Add(member);
                }
            }

            return members;
        }
    }
}