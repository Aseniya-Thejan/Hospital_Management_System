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
    public partial class Form14 : Form
    {
        public Form14()
        {
            InitializeComponent();
            SqlCommand comm = new SqlCommand("SELECT * FROM Doctor_Personal_Info", con);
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
            string uname = textBox1.Text;
            SqlCommand comm = new SqlCommand("SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + uname + "'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            comboBox1.SelectedIndex=-1;
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            string Special;
             if (comboBox1.SelectedIndex == 0)
            {
                Special = "Anesthesiologist";
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                Special = "Cardiologist";
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                Special = "Dermotologist";
            }
            else if (comboBox1.SelectedIndex == 3)
            {
                Special = "Neurologist";
            }
            else if (comboBox1.SelectedIndex == 4)
            {
                Special = "Otolaryngologist";
            }
            else if (comboBox1.SelectedIndex == 5)
            {
                Special = "Pathologist";
            }
            else if (comboBox1.SelectedIndex == 6)
            {
                Special = "Emegency Medicine";
            }
            else if (comboBox1.SelectedIndex == 7)
            {
                Special = "Famili Medicine";
            }
            else if (comboBox1.SelectedIndex == 8)
            {
                Special = "General Surgery";
            }
            else if (comboBox1.SelectedIndex == 9)

            {
                Special = "Hospital Medicine";
            }
            else
            {
                Special = comboBox1.Text;
            }
            SqlCommand comm = new SqlCommand("SELECT * FROM Doctor_Personal_Info WHERE Specialized='" + Special + "'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            textBox1.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form16 form16 =new Form16();
            form16.Show();
            this.Hide();
        }

        private void Form14_Load(object sender, EventArgs e)
        {

        }
    }
}
