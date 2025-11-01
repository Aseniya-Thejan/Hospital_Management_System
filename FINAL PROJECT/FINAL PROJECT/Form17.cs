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
    public partial class Form17 : Form
    {
        public Form17()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void Button1_Click(object sender, EventArgs e)
        {
            con.Open();
            string U_Name = textBox8.Text;
            string cmd = "SELECT * FROM Starf_Personal_Info WHERE ST_Username='" + U_Name + "'";
            SqlCommand c = new SqlCommand(cmd, con);
            SqlDataReader rdr = c.ExecuteReader();
            while (rdr.Read())
            {
                string Designation = rdr[1].ToString();
                string Full_Name = rdr[2].ToString();
                string NIC = rdr[3].ToString();
                string Gender = rdr[4].ToString();
                string Email = rdr[5].ToString();
                string Marital = rdr[6].ToString();
                string Phoneno = rdr[7].ToString();
                DateTime DOB = (DateTime)rdr[8];
                string Teleno1 = rdr[9].ToString();
                string Teleno2 = rdr[10].ToString();
                string PermemntAdd = rdr[11].ToString();
                string postal = rdr[12].ToString();
                textBox1.Text = Full_Name;
                textBox2.Text = NIC;
                textBox3.Text = Phoneno;
                textBox4.Text = Teleno1;
                textBox5.Text = Teleno2;
                textBox6.Text = PermemntAdd;
                textBox7.Text = Email;
                comboBox1.Text = Designation;
                comboBox2.Text = Marital;
                textBox9.Text = postal;
                if (Gender == "Male")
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

        private void button3_Click(object sender, EventArgs e)
        {
            Form15 form15 = new Form15();
            form15.Show();
            this.Close();
        }
    }
}
