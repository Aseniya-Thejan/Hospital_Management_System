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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace FINAL_PROJECT
{
    public partial class Form22 : Form
    {
        public Form22()
        {
            InitializeComponent();
            SqlCommand comm = new SqlCommand("SELECT * FROM Medical_Scans", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");


        private void Form22_Load(object sender, EventArgs e)
        {
          

        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            DateTime dd = dateTimePicker1.Value;
            string x = "SELECT COUNT (*) FROM Medical_Scans WHERE Appointment_Date='" + dd + "'";
            SqlCommand c = new SqlCommand(x, con);
            int count = (int)c.ExecuteScalar();
            int count1 = count + 1;
            string count2 = count1.ToString();
            string app_no = "SCN-" + count2;
            con.Close();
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
            else
            {
                scan = "Angiography";
            }
            label5.Text = "Your Appointment for " + scan + "Has Been Successfully Placed";
            con.Open();
            string p_Id = textBox1.Text;
            String Day = dateTimePicker1.Value.ToString();
            string cmd = "SELECT * FROM Patient_Personal_Info WHERE P_Username='" + p_Id + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                String mob = rdr[7].ToString();
                textBox2.Text = p_Name;
                textBox3.Text = app_no;
                textBox4.Text=mob;
            }
            con.Close();
           
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form6  form6= new Form6();
            form6.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            con.Open();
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
            else
            {
                scan = "Angiography";
            }
            string app_nn = textBox3.Text;
            string name = textBox2.Text;
            String Day = dateTimePicker1.Value.ToString();
            string p_Id=textBox1.Text;
            string mob1 = textBox4.Text;
            String cmd1 = "INSERT into Medical_Scans VALUES('" + scan + "','" + app_nn + "','" + p_Id + "','" + name + "','" + Day + "','" + mob1 + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
            SqlCommand comm = new SqlCommand("SELECT * FROM Medical_Scans", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}
