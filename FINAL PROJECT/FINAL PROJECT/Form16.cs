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
    public partial class Form16 : Form
    {
        public Form16()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void button3_Click(object sender, EventArgs e)
        {
            Form14 form = new Form14();
            form.Show();
            this.Hide();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            con.Open();
            string U_Name = textBox8.Text;
            string cmd = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + U_Name + "'";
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
                string spc = rdr[12].ToString();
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

        private void Form16_Load(object sender, EventArgs e)
        {

        }
    }
}
