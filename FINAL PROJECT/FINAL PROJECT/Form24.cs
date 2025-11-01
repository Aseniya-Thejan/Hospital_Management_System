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
    public partial class Form24 : Form
    {
        public Form24()
        {
            InitializeComponent();
            SqlCommand comm = new SqlCommand("SELECT * FROM Doctor_Management", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form6 form6= new Form6();
            form6.Show();
            this.Hide();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Form6 form6=new Form6();
            form6.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            con.Open();
            String N_In_ID = textBox1.Text;
            string cmd = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + N_In_ID + "'";
            SqlCommand c = new SqlCommand(cmd, con);
            SqlDataReader rdr = c.ExecuteReader();
            while (rdr.Read())
            {
                string N_Name = rdr[2].ToString();
                string mob = rdr[7].ToString();
                textBox3.Text = N_Name;
                textBox5.Text = mob;
            }
            con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            con.Open();
            String N_Id = textBox1.Text;
            string DAYY = DateTime.Today.ToString();
            String N_Name = textBox3.Text;
            string mob = textBox5.Text;
            DateTime inn = DateTime.Now;
            String cmd1 = "INSERT into Doctor_Management VALUES('" + N_Id + "','" + N_Name + "','" + mob + "','" + DAYY + "','" + inn + "','" + null + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
            textBox1.Clear();
            textBox3.Clear();
            textBox5.Clear();
            SqlCommand comm = new SqlCommand("SELECT * FROM Doctor_Management", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            con.Open();
            String N_In_ID = textBox2.Text;
            string cmd = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + N_In_ID + "'";
            SqlCommand c = new SqlCommand(cmd, con);
            SqlDataReader rdr = c.ExecuteReader();
            while (rdr.Read())
            {
                string N_Name = rdr[2].ToString();
                string mob = rdr[7].ToString();
                textBox4.Text = N_Name;
                textBox6.Text = mob;
            }
            con.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string index = textBox7.Text;
            SqlCommand comm = new SqlCommand("SELECT * FROM Doctor_Management WHERE DOC_ID='" + index + "'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            dateTimePicker1.Value = DateTime.Now;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string DAYY = dateTimePicker1.Value.ToString();
            SqlCommand comm = new SqlCommand("SELECT * FROM Doctor_Management WHERE Date='" + DAYY + "'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
            textBox7.Clear();
        }

        private void button5_Click(object sender, EventArgs e)
        {

            con.Open();
            string N_Id = textBox2.Text;
            DateTime inn = DateTime.Now;
            string update = "UPDATE Doctor_Management SET Out_Time='" + inn + "' WHERE DOC_ID='" + N_Id + "' AND Out_Time='" + null + "'";
            SqlCommand cmd = new SqlCommand(update, con);
            cmd.ExecuteNonQuery();
            con.Close();
            textBox2.Clear();
            textBox4.Clear();
            textBox6.Clear();
            SqlCommand comm = new SqlCommand("SELECT * FROM Doctor_Management", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}
