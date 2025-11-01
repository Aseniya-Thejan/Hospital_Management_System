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
    public partial class Form43 : Form
    {
        public Form43()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void button3_Click(object sender, EventArgs e)
        {
            Form39 form = new Form39();
            form.ShowDialog();
            this.Hide();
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
            SqlCommand comm = new SqlCommand("SELECT * FROM Appointments_For_Doctors WHERE Patient_Id='" + p_Id + "'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string Date = dateTimePicker1.Value.ToString();
            string p_Id = textBox1.Text;
            SqlCommand comm = new SqlCommand("SELECT * FROM Appointments_For_Doctors WHERE Date='" + Date + "' AND Patient_Id='"+p_Id+"'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            textBox1.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string p_Id = textBox1.Text; 
            string Dr_id = textBox3.Text;
            SqlCommand comm = new SqlCommand("SELECT * FROM Appointments_For_Doctors WHERE Doctor_Id='" + Dr_id + "'AND Patient_Id='" + p_Id + "'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            dateTimePicker1.Value = DateTime.Today;
        }
    }
}
