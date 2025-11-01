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
    public partial class Form47 : Form
    {
        public Form47()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void button3_Click(object sender, EventArgs e)
        {
            Form45 form45 = new Form45();
            form45.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            con.Open();
            string U_name = textBox8.Text;
            string U_pw = textBox9.Text;
            string cmd = "SELECT * FROM Doctor_Login_Info WHERE D_Username='" + U_name + "'";
            SqlCommand c = new SqlCommand(cmd, con);
            SqlDataReader rdr = c.ExecuteReader();
            while (rdr.Read())
            {
                string Pass = rdr[1].ToString();
                Pass = Pass.Trim();

                if (Pass == U_pw)
                {

                }
                else
                {
                    MessageBox.Show("Incorrect Username Or Passsword");
                    Form45 form46 = new Form45();
                    form46.Show();
                    this.Hide();
                }
            }
            con.Close();
            con.Open();
            string U_Name = textBox8.Text;
            string cmd1 = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + U_Name + "'";
            SqlCommand c1 = new SqlCommand(cmd1, con);
            SqlDataReader rdr1 = c1.ExecuteReader();
            while (rdr1.Read())
            {
                string Designation = rdr1[1].ToString();
                string Full_Name = rdr1[2].ToString();
                string NIC = rdr1[3].ToString();
                string Gender = rdr1[4].ToString();
                string Email = rdr1[5].ToString();
                string Marital = rdr1[6].ToString();
                string Phoneno = rdr1[7].ToString();
                DateTime DOB = (DateTime)rdr1[8];
                string Teleno1 = rdr1[9].ToString();
                string Teleno2 = rdr1[10].ToString();
                string PermemntAdd = rdr1[11].ToString();
                string spc = rdr1[12].ToString();
                textBox1.Text = Full_Name;
                textBox2.Text = NIC;
                textBox3.Text = Phoneno;
                textBox4.Text = Teleno1;
                textBox5.Text = Teleno2;
                textBox6.Text = PermemntAdd;
                textBox7.Text = Email;
                comboBox1.Text = Designation;
                comboBox2.Text = Marital;
                comboBox3.Text = spc;
                string Gender1=Gender.Trim();
                if (Gender1 == "Male")
                {
                    radioButton1.Checked = true;
                }
                else
                {
                    radioButton2.Checked = true;
                }
                dateTimePicker1.Value = DOB;

            }
            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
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
            if (comboBox3.SelectedIndex == 0)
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

            con.Open();
            string update = "UPDATE Doctor_Personal_Info SET Designation ='" + Designation + "',Full_Name='" + Fullname + "',NIC='" + Nic + "',Gender='" + Gender + "',Email='" + Email + "',Marital='" + Marital + "',Phone_Number='" + Phoneno + "',DOB='" + DOB + "',Telephone_Number1='" + Telephone1 + "',Telephone_Number2='" + Telephone2 + "',Permanent_Address='" + PermenentAddress + "',Specialized='" + Special+ "' WHERE Doc_Username='" + Username + "' ";
            SqlCommand cmd = new SqlCommand(update, con);
            cmd.ExecuteNonQuery();
            con.Close();
            con.Open();
            string pww = textBox10.Text;
            string update1 = "UPDATE Doctor_Login_Info SET D_Password ='" + pww + "' WHERE D_Username='" + Username + "' ";
            SqlCommand cmd1 = new SqlCommand(update1, con);
            cmd1.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Successfully Inserted");
        }
    }
}
