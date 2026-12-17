using Npgsql;
using System.Data;
namespace Responsi_Junpro_AuliaNurF

{
    public partial class Form1 : Form
    {
        string cs = "Host=localhost;Port=5432;username=postgres;password=Ancung04042006!;Database=responsi";
        int idTerpilih = -1;
        public Form1()
        {
            InitializeComponent();
        }

        // ambil data
        DataTable Ambil(string sql)
        {
            using var conn = new NpgsqlConnection(cs);
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            using var rd = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(rd);
            return dt;
        }

        // untuk melakukan INSERT/DELETE/UPDATE
        void Jalankan(string sql, params (string n, object v)[] isi)
        {
            using var conn = new NpgsqlConnection(cs);
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            foreach (var p in isi) cmd.Parameters.AddWithValue(p.n, p.v);
            cmd.ExecuteNonQuery();
        }

        // load data ke dgv
        void LoadData()
        {
            var dt = Ambil(@"SELECT d.id_dev, d.nama_dev, d.status_kontrak, d.fitur_selesai, 
                        d.jumlah_bug, p.nama_proyek 
                 FROM developer d 
                 JOIN proyek p ON d.id_proyek = p.id_proyek 
                 ORDER BY d.id_dev");

            // implementasi OOP
            dt.Columns.Add("gaji", typeof(decimal));
            foreach (DataRow r in dt.Rows)
            {
                Developer d;
                if (r["status_kontrak"].ToString() == "Fulltime") d = new DeveloperFulltime();
                else d = new DeveloperFreelance();
                d.Fitur = Convert.ToInt32(r["fitur_selesai"]);
                d.Bug = Convert.ToInt32(r["jumlah_bug"]);
            }
            dgv.DataSource = dt;
            // =========
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtNama.Text.Trim() == "") { MessageBox.Show("Nama Wajib Diisi"); return; }
            try
            {
                Jalankan(@"INSERT INTO developer(nama_dev, status_kontrak, fitur_selesai, jumlah_bug, id_proyek)
                    VALUES (@nama, @kontrak, @fitur, @bug, @proyek)",
                    ("nama", txtNama.Text),
                    ("kontrak", cmbKontrak.SelectedValue!),
                    ("fitur", int.Parse(txtFitur.Text)),
                    ("bug", int.Parse(txtBug.Text)),
                    ("proyek", cmbProyek.SelectedValue!)
                );
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (idTerpilih == -1) { MessageBox.Show("Klik baris dulu"); return; }
            if (txtNama.Text.Trim() == "") { MessageBox.Show("Nama Wajib Diisi"); return; }
            try
            {
                Jalankan(@"UPDATE developer 
                        SET nama_dev=@nama, status_kontrak=@kontrak, fitur_selesai=@fitur, jumlah_bug=@bug, id_proyek=@proyek 
                        WHERE id_dev=@id",
                ("nama", txtNama.Text),
                ("kontrak", cmbKontrak.SelectedValue!),
                ("fitur", int.Parse(txtFitur.Text)),
                ("bug", int.Parse(txtBug.Text)),
                ("proyek", cmbProyek.SelectedValue!),
                ("id", idTerpilih));
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
