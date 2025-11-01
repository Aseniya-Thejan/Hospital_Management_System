using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FINAL_PROJECT
{
    public partial class Form45 : Form
    {
        public Form45()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form46 button = new Form46();
            button.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form47 form = new Form47();
            form.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form48 form = new Form48();
            form.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Form46 form46 = new Form46();
            form46.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Form47 form47 = new Form47();
            form47.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Form48 form48 = new Form48();
            form48.Show();
            this.Hide();
        }
    }
}
