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

namespace FINAL_PROJECT
{
    public partial class Form18 : Form
    {
        public Form18()
        {
            InitializeComponent();
            SqlCommand comm = new SqlCommand("SELECT * FROM Nurses_Personal_Info", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void button4_Click(object sender, EventArgs e)
        {
            Form6 form6= new Form6();
            form6.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string uname = textBox1.Text;
            SqlCommand comm = new SqlCommand("SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + uname + "'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            textBox2.Clear();
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            string NIC = textBox2.Text;
            SqlCommand comm = new SqlCommand("SELECT * FROM Nurses_Personal_Info WHERE NIC='" + NIC + "'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            textBox1.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form19 form19 = new Form19();
            form19.Show();
            this.Hide();
        }
    }
}
