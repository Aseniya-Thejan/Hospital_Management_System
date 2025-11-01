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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FINAL_PROJECT
{
    public partial class Form37 : Form
    {
        public Form37()
        {
            InitializeComponent();
            SqlCommand comm = new SqlCommand("SELECT * FROM Nurses_For_Wards ", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;

        }
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void Form37_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form35 form = new Form35();
            form.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string dateq = dateTimePicker1.Value.ToString();
            SqlCommand comm = new SqlCommand("SELECT * FROM Nurses_For_Wards WHERE Date='" + dateq + "'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            textBox1.Clear();
            textBox2.Clear();
            //dateTimePicker1.Value = DateTime.Now;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string www = textBox1.Text;
            SqlCommand comm = new SqlCommand("SELECT * FROM Nurses_For_Wards WHERE Ward='" + www + "'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            textBox2.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string www = textBox2.Text;
            SqlCommand comm = new SqlCommand("SELECT * FROM Nurses_For_Wards WHERE NUR_1='" + www + "' OR NUR_2='" + www + "'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            textBox1.Clear();
        }
    }
}
