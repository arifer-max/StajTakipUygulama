#nullable enable
namespace StajTakipUygulama
{
    public partial class FrmAna
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            stsMesaj = new StatusStrip();
            lblMesaj = new ToolStripStatusLabel();
            tabAna = new TabControl();
            tabStajlar = new TabPage();
            cmbDurumFiltre = new ComboBox();
            btnListele = new Button();
            dgvStajlar = new DataGridView();
            btnOnayla = new Button();
            btnReddet = new Button();
            btnTamamla = new Button();
            tabYeniBasvuru = new TabPage();
            cmbOgrenci = new ComboBox();
            cmbFirma = new ComboBox();
            cmbDanisman = new ComboBox();
            dtpBaslangic = new DateTimePicker();
            dtpBitis = new DateTimePicker();
            btnBasvuruYap = new Button();
            lblSonuc = new Label();
            dgvGecmis = new DataGridView();
            tabRaporLog = new TabPage();
            dgvAktif = new DataGridView();
            dgvBolumRapor = new DataGridView();
            dgvLog = new DataGridView();
            stsMesaj.SuspendLayout();
            tabAna.SuspendLayout();
            tabStajlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStajlar).BeginInit();
            tabYeniBasvuru.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).BeginInit();
            tabRaporLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAktif).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBolumRapor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLog).BeginInit();
            SuspendLayout();
            // 
            // stsMesaj
            // 
            stsMesaj.ImageScalingSize = new Size(24, 24);
            stsMesaj.Items.AddRange(new ToolStripItem[] { lblMesaj });
            stsMesaj.Location = new Point(0, 565);
            stsMesaj.Name = "stsMesaj";
            stsMesaj.Size = new Size(960, 32);
            stsMesaj.TabIndex = 0;
            // 
            // lblMesaj
            // 
            lblMesaj.Name = "lblMesaj";
            lblMesaj.Size = new Size(52, 25);
            lblMesaj.Text = "Hazır";
            // 
            // tabAna
            // 
            tabAna.Controls.Add(tabStajlar);
            tabAna.Controls.Add(tabYeniBasvuru);
            tabAna.Controls.Add(tabRaporLog);
            tabAna.Dock = DockStyle.Fill;
            tabAna.Location = new Point(0, 0);
            tabAna.Name = "tabAna";
            tabAna.SelectedIndex = 0;
            tabAna.Size = new Size(960, 565);
            tabAna.TabIndex = 1;
            // 
            // tabStajlar
            // 
            tabStajlar.Controls.Add(cmbDurumFiltre);
            tabStajlar.Controls.Add(btnListele);
            tabStajlar.Controls.Add(dgvStajlar);
            tabStajlar.Controls.Add(btnOnayla);
            tabStajlar.Controls.Add(btnReddet);
            tabStajlar.Controls.Add(btnTamamla);
            tabStajlar.Location = new Point(4, 34);
            tabStajlar.Name = "tabStajlar";
            tabStajlar.Padding = new Padding(6);
            tabStajlar.Size = new Size(952, 527);
            tabStajlar.TabIndex = 0;
            tabStajlar.Text = "Stajlar";
            tabStajlar.UseVisualStyleBackColor = true;
            tabStajlar.Click += tabStajlar_Click;
            // 
            // cmbDurumFiltre
            // 
            cmbDurumFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurumFiltre.Items.AddRange(new object[] { "Tümü", "Başvuruldu", "Onaylandı", "Reddedildi", "Tamamlandı" });
            cmbDurumFiltre.Location = new Point(18, 18);
            cmbDurumFiltre.Name = "cmbDurumFiltre";
            cmbDurumFiltre.Size = new Size(190, 33);
            cmbDurumFiltre.TabIndex = 0;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(220, 17);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(110, 30);
            btnListele.TabIndex = 1;
            btnListele.Text = "Listele";
            // 
            // dgvStajlar
            // 
            dgvStajlar.AllowUserToAddRows = false;
            dgvStajlar.AllowUserToDeleteRows = false;
            dgvStajlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStajlar.ColumnHeadersHeight = 34;
            dgvStajlar.Location = new Point(18, 60);
            dgvStajlar.MultiSelect = false;
            dgvStajlar.Name = "dgvStajlar";
            dgvStajlar.ReadOnly = true;
            dgvStajlar.RowHeadersWidth = 62;
            dgvStajlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStajlar.Size = new Size(785, 455);
            dgvStajlar.TabIndex = 2;
            // 
            // btnOnayla
            // 
            btnOnayla.Location = new Point(818, 60);
            btnOnayla.Name = "btnOnayla";
            btnOnayla.Size = new Size(115, 36);
            btnOnayla.TabIndex = 3;
            btnOnayla.Text = "Onayla";
            // 
            // btnReddet
            // 
            btnReddet.Location = new Point(818, 106);
            btnReddet.Name = "btnReddet";
            btnReddet.Size = new Size(115, 36);
            btnReddet.TabIndex = 4;
            btnReddet.Text = "Reddet";
            // 
            // btnTamamla
            // 
            btnTamamla.Location = new Point(818, 152);
            btnTamamla.Name = "btnTamamla";
            btnTamamla.Size = new Size(115, 36);
            btnTamamla.TabIndex = 5;
            btnTamamla.Text = "Tamamla";
            // 
            // tabYeniBasvuru
            // 
            tabYeniBasvuru.Controls.Add(cmbOgrenci);
            tabYeniBasvuru.Controls.Add(cmbFirma);
            tabYeniBasvuru.Controls.Add(cmbDanisman);
            tabYeniBasvuru.Controls.Add(dtpBaslangic);
            tabYeniBasvuru.Controls.Add(dtpBitis);
            tabYeniBasvuru.Controls.Add(btnBasvuruYap);
            tabYeniBasvuru.Controls.Add(lblSonuc);
            tabYeniBasvuru.Controls.Add(dgvGecmis);
            tabYeniBasvuru.Location = new Point(4, 34);
            tabYeniBasvuru.Name = "tabYeniBasvuru";
            tabYeniBasvuru.Padding = new Padding(6);
            tabYeniBasvuru.Size = new Size(952, 527);
            tabYeniBasvuru.TabIndex = 1;
            tabYeniBasvuru.Text = "Yeni Başvuru";
            tabYeniBasvuru.UseVisualStyleBackColor = true;
            // 
            // cmbOgrenci
            // 
            cmbOgrenci.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOgrenci.Location = new Point(20, 20);
            cmbOgrenci.Name = "cmbOgrenci";
            cmbOgrenci.Size = new Size(360, 33);
            cmbOgrenci.TabIndex = 0;
            // 
            // cmbFirma
            // 
            cmbFirma.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFirma.Location = new Point(20, 60);
            cmbFirma.Name = "cmbFirma";
            cmbFirma.Size = new Size(360, 33);
            cmbFirma.TabIndex = 1;
            // 
            // cmbDanisman
            // 
            cmbDanisman.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDanisman.Location = new Point(20, 100);
            cmbDanisman.Name = "cmbDanisman";
            cmbDanisman.Size = new Size(360, 33);
            cmbDanisman.TabIndex = 2;
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBaslangic.Location = new Point(20, 142);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(170, 31);
            dtpBaslangic.TabIndex = 3;
            // 
            // dtpBitis
            // 
            dtpBitis.Format = DateTimePickerFormat.Short;
            dtpBitis.Location = new Point(210, 142);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(170, 31);
            dtpBitis.TabIndex = 4;
            // 
            // btnBasvuruYap
            // 
            btnBasvuruYap.Location = new Point(20, 184);
            btnBasvuruYap.Name = "btnBasvuruYap";
            btnBasvuruYap.Size = new Size(150, 34);
            btnBasvuruYap.TabIndex = 5;
            btnBasvuruYap.Text = "Başvuru Yap";
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Location = new Point(185, 192);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(0, 25);
            lblSonuc.TabIndex = 6;
            // 
            // dgvGecmis
            // 
            dgvGecmis.AllowUserToAddRows = false;
            dgvGecmis.AllowUserToDeleteRows = false;
            dgvGecmis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGecmis.ColumnHeadersHeight = 34;
            dgvGecmis.Location = new Point(20, 232);
            dgvGecmis.Name = "dgvGecmis";
            dgvGecmis.ReadOnly = true;
            dgvGecmis.RowHeadersWidth = 62;
            dgvGecmis.Size = new Size(910, 280);
            dgvGecmis.TabIndex = 7;
            // 
            // tabRaporLog
            // 
            tabRaporLog.Controls.Add(dgvAktif);
            tabRaporLog.Controls.Add(dgvBolumRapor);
            tabRaporLog.Controls.Add(dgvLog);
            tabRaporLog.Location = new Point(4, 34);
            tabRaporLog.Name = "tabRaporLog";
            tabRaporLog.Size = new Size(952, 527);
            tabRaporLog.TabIndex = 2;
            tabRaporLog.Text = "Rapor ve Log";
            tabRaporLog.UseVisualStyleBackColor = true;
            // 
            // dgvAktif
            // 
            dgvAktif.AllowUserToAddRows = false;
            dgvAktif.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAktif.ColumnHeadersHeight = 34;
            dgvAktif.Location = new Point(18, 18);
            dgvAktif.Name = "dgvAktif";
            dgvAktif.ReadOnly = true;
            dgvAktif.RowHeadersWidth = 62;
            dgvAktif.Size = new Size(914, 155);
            dgvAktif.TabIndex = 0;
            // 
            // dgvBolumRapor
            // 
            dgvBolumRapor.AllowUserToAddRows = false;
            dgvBolumRapor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBolumRapor.ColumnHeadersHeight = 34;
            dgvBolumRapor.Location = new Point(18, 184);
            dgvBolumRapor.Name = "dgvBolumRapor";
            dgvBolumRapor.ReadOnly = true;
            dgvBolumRapor.RowHeadersWidth = 62;
            dgvBolumRapor.Size = new Size(914, 145);
            dgvBolumRapor.TabIndex = 1;
            // 
            // dgvLog
            // 
            dgvLog.AllowUserToAddRows = false;
            dgvLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLog.ColumnHeadersHeight = 34;
            dgvLog.Location = new Point(18, 340);
            dgvLog.Name = "dgvLog";
            dgvLog.ReadOnly = true;
            dgvLog.RowHeadersWidth = 62;
            dgvLog.Size = new Size(914, 175);
            dgvLog.TabIndex = 2;
            // 
            // FrmAna
            // 
            ClientSize = new Size(960, 597);
            Controls.Add(tabAna);
            Controls.Add(stsMesaj);
            Name = "FrmAna";
            Text = "Staj Takip Sistemi";
            stsMesaj.ResumeLayout(false);
            stsMesaj.PerformLayout();
            tabAna.ResumeLayout(false);
            tabStajlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStajlar).EndInit();
            tabYeniBasvuru.ResumeLayout(false);
            tabYeniBasvuru.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).EndInit();
            tabRaporLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAktif).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBolumRapor).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLog).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private StatusStrip stsMesaj;
        private ToolStripStatusLabel lblMesaj;
        private TabControl tabAna;
        private TabPage tabStajlar;
        private ComboBox cmbDurumFiltre;
        private Button btnListele;
        private DataGridView dgvStajlar;
        private Button btnOnayla;
        private Button btnReddet;
        private Button btnTamamla;
        private TabPage tabYeniBasvuru;
        private ComboBox cmbOgrenci;
        private ComboBox cmbFirma;
        private ComboBox cmbDanisman;
        private DateTimePicker dtpBaslangic;
        private DateTimePicker dtpBitis;
        private Button btnBasvuruYap;
        private Label lblSonuc;
        private DataGridView dgvGecmis;
        private TabPage tabRaporLog;
        private DataGridView dgvAktif;
        private DataGridView dgvBolumRapor;
        private DataGridView dgvLog;
    }
}