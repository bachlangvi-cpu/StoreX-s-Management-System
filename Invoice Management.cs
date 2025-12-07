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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using static Store_X_s_Sales_Management.Product_Management;
using static Store_X_s_Sales_Management.Customer;
using static Store_X_s_Sales_Management.Staff_Management;

namespace Store_X_s_Sales_Management
{
    public partial class Invoice : Form
    {
        public static string connectionString =
                @"Data Source=DESKTOP-IA7LIJL\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement_banhang;Integrated Security=True";

        DataTable cart = new DataTable();
        private string userRole;
        private int empID;                  
        private int selectedCustomerID;     
        private decimal currentTotal = 0m; 

       

        public Invoice(string role, int id)
        {
            InitializeComponent();
            userRole = role;
            empID = id;
            SetupCartTable();
            LoadEmployees();
            LoadCustomers();
            LoadProducts();
        }
        private void SetupCartTable()
        {
            cart.Columns.Add("ProductID", typeof(int));
            cart.Columns.Add("ProductName", typeof(string));
            cart.Columns.Add("Price", typeof(decimal));
            cart.Columns.Add("Quantity", typeof(int));
            cart.Columns.Add("Subtotal", typeof(decimal));

            dgvInvoice.DataSource = cart;
            //dgvInvoice.AutoGenerateColumns = true;

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
        // 1. LOAD EMPLOYEES 
        // ============================================================
        private void LoadEmployees()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT EmployeeID, FullName FROM Employees";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboEmployee.DataSource = dt;
                cboEmployee.DisplayMember = "FullName";
                cboEmployee.ValueMember = "EmployeeID";

                
                if (empID > 0)
                {
                    try { cboEmployee.SelectedValue = empID; }
                    catch { }
                }
            }
        }

        // 2. LOAD CUSTOMERS 
        // ============================================================
        private void LoadCustomers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT CustomerID, FullName FROM Customers", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboCustomer.DataSource = dt;
                cboCustomer.DisplayMember = "FullName";
                cboCustomer.ValueMember = "CustomerID";

                cboCustomer.SelectedIndexChanged += (s, e) =>
                {
                    if (cboCustomer.SelectedValue != null)
                        selectedCustomerID = Convert.ToInt32(cboCustomer.SelectedValue);
                };
            }
        }


        // 3. LOAD PRODUCTS 
        // ============================================================
        private void LoadProducts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT ProductID, ProductName, SellingPrice FROM Products", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboProduct.DataSource = dt;
                cboProduct.DisplayMember = "ProductName";
                cboProduct.ValueMember = "ProductID";
            }
        }
        
        private void cboProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ProductID, ProductName, SellingPrice FROM Products";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cboProduct.DataSource = dt;
                cboProduct.DisplayMember = "ProductName"; // sau này có thể format thêm
                cboProduct.ValueMember = "ProductID";
            }
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            Customer f = new Customer();
            f.Show();
            this.Hide();
        }

        // 4. add products in invoice
        // ============================================================
        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (cboProduct.SelectedValue == null)
            {
                MessageBox.Show("Chua chon san pham!");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("So luong khong hop le!");
                return;
            }

            DataRowView row = cboProduct.SelectedItem as DataRowView;

            int id = Convert.ToInt32(row["ProductID"]);
            string name = row["ProductName"].ToString();
            decimal price = Convert.ToDecimal(row["SellingPrice"]);
            decimal subtotal = price * qty;

            DataRow exist = cart.Rows.Cast<DataRow>()
                .FirstOrDefault(r => Convert.ToInt32(r["ProductID"]) == id);

            if (exist != null)
            {
                int newQty = Convert.ToInt32(exist["Quantity"]) + qty;
                exist["Quantity"] = newQty;
                exist["Subtotal"] = newQty * price;
            }
            else
            {
                cart.Rows.Add(id, name, price, qty, subtotal);
            }

            UpdateTotal();
        }
        // 6) UPDATE TOTAL PRICE
        // -----------------------------
        private void UpdateTotal()
        {
            currentTotal = 0;
            foreach (DataRow r in cart.Rows)
            {
                currentTotal += Convert.ToDecimal(r["Subtotal"]);
            }


            
            lblTotall.Text = currentTotal.ToString("N0") + " ₫";
        }
        //private void CalculateTotal()
        //{
        //    decimal sum = 0;
        //    foreach (DataRow row in cart.Rows)
        //    {
        //        sum += Convert.ToDecimal(row["Total"]);
        //    }

        //    lblTotall.Text = "Total: " + sum.ToString("N0") + " VND";
        //}
        //private void UpdateTotal()
        //{
        //    decimal total = cart.Sum(x => x.Total);
        //    lblTotall.Text = total.ToString("N0") + " VNĐ";
        //}

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (cart.Rows.Count == 0)
            {
                MessageBox.Show("Chua co san pham trong hoa don!");
                return;
            }

            if (selectedCustomerID <= 0)
            {
                MessageBox.Show("Chua co khach hang!");
                return;
            }

            
            int usedEmployeeID = Convert.ToInt32(cboEmployee.SelectedValue);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // INSERT INVOICE
                    string insertInvoice = @"
                        INSERT INTO SalesInvoices (CustomerID, EmployeeID, InvoiceDate, TotalAmount, Status)
                        VALUES (@cus, @emp, GETDATE(), @total, N'Paid');
                        SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdInv = new SqlCommand(insertInvoice, conn, tran);
                    cmdInv.Parameters.AddWithValue("@cus", selectedCustomerID);
                    cmdInv.Parameters.AddWithValue("@emp", usedEmployeeID);
                    cmdInv.Parameters.AddWithValue("@total", currentTotal);

                    int invoiceID = Convert.ToInt32(cmdInv.ExecuteScalar());

                    // INSERT DETAILS
                    foreach (DataRow r in cart.Rows)
                    {
                        string insertDetail = @"
                            INSERT INTO SalesInvoiceDetails (InvoiceID, ProductID, Quantity, UnitPrice, TotalPrice)
                            VALUES (@inv, @pro, @qty, @price, @totalPrice);";

                        SqlCommand cmdDet = new SqlCommand(insertDetail, conn, tran);
                        cmdDet.Parameters.AddWithValue("@inv", invoiceID);
                        cmdDet.Parameters.AddWithValue("@pro", Convert.ToInt32(r["ProductID"]));
                        cmdDet.Parameters.AddWithValue("@qty", Convert.ToInt32(r["Quantity"]));
                        cmdDet.Parameters.AddWithValue("@price", Convert.ToDecimal(r["Price"]));
                        cmdDet.Parameters.AddWithValue("@totalPrice", Convert.ToDecimal(r["Subtotal"]));
                        cmdDet.ExecuteNonQuery();
                    }

                    tran.Commit();
                    MessageBox.Show("Thanh toan thanh cong!");

                    cart.Clear();
                    UpdateTotal();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Loi khi luu hoa don: " + ex.Message);
                }
            }
        }
        

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide(); // ẩn form hiện tại
            Main_Screen mainForm = new Main_Screen();
            mainForm.Show();
        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cboCustomer.SelectedItem == null) return;
            //DataRowView drv = cboCustomer.SelectedItem as DataRowView;
            //if (drv != null)
            //{
            //    selectedCustomerID = Convert.ToInt32(drv["CustomerID"]);
            //}
        }

        private void cboProduct_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            //if (cboProduct.SelectedItem == null) return;
            //DataRowView drv = cboProduct.SelectedItem as DataRowView;
            //if (drv != null)
            //{
            //    decimal price = 0m;
            //    decimal.TryParse(drv["SellingPrice"].ToString(), out price);
            //    // nếu bạn có textbox txtPrice: txtPrice.Text = price.ToString("F2");
            //    // hoặc hiển thị ở label
            //}
        }
    }
}
