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
    public partial class Form41 : Form
    {
        public Form41()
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

        private void button1_Click(object sender, EventArgs e)
        {
            string Dr_id = textBox6.Text;
            con.Open();
            string cmd = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + Dr_id + "'";
            SqlCommand c = new SqlCommand(cmd, con);
            SqlDataReader rdr = c.ExecuteReader();
            while (rdr.Read())
            {
                string N_Name = rdr[2].ToString();
                textBox2.Text = N_Name;
            }
            con.Close();
            string P_id = textBox1.Text;
            SqlCommand comm = new SqlCommand("SELECT * FROM Appointments_For_Doctors WHERE Patient_Id='"+P_id+"'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Open();
            string cmd1 = "SELECT * FROM Patient_Personal_Info WHERE P_Username='" + P_id + "'";
            SqlCommand c1 = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c1.ExecuteReader();
            while (rdr1.Read())
            {
                string N_Name = rdr1[2].ToString();
                string mob = rdr1[7].ToString();
                textBox5.Text = N_Name;
                textBox4.Text = mob;
            }
            con.Close();

            con.Open();

            string DAyy = dateTimePicker1.Value.ToString();
            string x1 = "SELECT COUNT (*) FROM Availability_Of_Doctors WHERE Dr_ID='" + Dr_id + "' AND Date='" + DAyy + "'";
            SqlCommand c3 = new SqlCommand(x1, con);
            int count = (int)c3.ExecuteScalar();
            con.Close();
            if (count >= 1)
            {
                con.Open();
                string dd = dateTimePicker1.Value.ToString();
                string x = "SELECT COUNT (*) FROM Appointments_For_Doctors WHERE Date='" + dd + "' AND Doctor_Id='" + Dr_id + "'";
                SqlCommand c4 = new SqlCommand(x, con);
                int count2 = (int)c4.ExecuteScalar();
                int count3 = count2 + 1;
                string count4 = count3.ToString();
                string app_no = "APT-" + count4;
                textBox3.Text = app_no;
                con.Close();
            }
            else
            {
                MessageBox.Show("You Cant See Your Docter This Day.Please Try Another Date");
                textBox1.Clear();
                textBox6.Clear();
                textBox5.Clear();
                textBox4.Clear();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            con.Open();
            string app_n = textBox3.Text;
            string dateq = dateTimePicker1.Value.ToString();
            string p_n = textBox5.Text;
            string p_id = textBox1.Text;
            string d_n = textBox2.Text;
            string d_id = textBox6.Text;
            string cmd = "INSERT INTO Appointments_For_Doctors VALUES ('" + app_n + "','" + dateq + "','" + p_n + "','" + p_id + "','" + d_n + "','" + d_id + "')";
            SqlCommand comm1 = new SqlCommand(cmd, con);
            comm1.ExecuteNonQuery();
            con.Close();
            string P_id = textBox1.Text;
            SqlCommand comm = new SqlCommand("SELECT * FROM Appointments_For_Doctors WHERE Patient_Id='"+P_id+"'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            textBox1.Clear(); textBox2.Clear(); textBox3.Clear(); textBox4.Clear(); textBox5.Clear(); textBox6.Clear();
        }
    }
}
