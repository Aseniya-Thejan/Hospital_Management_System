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
    public partial class Form33 : Form
    {
        public Form33()
        {
            InitializeComponent();
            SqlCommand comm = new SqlCommand("SELECT * FROM Availability_Of_Doctors", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void button4_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form34 form14 = new Form34();
            form14.Show(); 
            this.Hide(); 
        }

        private void Form33_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string DR_id = textBox1.Text;
            SqlCommand comm = new SqlCommand("SELECT * FROM Availability_Of_Doctors WHERE DR_ID='"+DR_id+"'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            dateTimePicker1.Value= DateTime.Now;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            String Day = dateTimePicker1.Value.ToString();
            SqlCommand comm = new SqlCommand("SELECT * FROM Availability_Of_Doctors WHERE Date='" + Day + "'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            textBox1.Clear();
        }
    }
}
