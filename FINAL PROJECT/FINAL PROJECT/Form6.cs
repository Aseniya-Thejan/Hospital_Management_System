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
    public partial class Form6 : Form
    {
        public String logname {  get; set; }

        public Form6()
        {
            InitializeComponent();
            
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form11 form11 = new Form11();
            form11.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Form11 form11 = new Form11();
            form11.Show();
            this.Hide();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            //log name kiyanne adminge username ek.eeken admin ge real name ek ganna database eken.form 8 kiynne new admin form ek 
            con.Open();
            string xx = logname;
            string cmd = "SELECT * FROM Admin_Personal_Info WHERE AD_Username='" + xx + "'";
            SqlCommand c = new SqlCommand(cmd, con);
            SqlDataReader rdr = c.ExecuteReader();
            while (rdr.Read())
            {
                string Pass = rdr[2].ToString();
                Pass = Pass.Trim();
                label24.Text = Pass;
                label25.Text = xx;
            }
        }

        private void button12_Click_1(object sender, EventArgs e)
        {
            Form8 form8 = new Form8();
            form8.Show();
            this.Hide();
        }

        private void button22_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Hide();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show(); 
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form9 form9 = new Form9();
            form9.Show(); 
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Form9 form9 = new Form9();
            form9.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form10 form10 = new Form10();   
            form10.Show();
            this.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Form10 form10 = new Form10();
            form10.Show();
            this.Hide();
        }

        private void label12_Click(object sender, EventArgs e)
        {
            Form8 form8 = new Form8();
            form8.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form12 form12= new Form12();
            form12.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form14 form14 = new Form14();
            form14.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Form12 form12 = new Form12();
            form12.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Form14 form14 = new Form14();
            form14.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form15 form15 = new Form15();
            form15.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Form15 form15 = new Form15();
            form15.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form18 form18=new Form18();
            form18.Show();
            this.Hide();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Form20 form20=new Form20();
            form20.Show();
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {
            Form18 form18 = new Form18();
            form18.Show();
            this.Hide();
        }

        private void label11_Click(object sender, EventArgs e)
        {
            Form20 form20 = new Form20();
            form20.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form22 form22=new Form22();
            form22.Show();
            this.Hide();

        }

        private void label4_Click(object sender, EventArgs e)
        {
            Form22 form22=new Form22();
            form22.Show();
            this.Hide();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Form23 form23 = new Form23();
            form23.Show();
            this.Hide();
        }

        private void label13_Click(object sender, EventArgs e)
        {
            Form23 form23=new Form23();
            form23.Show();
            this.Hide();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Form24 form24 = new Form24();
            form24.Show(); 
            this.Hide();
        }

        private void label14_Click(object sender, EventArgs e)
        {
            Form24 form24 = new Form24();
            form24.Show();
            this.Hide();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Form25 form25=new Form25();
            form25.Show(); 
            this.Hide();
        }

        private void label15_Click(object sender, EventArgs e)
        {
            Form25 form25 = new Form25();
            form25.Show();
            this.Hide();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            Form26 form26=new Form26();
            form26.Show();
            this.Hide();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            Form26 form26 = new Form26();
            form26.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form32 form32 = new Form32();
            form32.Show(); 
            this.Hide();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Form33 form33 = new Form33();
            form33.Show(); 
            this.Hide();
        }

        private void label16_Click(object sender, EventArgs e)
        {   Form33 form33 = new Form33();
            form33.Show();
            this.Hide();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            Form35 form35=new Form35();
            form35.Show(); 
            this.Hide();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            Form36 form = new Form36();
            form.Show();
            this.Hide();
        }

        private void button21_Click(object sender, EventArgs e)
        {
            Form45 form45 = new Form45();
            form45.Show(); 
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Form32 form6 = new Form32();
            form6.Show();
            this.Hide();
        }

        private void label18_Click(object sender, EventArgs e)
        {
            Form36 form36 = new Form36();
            form36.Show();
            this.Hide();
        }

        private void label19_Click(object sender, EventArgs e)
        {
            Form35 form35 = new Form35();
            form35.Show();
            this.Hide();
        }

        private void label21_Click(object sender, EventArgs e)
        {
            Form45 form45 = new Form45();
            form45.Show();
            this.Hide();
        }
    }
}
