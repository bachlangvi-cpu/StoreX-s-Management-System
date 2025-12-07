using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static Store_X_s_Sales_Management.Staff_Management;
using System.Security.Cryptography;

namespace Store_X_s_Sales_Management
{
    public partial class Staff_Management : Form
    {
        string connectionString =
            @"Data Source=DESKTOP-IA7LIJL\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement_banhang;Integrated Security=True";

        int selectedEmployeeID = -1;


        public Staff_Management()
        {

            InitializeComponent();
           
        }
        private void Quản_lý_người_dùng_Load(object sender, EventArgs e)
        {
            LoadEmployees();  // ← QUAN TRỌNG: phải chạy khi form mở
        }
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (var b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
        private void LoadEmployees()
        {
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT * FROM Employees";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvEmployees.DataSource = dt;
            }
        
        }
        private void ClearInput()
        {
            txtEmployeeName.Clear();
            txtEmployeeID.Clear();
            txtEmployeePhone.Clear();
            txtUsername.Clear();
            txtPasswordHash.Clear();
            dtpCreatedDate.Value = DateTime.Now;
            
            
            selectedEmployeeID = -1;
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.RowIndex >= 0)
            {
               // txtEmployeeID.Text = dgvEmployees.Rows[e.RowIndex].Cells["EmployeeID"].Value.ToString();
                txtUsername.Text = dgvEmployees.Rows[e.RowIndex].Cells["Username"].Value.ToString();
                txtEmployeeID.Text = dgvEmployees.Rows[e.RowIndex].Cells["EmployeeCode"].Value.ToString();
                txtEmployeeName.Text = dgvEmployees.Rows[e.RowIndex].Cells["FullName"].Value.ToString();
                txtEmployeePhone.Text = dgvEmployees.Rows[e.RowIndex].Cells["Phone"].Value.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                INSERT INTO Employees 
                (Username, PasswordHash, EmployeeCode, FullName, Phone, Role, CreatedDate)
                VALUES (@Username, @PasswordHash, @EmployeeCode, @FullName, @Phone, @Role, @CreatedDate)
            ";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(txtPasswordHash.Text));
                    cmd.Parameters.AddWithValue("@EmployeeCode", txtEmployeeID.Text);
                    cmd.Parameters.AddWithValue("@FullName", txtEmployeeName.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtEmployeePhone.Text);

                    // ROLE MẶC ĐỊNH
                    cmd.Parameters.AddWithValue("@Role", "Employee");

                    cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Them nhan vien thanh cong!");
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
           
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                UPDATE Employees 
                SET Username=@Username,
                    PasswordHash=@PasswordHash,
                    EmployeeCode=@EmployeeCode,
                    FullName=@FullName,
                    Phone=@Phone,
                    CreatedDate=@CreatedDate
                WHERE EmployeeID=@EmployeeID
            ";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    //cmd.Parameters.AddWithValue("@EmployeeID", txtEmployeeID.Text);
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(txtPasswordHash.Text));
                    cmd.Parameters.AddWithValue("@EmployeeCode", txtEmployeeID.Text);
                    cmd.Parameters.AddWithValue("@FullName", txtEmployeeName.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtEmployeePhone.Text);
                    cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Cap nhap nhan vien thanh cong!");
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui long chon nhan vien de xoa.");
                return;
            }

            int employeeID = Convert.ToInt32(
                dgvEmployees.SelectedRows[0].Cells["EmployeeID"].Value
            );

            if (MessageBox.Show("Ban co chac muon xoa?", "Xac nhan",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Employees WHERE EmployeeID=@EmployeeID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Xoa thanh cong!");
                    LoadEmployees();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error : " + ex.Message);
                }
            }
        }
    

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
            Main_Screen mainForm = new Main_Screen();
            mainForm.Show();
        }

        private void dgvEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
    
}
