using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FINAL_PROJECT
{
    public partial class Form35 : Form
    {
        public Form35()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            string Dr_id1 = textBox1.Text;
            string cmd = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox3.Text = p_Name;
            }
            con.Close();
            
            con.Open();
            string n_id2 = textBox2.Text;
            string cmd1 = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + n_id2 + "'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
            {
                String p_Name = rdr1[2].ToString();
                textBox32.Text = p_Name;
            }
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string Dr_id1 = textBox6.Text;
            con.Open();
            string cmd = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox4.Text = p_Name;
            }
            con.Close();
            string n_id2 = textBox5.Text;
            con.Open();
            string cmd1 = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + n_id2 + "'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
            {
                String p_Name = rdr1[2].ToString();
                textBox31.Text = p_Name;
            }
            con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string Dr_id1 = textBox9.Text;
            con.Open();
            string cmd = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox7.Text = p_Name;
            }
            con.Close();
            string n_id2 = textBox8.Text;
            con.Open();
            string cmd1 = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + n_id2 + "'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
                while (rdr1.Read())
            {
                String p_Name = rdr1[2].ToString();
                textBox30.Text = p_Name;
            }
            con.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string Dr_id1 = textBox12.Text;
            con.Open();
            string cmd = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox10.Text = p_Name;
            }
            con.Close();
            string n_id2 = textBox11.Text;
            con.Open();
            string cmd1 = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + n_id2 + "'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
            {
                String p_Name = rdr1[2].ToString();
                textBox29.Text = p_Name;
            }
            con.Close();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string Dr_id1 = textBox15.Text;
            con.Open();
            string cmd = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox13.Text = p_Name;
            }
            con.Close();
            string n_id2 = textBox14.Text;
            con.Open();
            string cmd1 = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + n_id2 + "'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
            {
                String p_Name = rdr1[2].ToString();
                textBox28.Text = p_Name;
            }
            con.Close();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            string Dr_id1 = textBox18.Text;
            con.Open();
            string cmd = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox16.Text = p_Name;
            }
            con.Close();
            string n_id2 = textBox17.Text;
            con.Open();
            string cmd1 = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + n_id2 + "'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
            {
                String p_Name = rdr1[2].ToString();
                textBox27.Text = p_Name;
            }
            con.Close();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string Dr_id1 = textBox21.Text;
            con.Open();
            string cmd = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox19.Text = p_Name;
            }
            con.Close();
            string n_id2 = textBox20.Text;
            con.Open();
            string cmd1 = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + n_id2 + "'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
            {
                String p_Name = rdr1[2].ToString();
                textBox26.Text = p_Name;
            }
            con.Close();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            string Dr_id1 = textBox24.Text;
            con.Open();
            string cmd = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + Dr_id1 + "'";
            SqlCommand c1 = new SqlCommand(cmd, con);
            SqlDataReader rdr = c1.ExecuteReader();
            while (rdr.Read())
            {
                String p_Name = rdr[2].ToString();
                textBox22.Text = p_Name;
            }
            con.Close();
            string n_id2 = textBox23.Text;
            con.Open();
            string cmd1 = "SELECT * FROM Nurses_Personal_Info WHERE NUR_Username='" + n_id2 + "'";
            SqlCommand c = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c.ExecuteReader();
            while (rdr1.Read())
            {
                String p_Name = rdr1[2].ToString();
                textBox25.Text = p_Name;
            }
            con.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label3.Text;
            String date = dateTimePicker1.Value.ToString();
            string n1_id = textBox1.Text;
            string n2_id = textBox2.Text;
            string n1_name = textBox3.Text;
            string n2_name = textBox32.Text;
            String cmd1 = "INSERT into Nurses_For_Wards VALUES('"+wname + "','" + date + "','" + n1_id + "','" + n1_name + "','" + n2_id + "','" + n2_name + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label4.Text;
            String date = dateTimePicker1.Value.ToString();
            string n1_id = textBox6.Text;
            string n2_id = textBox5.Text;
            string n1_name = textBox4.Text;
            string n2_name = textBox31.Text;
            String cmd1 = "INSERT into Nurses_For_Wards VALUES('" + wname + "','" + date + "','" + n1_id + "','" + n1_name + "','" + n2_id + "','" + n2_name + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label5.Text;
            String date = dateTimePicker1.Value.ToString();
            string n1_id = textBox9.Text;
            string n2_id = textBox8.Text;
            string n1_name = textBox7.Text;
            string n2_name = textBox30.Text;
            String cmd1 = "INSERT into Nurses_For_Wards VALUES('" + wname + "','" + date + "','" + n1_id + "','" + n1_name + "','" + n2_id + "','" + n2_name + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label7.Text;
            String date = dateTimePicker1.Value.ToString();
            string n1_id = textBox12.Text;
            string n2_id = textBox11.Text;
            string n1_name = textBox10.Text;
            string n2_name = textBox29.Text;
            String cmd1 = "INSERT into Nurses_For_Wards VALUES('" + wname + "','" + date + "','" + n1_id + "','" + n1_name + "','" + n2_id + "','" + n2_name + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label8.Text;
            String date = dateTimePicker1.Value.ToString();
            string n1_id = textBox15.Text;
            string n2_id = textBox14.Text;
            string n1_name = textBox13.Text;
            string n2_name = textBox28.Text;
            String cmd1 = "INSERT into Nurses_For_Wards VALUES('" + wname + "','" + date + "','" + n1_id + "','" + n1_name + "','" + n2_id + "','" + n2_name + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label9.Text;
            String date = dateTimePicker1.Value.ToString();
            string n1_id = textBox18.Text;
            string n2_id = textBox17.Text;
            string n1_name = textBox16.Text;
            string n2_name = textBox27.Text;
            String cmd1 = "INSERT into Nurses_For_Wards VALUES('" + wname + "','" + date + "','" + n1_id + "','" + n1_name + "','" + n2_id + "','" + n2_name + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label10.Text;
            String date = dateTimePicker1.Value.ToString();
            string n1_id = textBox21.Text;
            string n2_id = textBox20.Text;
            string n1_name = textBox19.Text;
            string n2_name = textBox26.Text;
            String cmd1 = "INSERT into Nurses_For_Wards VALUES('" + wname + "','" + date + "','" + n1_id + "','" + n1_name + "','" + n2_id + "','" + n2_name + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            con.Close();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            con.Open();
            string wname = label6.Text;
            String date = dateTimePicker1.Value.ToString();
            string n1_id = textBox24.Text;
            string n2_id = textBox23.Text;
            string n1_name = textBox22.Text;
            string n2_name = textBox25.Text;
            String cmd1 = "INSERT into Nurses_For_Wards VALUES('" + wname + "','" + date + "','" + n1_id + "','" + n1_name + "','" + n2_id + "','" + n2_name + "')";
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
            Form37 form37=new Form37();
            form37.Show(); 
            this.Hide();
        }
    }
}
