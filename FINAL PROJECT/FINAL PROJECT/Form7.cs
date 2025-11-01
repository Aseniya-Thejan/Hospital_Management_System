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
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
            con.Open();
            string x = "SELECT COUNT (*) FROM Doctor_Personal_Info";
            SqlCommand c = new SqlCommand(x, con);
            int count = (int)c.ExecuteScalar();
            int count1 = count+1;
            string count2 = count1.ToString();
            con.Close();
            //string y = x.ToString();
            textBox8.Text = "DOC-" + count2;
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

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
            comboBox3.SelectedIndex = -1;
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            dateTimePicker1.Value = DateTime.Today;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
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
            String Special;
            if(comboBox3.SelectedIndex == 0)
            {
                Special = "Anesthesiologist";
            }
            else if (comboBox3.SelectedIndex == 1)
            {
                Special = "Cardiologist";
            }
            else if (comboBox3.SelectedIndex == 2)
            {
                Special = "Dermotologist";
            }
            else if (comboBox3.SelectedIndex == 3)
            {
                Special = "Neurologist";
            }
            else if (comboBox3.SelectedIndex == 4)
            {
                Special = "Otolaryngologist";
            }
            else if (comboBox3.SelectedIndex == 5)
            {
                Special = "Pathologist";
            }
            else if (comboBox3.SelectedIndex == 6)
            {
                Special = "Emegency Medicine";
            }
            else if (comboBox3.SelectedIndex == 7)
            {
                Special = "Famili Medicine";
            }
            else if (comboBox3.SelectedIndex == 8)
            {
                Special = "General Surgery";
            }
            else 
            {
                Special = "Hospital Medicine";
            }

            String cmd = "INSERT into Doctor_Personal_Info VALUES('" + Username + "','" + Designation + "','" + Fullname + "','" + Nic + "','" + Gender + "','" + Email + "','" + Marital + "','" + Phoneno + "','" + DOB + "','" + Telephone1 + "','" + Telephone2 + "','" + PermenentAddress + "','" + Special + "')";
            SqlCommand c = new SqlCommand(cmd, con);
            c.ExecuteNonQuery();
            String cmd1 = "INSERT into Doctor_Login_Info VALUES('" + Username + "','" + Password + "')";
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
            string x1 = "SELECT COUNT (*) FROM Doctor_Personal_Info";
            SqlCommand c3 = new SqlCommand(x1, con);
            int count = (int)c3.ExecuteScalar();
            int count1 = count+1;
            string count2 = count1.ToString();
            con.Close();
            //string y = x.ToString();
            textBox8.Text = "DOC-" + count2;
            textBox9.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            dateTimePicker1.Value = DateTime.Today;
        }
    }
    
}
