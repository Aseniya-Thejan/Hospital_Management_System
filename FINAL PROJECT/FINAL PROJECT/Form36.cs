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
    public partial class Form36 : Form
    {
        public Form36()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");


        private void Form36_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            string Dr_id1 = textBox1.Text;
            string cmd = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox2.Text = p_Name;
            }
            con.Close();
            con.Open();
            string Dr_id2 = label3.Text;
            string dayy=dateTimePicker1.Value.ToString();
            string cmd1 = "SELECT * FROM Nurses_For_Wards WHERE Ward='" + Dr_id2 + "' AND Date='"+dayy+"'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
            {
                String n1_Name = rdr1[3].ToString();
                String n2_Name = rdr1[5].ToString();
                textBox3.Text = n1_Name;
                textBox32.Text = n2_Name;
            }
            con.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label3.Text;
            String date = dateTimePicker1.Value.ToString();
            string dr_id = textBox1.Text;
            string dr_name = textBox2.Text;
            string n1_name = textBox3.Text;
            string n2_name = textBox32.Text;
            String cmd1 = "INSERT into Wards_Management VALUES('" + wname + "','" + date + "','" + dr_id + "','" + dr_name + "','" + n1_name + "','" + n2_name + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            con.Open();
            string Dr_id1 = textBox6.Text;
            string cmd = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox5.Text = p_Name;
            }
            con.Close();
            con.Open();
            string Dr_id2 = label4.Text;
            string dayy = dateTimePicker1.Value.ToString();
            string cmd1 = "SELECT * FROM Nurses_For_Wards WHERE Ward='" + Dr_id2 + "' AND Date='" + dayy + "'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
            {
                String n1_Name = rdr1[3].ToString();
                String n2_Name = rdr1[5].ToString();
                textBox4.Text = n1_Name;
                textBox31.Text = n2_Name;
            }
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label4.Text;
            String date = dateTimePicker1.Value.ToString();
            string dr_id = textBox6.Text;
            string dr_name = textBox5.Text;
            string n1_name = textBox4.Text;
            string n2_name = textBox31.Text;
            String cmd1 = "INSERT into Wards_Management VALUES('" + wname + "','" + date + "','" + dr_id + "','" + dr_name + "','" + n1_name + "','" + n2_name + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            con.Open();
            string Dr_id1 = textBox9.Text;
            string cmd = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox8.Text = p_Name;
            }
            con.Close();
            con.Open();
            string Dr_id2 = label5.Text;
            string dayy = dateTimePicker1.Value.ToString();
            string cmd1 = "SELECT * FROM Nurses_For_Wards WHERE Ward='" + Dr_id2 + "' AND Date='" + dayy + "'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
            {
                String n1_Name = rdr1[3].ToString();
                String n2_Name = rdr1[5].ToString();
                textBox7.Text = n1_Name;
                textBox30.Text = n2_Name;
            }
            con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label5.Text;
            String date = dateTimePicker1.Value.ToString();
            string dr_id = textBox9.Text;
            string dr_name = textBox8.Text;
            string n1_name = textBox7.Text;
            string n2_name = textBox30.Text;
            String cmd1 = "INSERT into Wards_Management VALUES('" + wname + "','" + date + "','" + dr_id + "','" + dr_name + "','" + n1_name + "','" + n2_name + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            con.Open();
            string Dr_id1 = textBox12.Text;
            string cmd = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox11.Text = p_Name;
            }
            con.Close();
            con.Open();
            string Dr_id2 = label7.Text;
            string dayy = dateTimePicker1.Value.ToString();
            string cmd1 = "SELECT * FROM Nurses_For_Wards WHERE Ward='" + Dr_id2 + "' AND Date='" + dayy + "'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
            {
                String n1_Name = rdr1[3].ToString();
                String n2_Name = rdr1[5].ToString();
                textBox10.Text = n1_Name;
                textBox29.Text = n2_Name;
            }
            con.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label7.Text;
            String date = dateTimePicker1.Value.ToString();
            string dr_id = textBox12.Text;
            string dr_name = textBox11.Text;
            string n1_name = textBox10.Text;
            string n2_name = textBox29.Text;
            String cmd1 = "INSERT into Wards_Management VALUES('" + wname + "','" + date + "','" + dr_id + "','" + dr_name + "','" + n1_name + "','" + n2_name + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            con.Open();
            string Dr_id1 = textBox15.Text;
            string cmd = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox14.Text = p_Name;
            }
            con.Close();
            con.Open();
            string Dr_id2 = label8.Text;
            string dayy = dateTimePicker1.Value.ToString();
            string cmd1 = "SELECT * FROM Nurses_For_Wards WHERE Ward='" + Dr_id2 + "' AND Date='" + dayy + "'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
            {
                String n1_Name = rdr1[3].ToString();
                String n2_Name = rdr1[5].ToString();
                textBox13.Text = n1_Name;
                textBox28.Text = n2_Name;
            }
            con.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label8.Text;
            String date = dateTimePicker1.Value.ToString();
            string dr_id = textBox15.Text;
            string dr_name = textBox14.Text;
            string n1_name = textBox13.Text;
            string n2_name = textBox28.Text;
            String cmd1 = "INSERT into Wards_Management VALUES('" + wname + "','" + date + "','" + dr_id + "','" + dr_name + "','" + n1_name + "','" + n2_name + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            con.Open();
            string Dr_id1 = textBox18.Text;
            string cmd = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox17.Text = p_Name;
            }
            con.Close();
            con.Open();
            string Dr_id2 = label9.Text;
            string dayy = dateTimePicker1.Value.ToString();
            string cmd1 = "SELECT * FROM Nurses_For_Wards WHERE Ward='" + Dr_id2 + "' AND Date='" + dayy + "'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
            {
                String n1_Name = rdr1[3].ToString();
                String n2_Name = rdr1[5].ToString();
                textBox16.Text = n1_Name;
                textBox27.Text = n2_Name;
            }
            con.Close();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label9.Text;
            String date = dateTimePicker1.Value.ToString();
            string dr_id = textBox18.Text;
            string dr_name = textBox17.Text;
            string n1_name = textBox16.Text;
            string n2_name = textBox27.Text;
            String cmd1 = "INSERT into Wards_Management VALUES('" + wname + "','" + date + "','" + dr_id + "','" + dr_name + "','" + n1_name + "','" + n2_name + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            con.Open();
            string Dr_id1 = textBox21.Text;
            string cmd = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox20.Text = p_Name;
            }
            con.Close();
            con.Open();
            string Dr_id2 = label10.Text;
            string dayy = dateTimePicker1.Value.ToString();
            string cmd1 = "SELECT * FROM Nurses_For_Wards WHERE Ward='" + Dr_id2 + "' AND Date='" + dayy + "'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
            {
                String n1_Name = rdr1[3].ToString();
                String n2_Name = rdr1[5].ToString();
                textBox19.Text = n1_Name;
                textBox26.Text = n2_Name;
            }
            con.Close();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label10.Text;
            String date = dateTimePicker1.Value.ToString();
            string dr_id = textBox21.Text;
            string dr_name = textBox20.Text;
            string n1_name = textBox19.Text;
            string n2_name = textBox26.Text;
            String cmd1 = "INSERT into Wards_Management VALUES('" + wname + "','" + date + "','" + dr_id + "','" + dr_name + "','" + n1_name + "','" + n2_name + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            con.Open();
            string Dr_id1 = textBox24.Text;
            string cmd = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox23.Text = p_Name;
            }
            con.Close();
            con.Open();
            string Dr_id2 = label6.Text;
            string dayy = dateTimePicker1.Value.ToString();
            string cmd1 = "SELECT * FROM Nurses_For_Wards WHERE Ward='" + Dr_id2 + "' AND Date='" + dayy + "'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
            {
                String n1_Name = rdr1[3].ToString();
                String n2_Name = rdr1[5].ToString();
                textBox22.Text = n1_Name;
                textBox25.Text = n2_Name;
            }
            con.Close();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label6.Text;
            String date = dateTimePicker1.Value.ToString();
            string dr_id = textBox24.Text;
            string dr_name = textBox23.Text;
            string n1_name = textBox22.Text;
            string n2_name = textBox25.Text;
            String cmd1 = "INSERT into Wards_Management VALUES('" + wname + "','" + date + "','" + dr_id + "','" + dr_name + "','" + n1_name + "','" + n2_name + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            Form38 form6 = new Form38();
            form6.Show();
            this.Hide();
        }
    }
}
