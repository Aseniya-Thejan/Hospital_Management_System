using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FINAL_PROJECT
{
    public partial class Form8 : Form
    {
        public Form8()
        {
            InitializeComponent();
            con.Open();
            string x = "SELECT COUNT (*) FROM Admin_Login_Info";
            SqlCommand c = new SqlCommand(x, con);
            int count = (int)c.ExecuteScalar();
            int count1 = count;
            string count2 = count1.ToString();
            con.Close();
            //string y = x.ToString();
            textBox8.Text = "ADM-" + count2;
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void button3_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox9.Clear();
            textBox10.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            dateTimePicker1.Value = DateTime.Today;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            String Designation;
            if (comboBox2.SelectedIndex == 0)
            {
                Designation = "Mr.";
            }
            else if (comboBox2.SelectedIndex == 1)
            {
                Designation = "Miss.";
            }
            else if (comboBox2.SelectedIndex == 2)
            {
                Designation = "Mrs.";
            }
            else
            {
                Designation = "Ms.";
            }
            String Username = textBox8.Text;
            String Fullname = textBox1.Text;
            String Nic = textBox2.Text;
            String Gender;
            if (radioButton1.Checked)
            {
                Gender = "Male";
            }
            else
            {
                Gender = "Female";
            }
            String Email = textBox7.Text;
            String Marital;
            if (comboBox2.SelectedIndex == 0)
            {
                Marital = "Single";
            }
            else if (comboBox2.SelectedIndex == 1)
            {
                Marital = "Engaged";
            }
            else if (comboBox2.SelectedIndex == 2)
            {
                Marital = "Married";
            }
            else if (comboBox2.SelectedIndex == 3)
            {
                Marital = "Divorced";
            }
            else
            {
                Marital = "Widow";
            }
            String Phoneno = textBox3.Text;
            string Password = textBox9.Text;
            String DOB = dateTimePicker1.Value.ToString();
            String Telephone1 = textBox4.Text;
            String Telephone2 = textBox5.Text;
            String PermenentAddress = textBox6.Text;
            string postelcode=textBox10.Text;
           
            String cmd = "INSERT into Admin_Personal_Info VALUES('" + Username + "','" + Designation + "','" + Fullname + "','" + Nic + "','" + Gender + "','" + Email + "','" + Marital + "','" + Phoneno + "','" + DOB + "','" + Telephone1 + "','" + Telephone2 + "','" + PermenentAddress +"','"+postelcode+"')";
            SqlCommand c = new SqlCommand(cmd, con);
            c.ExecuteNonQuery();
            String cmd1 = "INSERT into Admin_Login_Info VALUES('" + Username + "','" + Password + "')";
            SqlCommand c2 = new SqlCommand(cmd1, con);
            c2.ExecuteNonQuery();
            MessageBox.Show("Successfully Inserted");
            con.Close();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            con.Open();
            string x1 = "SELECT COUNT (*) FROM Admin_Login_Info";
            SqlCommand c3 = new SqlCommand(x1, con);
            int count = (int)c3.ExecuteScalar();
            int count1 = count;
            string count2 = count1.ToString();
            con.Close();
            //string y = x.ToString();
            textBox8.Text = "ADM-" + count2;
            textBox9.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            dateTimePicker1.Value = DateTime.Today;
        }
    }
}
