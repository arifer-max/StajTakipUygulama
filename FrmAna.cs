using Microsoft.Data.SqlClient;
using StajTakipUygulama.Data;

namespace StajTakipUygulama
{
    public partial class FrmAna : Form
    {
        public FrmAna()
        {
            InitializeComponent();

            Load += FrmAna_Load;
            btnListele.Click += (s, e) => StajlariYukle();
            btnOnayla.Click += (s, e) => SeciliStajDurumGuncelle("Onaylandı");
            btnReddet.Click += (s, e) => SeciliStajDurumGuncelle("Reddedildi");
            btnTamamla.Click += (s, e) => SeciliStajDurumGuncelle("Tamamlandı");
            btnBasvuruYap.Click += BtnBasvuruYap_Click;
            cmbOgrenci.SelectedIndexChanged += (s, e) => OgrenciGecmisiniYukle();
            tabAna.SelectedIndexChanged += (s, e) =>
            {
                if (tabAna.SelectedTab == tabRaporLog)
                    RaporVeLogYukle();
            };
        }

        private void FrmAna_Load(object? sender, EventArgs e)
        {
            cmbDurumFiltre.SelectedIndex = 0; // Tümü
            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today.AddDays(30);

            LookuplariYukle();
            StajlariYukle();
            RaporVeLogYukle();
        }

        private void LookuplariYukle()
        {
            try
            {
                cmbOgrenci.DataSource = Db.OgrencilerLookup();
                cmbOgrenci.DisplayMember = "Gosterim";
                cmbOgrenci.ValueMember = "OgrenciID";

                FirmalariYukle();

                cmbDanisman.DataSource = Db.DanismanlarLookup();
                cmbDanisman.DisplayMember = "Gosterim";
                cmbDanisman.ValueMember = "DanismanID";

                OgrenciGecmisiniYukle();
            }
            catch (SqlException ex)
            {
                SqlHataGoster(ex);
            }
        }

        private void FirmalariYukle()
        {
            cmbFirma.DataSource = Db.AktifFirmalarLookup();
            cmbFirma.DisplayMember = "Gosterim";
            cmbFirma.ValueMember = "FirmaID";
        }

        private void StajlariYukle()
        {
            try
            {
                string? durum = cmbDurumFiltre.SelectedItem?.ToString();
                if (durum == "Tümü") durum = null;

                dgvStajlar.DataSource = Db.StajListele(durum);
                lblMesaj.Text = "Staj listesi güncellendi.";
            }
            catch (SqlException ex)
            {
                SqlHataGoster(ex);
            }
        }

        private void OgrenciGecmisiniYukle()
        {
            if (cmbOgrenci.SelectedValue == null || cmbOgrenci.SelectedValue is not int ogrenciId)
                return;

            try
            {
                dgvGecmis.DataSource = Db.OgrenciGecmisi(ogrenciId);
            }
            catch (SqlException ex)
            {
                SqlHataGoster(ex);
            }
        }

        private void RaporVeLogYukle()
        {
            try
            {
                dgvAktif.DataSource = Db.AktifStajlar();
                dgvBolumRapor.DataSource = Db.BolumRaporu();
                dgvLog.DataSource = Db.SonLoglar(50);
                lblMesaj.Text = "Rapor ve loglar güncellendi.";
            }
            catch (SqlException ex)
            {
                SqlHataGoster(ex);
            }
        }

        private void SeciliStajDurumGuncelle(string yeniDurum)
        {
            if (dgvStajlar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen listeden bir staj seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblMesaj.Text = "İşlem yapılmadı: staj seçilmedi.";
                return;
            }

            int stajId = Convert.ToInt32(dgvStajlar.CurrentRow.Cells["StajID"].Value);

            try
            {
                Db.StajDurumGuncelle(stajId, yeniDurum);
                lblMesaj.Text = $"Staj #{stajId} durumu '{yeniDurum}' olarak güncellendi.";
                StajlariYukle();
                FirmalariYukle();
                OgrenciGecmisiniYukle();
                RaporVeLogYukle();
            }
            catch (SqlException ex)
            {
                SqlHataGoster(ex);
            }
        }

        private void BtnBasvuruYap_Click(object? sender, EventArgs e)
        {
            if (cmbOgrenci.SelectedValue is not int ogrenciId ||
                cmbFirma.SelectedValue is not int firmaId ||
                cmbDanisman.SelectedValue is not int danismanId)
            {
                MessageBox.Show("Lütfen öğrenci, firma ve danışman seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblMesaj.Text = "Başvuru yapılmadı: eksik seçim.";
                return;
            }

            try
            {
                int yeniId = Db.StajBasvurusuOlustur(
                    ogrenciId, firmaId, danismanId, dtpBaslangic.Value, dtpBitis.Value);

                lblSonuc.Text = $"Yeni Staj ID: {yeniId}";
                lblMesaj.Text = $"Başvuru oluşturuldu (StajID: {yeniId}).";

                FirmalariYukle();
                StajlariYukle();
                OgrenciGecmisiniYukle();
                RaporVeLogYukle();
            }
            catch (SqlException ex)
            {
                SqlHataGoster(ex);
            }
        }

        private void SqlHataGoster(SqlException ex)
        {
            if (ex.Number >= 50000)
            {
                MessageBox.Show(ex.Message, "İş Kuralı Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblMesaj.Text = ex.Message;
            }
            else
            {
                MessageBox.Show($"Veritabanı hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblMesaj.Text = $"Veritabanı hatası (Kod: {ex.Number}).";
            }
        }

        private void tabStajlar_Click(object sender, EventArgs e)
        {

        }
    }
}