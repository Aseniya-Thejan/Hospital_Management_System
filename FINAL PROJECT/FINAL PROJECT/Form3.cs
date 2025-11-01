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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            con.Open();
            string x = "SELECT COUNT (*) FROM Patient_Login_Info";
            SqlCommand c = new SqlCommand(x, con);
            int count =(int) c.ExecuteScalar();
            int count1 = count + 1;
            string count2=count1.ToString();
            con.Close();
            //string y = x.ToString();
            textBox8.Text = "PAT-"+count2;
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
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
            textBox8.Clear();
            textBox9.Clear();
            comboBox1.SelectedIndex=-1;
            comboBox2.SelectedIndex=-1;
            comboBox3.SelectedIndex=-1;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            dateTimePicker1.Value = DateTime.Today; 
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
            String Bloodtype;
            if (comboBox3.SelectedIndex == 0)
            {
                Bloodtype = "O positive";
            }
            else if (comboBox3.SelectedIndex == 1)
            {
                Bloodtype = "O Negetive";
            }
            else if (comboBox3.SelectedIndex == 2)
            {
                Bloodtype = "A Positive";
            }
            else if (comboBox3.SelectedIndex == 3)
            {
                Bloodtype = "A Negetive";
            }
            else if (comboBox3.SelectedIndex == 4)
            {
                Bloodtype = "B Positive";
            }
            else if (comboBox3.SelectedIndex == 5)
            {
                Bloodtype = "B Negetive";
            }
            else if (comboBox3.SelectedIndex == 6)
            {
                Bloodtype = "AB Positive";
            }
            else
            {
                Bloodtype = "AB Negetive";
            }
            
            String cmd = "INSERT into Patient_Personal_Info VALUES('"+Username+"','"+Designation+"','" + Fullname+"','"+Nic+"','"+Gender+"','"+Email+"','"+Marital+"','"+Phoneno+"','"+DOB+"','"+Telephone1+"','"+Telephone2+"','"+PermenentAddress+"','"+Bloodtype+"')";
            SqlCommand c=new SqlCommand(cmd,con);
            c.ExecuteNonQuery();
            String cmd1 = "INSERT into Patient_Login_Info VALUES('" + Username + "','" + Password + "')";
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
            string x1 = "SELECT COUNT (*) FROM Patient_Login_Info";
            SqlCommand c3 = new SqlCommand(x1, con);
            int count = (int)c3.ExecuteScalar();
            int count1 = count + 1;
            string count2 = count1.ToString();
            con.Close();
            //string y = x.ToString();
            textBox8.Text = "PAT-" + count2;
            textBox9.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            dateTimePicker1.Value = DateTime.Today;

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }
    }
}
