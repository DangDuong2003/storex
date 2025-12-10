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

namespace StoreX
{
    public partial class Form3 : Form
    {
        SqlConnection conn = new SqlConnection(@"Server=DUONG\SQLEXPRESS;Database=maw_y;Integrated Security=True");
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'maw_yDataSet3.Orders' table. You can move, or remove it, as needed.
            this.ordersTableAdapter1.Fill(this.maw_yDataSet3.Orders);
            // TODO: This line of code loads data into the 'maw_yDataSet2.Orders' table. You can move, or remove it, as needed.
            this.ordersTableAdapter.Fill(this.maw_yDataSet2.Orders);
            LoadOrders();
        }
        private void LoadOrders()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Orders", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void ADD_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Orders(CustomerID, EmployeeID, TotalAmount) VALUES(@c,@e,@t)", conn);
            cmd.Parameters.AddWithValue("@c", textBox1.Text);
            cmd.Parameters.AddWithValue("@e", textBox2.Text);
            cmd.Parameters.AddWithValue("@t", textBox3.Text);
            cmd.ExecuteNonQuery();
            conn.Close();
            LoadOrders();
        }

        private void REFRESH_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
        
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Orders", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
    
}
