using Auth.Interface;
using Auth.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Auth.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly IConfiguration _configuration;

        // Constructor - receives connection string configuration
        public UserRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool Register(User user)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using SqlConnection con = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("SP_RegisterUsers", con);   // ← Use your actual SP name

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Name", user.Name);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Password", user.Password);

            con.Open();
            int rowsAffected = cmd.ExecuteNonQuery();

            return rowsAffected > 0;
        }

        public User Login(string email, string password)
        {
            User user = null;
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using SqlConnection con = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("SP_LoginUser", con);   // ← Use your actual SP name

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", password);

            con.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                user = new User
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString(),
                    Email = reader["Email"].ToString(),
                    Password = reader["Password"].ToString(),
                    Studphno = reader["Studphno"].ToString(),
                };
            }

            return user;
        }

        public List<UserDetails> GetUserDetails(int? id)
        {
            List<UserDetails> users = new List<UserDetails>();

            string connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            using SqlConnection con =
                new SqlConnection(connectionString);

            using SqlCommand cmd =
                new SqlCommand("SP_GetUserDetails", con);

            cmd.CommandType = CommandType.StoredProcedure;

            if (id == 0 || id == null)
            {
                cmd.Parameters.AddWithValue("@Id", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Id", id);
            }

            con.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                UserDetails user = new UserDetails
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString(),
                    Email = reader["Email"].ToString(),
                    Password = reader["Password"].ToString(),
                    Phone = reader["Phone"].ToString(),
                    Address = reader["Address"].ToString(),
                    City = reader["City"].ToString(),
                    State = reader["State"].ToString(),
                    Gender = reader["Gender"].ToString(),
                    DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"])
                };

                users.Add(user);
            }

            return users;
        }
    }
}