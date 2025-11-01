using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace FINAL_PROJECT
{
    public partial class Form49 : Form
    {
        public Form49()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void button4_Click(object sender, EventArgs e)
        {
            con.Open();
            string U_name = textBox1.Text;
            string cmd = "SELECT * FROM Patient_Personal_Info WHERE P_Username='" + U_name + "'";
            SqlCommand c = new SqlCommand(cmd, con);
            SqlDataReader rdr = c.ExecuteReader();
            while (rdr.Read())
            {
                string Name = rdr[2].ToString();
                string nic = rdr[3].ToString();
                string email = rdr[5].ToString();
                string Phone = rdr[7].ToString();
                string address = rdr[11].ToString();
                string blood = rdr[12].ToString();
                Name = Name.Trim();
                nic = nic.Trim();
                email = email.Trim();
                Phone = Phone.Trim();
                address = address.Trim();
                blood = blood.Trim();
                string mail=textBox3.Text;
                string NIC=textBox7.Text;
                string PHONE=textBox2.Text;
                string Bloodtype;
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
                if (nic == NIC && email == mail && blood == Bloodtype && Phone == PHONE)
                {
                    textBox4.Text= Name;
                    textBox5.Text= address;
                }
                else
                {
                    MessageBox.Show("INVALIED DETAILS");
                    Form2 form2 = new Form2();
                    form2.Show();
                    this.Hide();
                }
            }
            con.Close();
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            string newpw = textBox6.Text;
            string Username=textBox1.Text;
            string update = "UPDATE Patient_Login_Info SET P_Password ='" + newpw + "' WHERE P_Username='" + Username + "' ";
            SqlCommand cmd = new SqlCommand(update, con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Password Successfully Changed ");
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }
    }
}
