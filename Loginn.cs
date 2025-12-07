using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Store_X_s_Sales_Management
{
    public partial class Loginn : Form
    {
        private string connectionString =
            @"Data Source=DESKTOP-IA7LIJL\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement_banhang;Integrated Security=True";
        public Loginn()
        {
            InitializeComponent();
        }

        private string HashPassword(string passwrd)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(passwrd);
                byte[] hash = sha.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2"));

                return sb.ToString();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string hashedPassword = HashPassword(password);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // ⭐ Lay role + EmployeeID
                string query = @"
                    SELECT EmployeeID, FullName, Role
                    FROM Employees
                    WHERE Username = @u AND PasswordHash = @p
                ";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", hashedPassword);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int empID = Convert.ToInt32(reader["EmployeeID"]);
                    string role = reader["Role"].ToString();
                    string name = reader["FullName"].ToString();

                    MessageBox.Show($"Log in successfully!\nHello {name} ({role})");

                    
                    Main_Screen main = new Main_Screen(role, empID);
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Incorrect username or Password!",
                                    "Login failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            }
        }
    }
}
