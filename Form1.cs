using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Data.SqlClient;
using System.Xml.Linq;


namespace Store_X_s_Sales_Management
{
    public partial class Product_Management : Form
    {
        private int expiryClickCount = 0;

        SqlConnection conn = new SqlConnection(
            @"Data Source=DESKTOP-IA7LIJL\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement_banhang;Integrated Security=True");
        public Product_Management()
        {
            InitializeComponent();
            LoadProducts();
            
        }


        private void LoadProducts()
        {
            string query = "SELECT * FROM Products ORDER BY ProductID DESC";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvProducts.DataSource = dt;
               


            UpdateStatistics();
        }
        private void HighlightExpiryDates()
        {
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.Cells["ExpiryDate"].Value == DBNull.Value || row.Cells["ExpiryDate"].Value == null)
                    continue;

                DateTime expiry = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);
                int daysLeft = (expiry - DateTime.Now).Days;

                if (daysLeft < 0)
                {
                    // het date
                    row.DefaultCellStyle.BackColor = Color.Red;
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
                else if (daysLeft <= 7)
                {
                    // date (≤7 ngày)
                    row.DefaultCellStyle.BackColor = Color.Yellow;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
                else if (daysLeft > 20)
                {
                    //  date(>20 ngày)
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }

        // CLEAR FORM
        // =============================
        private void ClearForm()
        {
            txtProductID.Clear();
            txtProductName.Clear();
            txtCostPrice.Clear();
            txtSellingPrice.Clear();
            txtCurrentStock.Clear();
            txtMinimumStock.Clear();
            dtpExpiryDate.Value = DateTime.Now;
        }
        private bool ValidateInputs()
        {
            if (txtProductName.Text.Trim() == "")
            {
                MessageBox.Show("Product name is required!");
                return false;
            }
            if (!decimal.TryParse(txtCostPrice.Text, out _))
            {
                MessageBox.Show("Cost price invalid!");
                return false;
            }
            if (!decimal.TryParse(txtSellingPrice.Text, out _))
            {
                MessageBox.Show("Selling price invalid!");
                return false;
            }
            if (!int.TryParse(txtCurrentStock.Text, out _))
            {
                MessageBox.Show("Stock invalid!");
                return false;
            }
            if (!int.TryParse(txtMinimumStock.Text, out _))
            {
                MessageBox.Show("Minimum stock invalid!");
                return false;
            }
            return true;
        }


        // ADD PRODUCT
        private void btnAdd_Click(object sender, EventArgs e)
        {
          if (!ValidateInputs()) return;

            string query = @"INSERT INTO Products
        (ProductName, PurchasePrice, SellingPrice, CurrentStock, ExpiryDate, MinimumStock)
        VALUES (@n, @p, @s, @c, @e, @m)";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@n", txtProductName.Text);
            cmd.Parameters.AddWithValue("@p", decimal.Parse(txtCostPrice.Text));
            cmd.Parameters.AddWithValue("@s", decimal.Parse(txtSellingPrice.Text));
            cmd.Parameters.AddWithValue("@c", int.Parse(txtCurrentStock.Text));
            cmd.Parameters.AddWithValue("@e", dtpExpiryDate.Value);
            cmd.Parameters.AddWithValue("@m", int.Parse(txtMinimumStock.Text));

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            LoadProducts();
            ClearForm();

            MessageBox.Show("Product added!");
        }
                  
        private void UpdateStatistics()
        {

            DataTable dt = dgvProducts.DataSource as DataTable;
            if (dt == null) return;

            int totalProducts = dt.Rows.Count;
            int expired = 0;
            int expSoon = 0;
            decimal totalProfit = 0;

            foreach (DataRow row in dt.Rows)
            {
                decimal cost = Convert.ToDecimal(row["PurchasePrice"]);
                decimal sell = Convert.ToDecimal(row["SellingPrice"]);
                int qty = Convert.ToInt32(row["CurrentStock"]);

                totalProfit += (sell - cost) * qty;

                DateTime exp = Convert.ToDateTime(row["ExpiryDate"]);
                if (exp < DateTime.Now)
                    expired++;
                else if ((exp - DateTime.Now).TotalDays <= 30)
                    expSoon++;
            }

            lblTotalProducts.Text = "Total Products: " + totalProducts;
            lblExpiringSoon.Text = "Expiring Soon: " + expSoon;
            lblExpired.Text = "Expired: " + expired;
            lblTotalProfit.Text = "Total Profit: " + totalProfit;
        
        }
        



        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (txtProductID.Text == "")
            {
                MessageBox.Show("Select a product first!");
                return;
            }

            if (!ValidateInputs()) return;

            string query = @"UPDATE Products SET 
           ProductName=@n, PurchasePrice=@p, SellingPrice=@s,
           CurrentStock=@c, ExpiryDate=@e, MinimumStock=@m
           WHERE ProductID=@id";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@id", txtProductID.Text);
            cmd.Parameters.AddWithValue("@n", txtProductName.Text);
            cmd.Parameters.AddWithValue("@p", decimal.Parse(txtCostPrice.Text));
            cmd.Parameters.AddWithValue("@s", decimal.Parse(txtSellingPrice.Text));
            cmd.Parameters.AddWithValue("@c", int.Parse(txtCurrentStock.Text));
            cmd.Parameters.AddWithValue("@e", dtpExpiryDate.Value);
            cmd.Parameters.AddWithValue("@m", int.Parse(txtMinimumStock.Text));

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            

            LoadProducts();
            MessageBox.Show("Updated!");
        }

        // DELETE PRODUCT
        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (txtProductID.Text == "")
            {
                MessageBox.Show("Select a product to delete!");
                return;
            }

            string query = "DELETE FROM Products WHERE ProductID=@id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", txtProductID.Text);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            

            LoadProducts();
            ClearForm();

            MessageBox.Show("Deleted!");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           

            if (e.RowIndex < 0) return;

            txtProductID.Text = dgvProducts.Rows[e.RowIndex].Cells["ProductID"].Value.ToString();
            txtProductName.Text = dgvProducts.Rows[e.RowIndex].Cells["ProductName"].Value.ToString();
            txtCostPrice.Text = dgvProducts.Rows[e.RowIndex].Cells["PurchasePrice"].Value.ToString();
            txtSellingPrice.Text = dgvProducts.Rows[e.RowIndex].Cells["SellingPrice"].Value.ToString();
            txtCurrentStock.Text = dgvProducts.Rows[e.RowIndex].Cells["CurrentStock"].Value.ToString();
            txtMinimumStock.Text = dgvProducts.Rows[e.RowIndex].Cells["MinimumStock"].Value.ToString();
            dtpExpiryDate.Value = Convert.ToDateTime(dgvProducts.Rows[e.RowIndex].Cells["ExpiryDate"].Value);
        }

        private void btnCalculateProfit_Click(object sender, EventArgs e)
        {
            UpdateStatistics();

            MessageBox.Show("Profit calculated!");
        }

        private void btnCheckExpiry_Click(object sender, EventArgs e)
        {
            expiryClickCount++;

            if (expiryClickCount == 1)
            {
                //  one: to mau
                HighlightExpiryDates();
            }
            else if (expiryClickCount == 3)
            {
                ResetRowColors();
                MessageBox.Show("Expiry checked!");


                expiryClickCount = 0; // Reset vong lap
            }
            UpdateStatistics();

        }
        private void ResetRowColors()
        {
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        private void lblSearch_Click(object sender, EventArgs e)
        {

        }


        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            string query = @"SELECT * FROM Products 
                     WHERE ProductName LIKE @kw 
                     OR ProductID LIKE @kw";

            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvProducts.DataSource = dt;
        }


        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide(); 
            Main_Screen mainForm = new Main_Screen();
            mainForm.Show();
        }
    }
}


