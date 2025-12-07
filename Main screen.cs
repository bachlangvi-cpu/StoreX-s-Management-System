using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Store_X_s_Sales_Management
{
    public partial class Main_Screen : Form
    {
        public Main_Screen()
        {
            InitializeComponent();
        }
        private string userRole;
        private int empID;


        public Main_Screen(string role , int id)
        {
            InitializeComponent();
            userRole = role;
            empID = id;
            ApplyRolePermissions();
        }
        private void ApplyRolePermissions()
        {
            if (userRole == "Employee")
            {
                
                btnUser.Visible = false; 
                //btnThongKe.Visible = false;         
                //btnCustomer.Visible = false;        

               
            }
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            Product_Management formSanPham = new Product_Management();
            formSanPham.Show();
            this.Hide();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            Staff_Management formQLND = new Staff_Management();
            formQLND.Show();
            this.Hide();


        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            Customer formQLKH = new Customer();
            formQLKH.Show();
            this.Hide();
        }

        private void btnInvoice_Click(object sender, EventArgs e)
        {
            Invoice formQLHĐ = new Invoice(userRole, empID);
            formQLHĐ.Show();
            this.Hide();
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            Statistical formTK = new Statistical(userRole, empID);
            formTK.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Loginn form = new Loginn();
            form.Show();
            this.Hide();
        }
    }
}
