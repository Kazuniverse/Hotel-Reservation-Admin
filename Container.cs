using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Form_Data_Diri
{
    public partial class Container : Form
    {
        DB_HotelAppEntities db = new DB_HotelAppEntities();
        CultureInfo id = new CultureInfo("id_ID");
        public Container()
        {
            InitializeComponent();

            label14.Text = "Empty Data";
            label16.Text = "Empty Data";
            label17.Text = "Empty Data";
            label18.Text = "Empty Data";
            label21.Text = "Rp0,00";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (reservasiBindingSource.Current is Reservasi r)
            {
                r.IdPengguna = Session.UID;
                r.IdJenisKamar = Convert.ToInt32(comboBox1.SelectedValue);
                var kamarDB = db.JenisKamar.Find(r.IdJenisKamar);
                r.TotalBiaya = kamarDB.HargaPerMalam * r.Durasi;

                db.Reservasi.AddOrUpdate(r);
                db.SaveChanges();

                DateTime nextDay = r.TglCheckIn.AddDays(r.Durasi);
                reservasiBindingSource1.DataSource = r;
                label18.Text = nextDay.ToString("dd-MM-yyyy");
                label15.Text = r.JenisKamar.NamaKamar;
                reservasiBindingSource1.ResetBindings(false);

                OnLoad(null);
            }

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            jenisKamarBindingSource.DataSource = db.JenisKamar.ToList();

            if (Session.Role == "Resepsionis")
            {
                dataGridView1.DataSource = db.Reservasi
                    .Where(w => w.IdPengguna == Session.UID)
                    .ToList();
            }
            else if (Session.Role == "Admin")
            {
                dataGridView1.DataSource = db.Reservasi.ToList();

            }
            reservasiBindingSource.AddNew();

            var r = (Reservasi)reservasiBindingSource.Current;

            DateTime now = DateTime.Now;

            total();

            r.Durasi = 1;
            r.TglCheckIn = now;
            dateTimePicker1.MinDate = now;

        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var r = (Reservasi)dataGridView1.Rows[e.RowIndex].DataBoundItem;

            if (e.ColumnIndex == biaya.Index)
                e.Value = r.TotalBiaya.ToString("C", id);
            if (e.ColumnIndex == kamar.Index)
                e.Value = r.JenisKamar.NamaKamar;
            if (e.ColumnIndex == tanggal.Index)
                e.Value = r.TglCheckIn.ToString("dd-MM-yyyy");
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var r = (Reservasi)dataGridView1.Rows[e.RowIndex].DataBoundItem;

            reservasiBindingSource1.DataSource = r;
            label15.Text = r.JenisKamar.NamaKamar;
            label18.Text = r.TglCheckIn.AddDays(r.Durasi).ToString("dd-MM-yyyy");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OnLoad(null);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label14.Text = "Empty Data";
            label16.Text = "Empty Data";
            label17.Text = "Empty Data";
            label18.Text = "Empty Data";
            label21.Text = "Rp0,00";
        }

        private void Container_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            total();
        }

        public void total()
        {
            if (comboBox1.SelectedValue == null) return;

            int no = Convert.ToInt32(comboBox1.SelectedValue);
            var jk = db.JenisKamar.Find(no);
            if (jk == null) return;

            decimal d = numericUpDown1.Value;

            decimal ttl = jk.HargaPerMalam * d;

            label22.Text = jk.HargaPerMalam.ToString("C", id);

            label20.Text = ttl.ToString("C", id);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Session.UID = 0;
            Session.Role = null;
            var login = new LoginForm();
            login.Show();
            this.Hide();
        }
    }
}
