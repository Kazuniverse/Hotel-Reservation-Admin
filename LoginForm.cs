using Form_Data_Diri.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Form_Data_Diri
{
    public partial class LoginForm : Form
    {
        private bool hide = true;
        DB_HotelAppEntities db = new DB_HotelAppEntities();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string pass = textBox2.Text;

            var user = db.Pengguna.SingleOrDefault(u => u.Username == username);

            if (user == null)
            {
                MessageBox.Show("User Not Found!");
            }
            else if (user != null || pass == user.Password)
            {
                Session.UID = user.ID;
                Session.Role = user.Peran;
                var con = new Container();
                con.Show();
                this.Hide();
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            hide = !hide;

            if (hide)
            {
                pictureBox2.Image = Resources.hide;
                textBox2.UseSystemPasswordChar = true;
            }
            else
            {
                pictureBox2.Image = Resources.show;
                textBox2.UseSystemPasswordChar = false;
            }
        }
    }
}
