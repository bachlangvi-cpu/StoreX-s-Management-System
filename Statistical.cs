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

namespace Store_X_s_Sales_Management
{
    public partial class Statistical : Form
    {
        private string connectionString =
            @"Data Source=DESKTOP-IA7LIJL\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement_banhang;Integrated Security=True";

        private string userRole;
        private int employeeID;
        public Statistical(string role, int empID)
        {
            InitializeComponent();
            userRole = role;
            employeeID = empID;

            LoadStatistics();

        }
        private void LoadStatistics()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "";

                    // Admin xem tất cả
                    if (userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        query = @"
                            SELECT 
                                SI.InvoiceID,
                                C.FullName AS Customer,
                                E.FullName AS Employee,
                                SI.TotalAmount,
                                SI.InvoiceDate
                            FROM SalesInvoices SI
                            LEFT JOIN Customers C ON SI.CustomerID = C.CustomerID
                            LEFT JOIN Employees E ON SI.EmployeeID = E.EmployeeID
                            ORDER BY SI.InvoiceDate DESC";
                    }
                    else
                    {
                        // Employee chỉ xem hóa đơn của họ
                        query = @"
                            SELECT 
                                SI.InvoiceID,
                                C.FullName AS Customer,
                                E.FullName AS Employee,
                                SI.TotalAmount,
                                SI.InvoiceDate
                            FROM SalesInvoices SI
                            LEFT JOIN Customers C ON SI.CustomerID = C.CustomerID
                            LEFT JOIN Employees E ON SI.EmployeeID = E.EmployeeID
                            WHERE SI.EmployeeID = @EmpID
                            ORDER BY SI.InvoiceDate DESC";
                    }

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);

                    if (!userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                        da.SelectCommand.Parameters.AddWithValue("@EmpID", employeeID);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvKhachHang.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error load thong ke: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnThongKeNhanVien__Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query;

                if (userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    query = @"
                        SELECT 
                            E.FullName AS NhanVien,
                            SUM(SI.TotalAmount) AS DoanhSo
                        FROM SalesInvoices SI
                        JOIN Employees E ON SI.EmployeeID = E.EmployeeID
                        WHERE SI.InvoiceDate BETWEEN @From AND @To
                        GROUP BY E.FullName";
                }
                else
                {
                    query = @"
                        SELECT 
                            E.FullName AS NhanVien,
                            SUM(SI.TotalAmount) AS DoanhSo
                        FROM SalesInvoices SI
                        JOIN Employees E ON SI.EmployeeID = E.EmployeeID
                        WHERE SI.EmployeeID = @EmpID
                        AND SI.InvoiceDate BETWEEN @From AND @To
                        GROUP BY E.FullName";
                }

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@From", dtpFrom.Value.Date);
                cmd.Parameters.AddWithValue("@To", dtpTo.Value.Date.AddDays(1).AddSeconds(-1));

                if (!userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    cmd.Parameters.AddWithValue("@EmpID", employeeID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvNhanVien.DataSource = dt;
            }
        }

        private void btnThongKeKhachHang_Click(object sender, EventArgs e)
        {
            if (!userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("You do not have permission to view customer statistics.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT 
                        C.FullName AS KhachHang,
                        SUM(SI.TotalAmount) AS TongTien
                    FROM SalesInvoices SI
                    JOIN Customers C ON SI.CustomerID = C.CustomerID
                    WHERE SI.InvoiceDate BETWEEN @From AND @To
                    GROUP BY C.FullName
                    ORDER BY TongTien DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@From", dtpFrom.Value.Date);
                cmd.Parameters.AddWithValue("@To", dtpTo.Value.Date.AddDays(1).AddSeconds(-1));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvKhachHang.DataSource = dt;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            
            Main_Screen f = new Main_Screen(userRole, employeeID);
            f.Show();
            this.Hide();
        
    }
    }
}
