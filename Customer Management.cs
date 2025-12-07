using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Store_X_s_Sales_Management
{
    public partial class Customer : Form
    {
        string connectionString =
            @"Data Source=DESKTOP-IA7LIJL\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement_banhang;Integrated Security=True";

        int selectedCustomerID = -1;
        public Customer()
        {
            InitializeComponent();
            this.Load += new EventHandler(Form_QuanLyKhachHang_Load);
            dgvCustomer.CellClick += new DataGridViewCellEventHandler(dgvCustomer_CellClick);
        }
        private void Form_QuanLyKhachHang_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        // ---------------------- LOAD Du Lieu ----------------------
        private void LoadCustomers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT CustomerID, FullName, Phone, Address, CreatedDate 
                                     FROM Customers";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvCustomer.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro data: " + ex.Message);
            }
        }

        // ---------------------- CLEAR INPUT ----------------------
        private void ClearInput()
        {
            txtCustomerName.Clear();
            txtCustomerPhone.Clear();
            txtCustomerAddress.Clear();
            dtpCreatedDate.Value = DateTime.Now;

            selectedCustomerID = -1;
        }
        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                string.IsNullOrWhiteSpace(txtCustomerPhone.Text))
            {
                MessageBox.Show("Please enter complete information!");
                return;
            }

            if (!txtCustomerPhone.Text.All(char.IsDigit) || txtCustomerPhone.Text.Length != 10)
            {
                MessageBox.Show("10-digit phone number!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    INSERT INTO Customers (FullName, Phone, Address, CreatedDate)
                    VALUES (@FullName, @Phone, @Address, @CreatedDate)
                ";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FullName", txtCustomerName.Text);
                cmd.Parameters.AddWithValue("@Phone", txtCustomerPhone.Text);
                cmd.Parameters.AddWithValue("@Address", txtCustomerAddress.Text);
                cmd.Parameters.AddWithValue("@CreatedDate", dtpCreatedDate.Value);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Added customer successfully!");

                    LoadCustomers();
                    ClearInput();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error SQL: " + ex.Message);
                }
            }
        }

        private void btnUpdateCustomer_Click(object sender, EventArgs e)
        {
            if (selectedCustomerID == -1)
            {
                MessageBox.Show("Please select the customer to be repaired!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    UPDATE Customers 
                    SET FullName=@FullName,
                        Phone=@Phone,
                        Address=@Address,
                        CreatedDate=@CreatedDate
                    WHERE CustomerID=@CustomerID
                ";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerID", selectedCustomerID);
                cmd.Parameters.AddWithValue("@FullName", txtCustomerName.Text);
                cmd.Parameters.AddWithValue("@Phone", txtCustomerPhone.Text);
                cmd.Parameters.AddWithValue("@Address", txtCustomerAddress.Text);
                cmd.Parameters.AddWithValue("@CreatedDate", dtpCreatedDate.Value);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Updated successfully!");

                    LoadCustomers();
                    ClearInput();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error SQL: " + ex.Message);
                }
            }
        }

        private void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (selectedCustomerID == -1)
            {
                MessageBox.Show("Please select a customer to delete!");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete??", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"DELETE FROM Customers WHERE CustomerID=@CustomerID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerID", selectedCustomerID);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Deleted successfully!");

                    LoadCustomers();
                    ClearInput();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error SQL: " + ex.Message);
                }
            }
        }
        private void dgvCustomer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomer.Rows[e.RowIndex];
                selectedCustomerID = Convert.ToInt32(dgvCustomer.Rows[e.RowIndex].Cells["CustomerID"].Value);

                txtCustomerName.Text = row.Cells["FullName"].Value.ToString();
                txtCustomerPhone.Text = row.Cells["Phone"].Value.ToString();
                txtCustomerAddress.Text = row   .Cells["Address"].Value.ToString();
                dtpCreatedDate.Value = Convert.ToDateTime(row.Cells["CreatedDate"].Value);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide(); 
            Main_Screen mainForm = new Main_Screen();
            mainForm.Show();
        }
    }
}
