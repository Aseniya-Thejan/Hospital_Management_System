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
using System.Xml.Linq;

namespace FINAL_PROJECT
{
    public partial class Form42 : Form
    {
        public Form42()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void button3_Click(object sender, EventArgs e)
        {
            Form39 form = new Form39();
            form.Show();
            this.Hide();
        }

        private void Form42_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            string p_Id = textBox1.Text;
            string cmd = "SELECT * FROM Patient_Personal_Info WHERE P_Username='" + p_Id + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox2.Text = p_Name;  
            }
            con.Close();
            SqlCommand comm = new SqlCommand("SELECT * FROM Medical_Scans WHERE Patient_Id='"+p_Id+"'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            string Date=dateTimePicker1.Value.ToString();
            string p_Id = textBox1.Text;
            SqlCommand comm = new SqlCommand("SELECT * FROM Medical_Scans WHERE Appointment_Date='" + Date+ "' AND Patient_Id='"+p_Id+"'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            comboBox1.SelectedIndex = -1;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string scan;
            if (comboBox1.SelectedIndex == 0)
            {
                scan = "C T Scan";
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                scan = "MRI";
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                scan = "Ultrasound";
            }
            else if (comboBox1.SelectedIndex == 3)
            {
                scan = "PET Scan";
            }
            else if (comboBox1.SelectedIndex == 4)
            {
                scan = "Bone Scan";
            }
            else if(comboBox1.SelectedIndex == 5)
            {
                scan = "Angiography";
            }
            else
            {
                scan = comboBox1.Text;
            }
            string p_Id = textBox1.Text;
            SqlCommand comm = new SqlCommand("SELECT * FROM Medical_Scans WHERE Scan_Type='" + scan + "'AND Patient_Id='"+p_Id+"'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            dateTimePicker1.Value = DateTime.Today;

        }
    }
}
