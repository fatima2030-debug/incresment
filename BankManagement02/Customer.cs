using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace BankManagement02
{
    public partial class Customer : Form
    {
        private object con;

        public Customer()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection Con= new SqlConnection("@Data Source=DESKTOP-DASLLN7;Initial Catalog=BankDB1;Integrated Security=True;Encrypt=False");
            object value = con.Open();
            SqlCommand cnn = new SqlCommand("insert into customer values(@customer_id,@customer_name,@phone,@address)",con);
            cnn.Parameters.AddWithValue("@customerID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@customerID", int.Parse(textBox1.Text));
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
