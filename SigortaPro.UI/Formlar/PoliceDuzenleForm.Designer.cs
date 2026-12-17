namespace SigortaPro.UI.Formlar
{
    partial class PoliceDuzenleForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            layoutControl = new DevExpress.XtraLayout.LayoutControl();
            cmbTur = new DevExpress.XtraEditors.ImageComboBoxEdit();
            lkpMusteri = new DevExpress.XtraEditors.LookUpEdit();
            lkpArac = new DevExpress.XtraEditors.LookUpEdit();
            spnKademe = new DevExpress.XtraEditors.SpinEdit();
            spnMetrekare = new DevExpress.XtraEditors.SpinEdit();
            spnBinaYasi = new DevExpress.XtraEditors.SpinEdit();
            spnDeprem = new DevExpress.XtraEditors.SpinEdit();
            spnYas = new DevExpress.XtraEditors.SpinEdit();
            chkKronik = new DevExpress.XtraEditors.CheckEdit();
            dtBaslangic = new DevExpress.XtraEditors.DateEdit();
            dtBitis = new DevExpress.XtraEditors.DateEdit();
            cmbDurum = new DevExpress.XtraEditors.ImageComboBoxEdit();
            lblPrim = new DevExpress.XtraEditors.LabelControl();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnIptal = new DevExpress.XtraEditors.SimpleButton();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            lciTur = new DevExpress.XtraLayout.LayoutControlItem();
            lciMusteri = new DevExpress.XtraLayout.LayoutControlItem();
            lciArac = new DevExpress.XtraLayout.LayoutControlItem();
            lciKademe = new DevExpress.XtraLayout.LayoutControlItem();
            lciMetrekare = new DevExpress.XtraLayout.LayoutControlItem();
            lciBinaYasi = new DevExpress.XtraLayout.LayoutControlItem();
            lciDeprem = new DevExpress.XtraLayout.LayoutControlItem();
            lciYas = new DevExpress.XtraLayout.LayoutControlItem();
            lciKronik = new DevExpress.XtraLayout.LayoutControlItem();
            lciBaslangic = new DevExpress.XtraLayout.LayoutControlItem();
            lciBitis = new DevExpress.XtraLayout.LayoutControlItem();
            lciDurum = new DevExpress.XtraLayout.LayoutControlItem();
            lciPrim = new DevExpress.XtraLayout.LayoutControlItem();
            lciKaydet = new DevExpress.XtraLayout.LayoutControlItem();
            lciIptal = new DevExpress.XtraLayout.LayoutControlItem();
            bosluk = new DevExpress.XtraLayout.EmptySpaceItem();
            butonBoslugu = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpMusteri.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpArac.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnKademe.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnMetrekare.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnBinaYasi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnDeprem.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnYas.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkKronik.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtBitis.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciTur).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciMusteri).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciArac).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciKademe).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciMetrekare).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciBinaYasi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciDeprem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciYas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciKronik).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciBaslangic).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciBitis).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciDurum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciPrim).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciKaydet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciIptal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bosluk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)butonBoslugu).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.Controls.Add(cmbTur);
            layoutControl.Controls.Add(lkpMusteri);
            layoutControl.Controls.Add(lkpArac);
            layoutControl.Controls.Add(spnKademe);
            layoutControl.Controls.Add(spnMetrekare);
            layoutControl.Controls.Add(spnBinaYasi);
            layoutControl.Controls.Add(spnDeprem);
            layoutControl.Controls.Add(spnYas);
            layoutControl.Controls.Add(chkKronik);
            layoutControl.Controls.Add(dtBaslangic);
            layoutControl.Controls.Add(dtBitis);
            layoutControl.Controls.Add(cmbDurum);
            layoutControl.Controls.Add(lblPrim);
            layoutControl.Controls.Add(btnKaydet);
            layoutControl.Controls.Add(btnIptal);
            layoutControl.Dock = DockStyle.Fill;
            layoutControl.Location = new Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = Root;
            layoutControl.Size = new Size(460, 400);
            layoutControl.TabIndex = 0;
            // 
            // cmbTur
            // 
            cmbTur.Name = "cmbTur";
            cmbTur.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbTur.EditValueChanged += cmbTur_EditValueChanged;
            cmbTur.StyleController = layoutControl;
            cmbTur.TabIndex = 0;
            // 
            // lkpMusteri
            // 
            lkpMusteri.Name = "lkpMusteri";
            lkpMusteri.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpMusteri.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("AdSoyad", "Ad Soyad"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("TcKimlikNo", "TC Kimlik No") });
            lkpMusteri.Properties.DisplayMember = "AdSoyad";
            lkpMusteri.Properties.ValueMember = "Id";
            lkpMusteri.Properties.NullText = "Müşteri seçin";
            lkpMusteri.EditValueChanged += lkpMusteri_EditValueChanged;
            lkpMusteri.StyleController = layoutControl;
            lkpMusteri.TabIndex = 1;
            // 
            // lkpArac
            // 
            lkpArac.Name = "lkpArac";
            lkpArac.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpArac.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Plaka", "Plaka"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Marka", "Marka"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Model", "Model") });
            lkpArac.Properties.DisplayMember = "Plaka";
            lkpArac.Properties.ValueMember = "Id";
            lkpArac.Properties.NullText = "Önce müşteri, sonra araç seçin";
            lkpArac.EditValueChanged += Alan_EditValueChanged;
            lkpArac.StyleController = layoutControl;
            lkpArac.TabIndex = 2;
            // 
            // spnKademe
            // 
            spnKademe.Name = "spnKademe";
            spnKademe.Properties.IsFloatValue = false;
            spnKademe.Properties.MinValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnKademe.Properties.MaxValue = new decimal(new int[] { 5, 0, 0, 0 });
            spnKademe.EditValueChanged += Alan_EditValueChanged;
            spnKademe.StyleController = layoutControl;
            spnKademe.TabIndex = 3;
            // 
            // spnMetrekare
            // 
            spnMetrekare.Name = "spnMetrekare";
            spnMetrekare.Properties.IsFloatValue = false;
            spnMetrekare.Properties.MinValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnMetrekare.Properties.MaxValue = new decimal(new int[] { 10000, 0, 0, 0 });
            spnMetrekare.EditValueChanged += Alan_EditValueChanged;
            spnMetrekare.Properties.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            spnMetrekare.Value = new decimal(new int[] { 100, 0, 0, 0 });
            spnMetrekare.StyleController = layoutControl;
            spnMetrekare.TabIndex = 4;
            // 
            // spnBinaYasi
            // 
            spnBinaYasi.Name = "spnBinaYasi";
            spnBinaYasi.Properties.IsFloatValue = false;
            spnBinaYasi.Properties.MinValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnBinaYasi.Properties.MaxValue = new decimal(new int[] { 200, 0, 0, 0 });
            spnBinaYasi.EditValueChanged += Alan_EditValueChanged;
            spnBinaYasi.StyleController = layoutControl;
            spnBinaYasi.TabIndex = 5;
            // 
            // spnDeprem
            // 
            spnDeprem.Name = "spnDeprem";
            spnDeprem.Properties.IsFloatValue = false;
            spnDeprem.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnDeprem.Properties.MaxValue = new decimal(new int[] { 5, 0, 0, 0 });
            spnDeprem.EditValueChanged += Alan_EditValueChanged;
            spnDeprem.Value = new decimal(new int[] { 1, 0, 0, 0 });
            spnDeprem.StyleController = layoutControl;
            spnDeprem.TabIndex = 6;
            // 
            // spnYas
            // 
            spnYas.Name = "spnYas";
            spnYas.Properties.IsFloatValue = false;
            spnYas.Properties.MinValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnYas.Properties.MaxValue = new decimal(new int[] { 120, 0, 0, 0 });
            spnYas.EditValueChanged += Alan_EditValueChanged;
            spnYas.Value = new decimal(new int[] { 30, 0, 0, 0 });
            spnYas.StyleController = layoutControl;
            spnYas.TabIndex = 7;
            // 
            // chkKronik
            // 
            chkKronik.Name = "chkKronik";
            chkKronik.Properties.Caption = "Var";
            chkKronik.CheckedChanged += Alan_EditValueChanged;
            chkKronik.StyleController = layoutControl;
            chkKronik.TabIndex = 8;
            // 
            // dtBaslangic
            // 
            dtBaslangic.Name = "dtBaslangic";
            dtBaslangic.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtBaslangic.EditValueChanged += Alan_EditValueChanged;
            dtBaslangic.StyleController = layoutControl;
            dtBaslangic.TabIndex = 9;
            // 
            // dtBitis
            // 
            dtBitis.Name = "dtBitis";
            dtBitis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtBitis.EditValueChanged += Alan_EditValueChanged;
            dtBitis.StyleController = layoutControl;
            dtBitis.TabIndex = 10;
            // 
            // cmbDurum
            // 
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbDurum.StyleController = layoutControl;
            cmbDurum.TabIndex = 11;
            // 
            // lblPrim
            // 
            lblPrim.Name = "lblPrim";
            lblPrim.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPrim.Appearance.Options.UseFont = true;
            lblPrim.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblPrim.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblPrim.Text = "Hesaplanan Prim: -";
            lblPrim.StyleController = layoutControl;
            lblPrim.TabIndex = 12;
            // 
            // btnKaydet
            // 
            btnKaydet.Name = "btnKaydet";
            btnKaydet.StyleController = layoutControl;
            btnKaydet.TabIndex = 13;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnIptal
            // 
            btnIptal.Name = "btnIptal";
            btnIptal.StyleController = layoutControl;
            btnIptal.TabIndex = 14;
            btnIptal.Text = "İptal";
            btnIptal.Click += btnIptal_Click;
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
                lciTur, lciMusteri, lciArac, lciKademe, lciMetrekare, lciBinaYasi, lciDeprem, lciYas, lciKronik, lciBaslangic, lciBitis, lciDurum, lciPrim, bosluk, butonBoslugu, lciKaydet, lciIptal });
            Root.Name = "Root";
            Root.Size = new Size(460, 400);
            Root.TextVisible = false;
            // 
            // lciTur
            // 
            lciTur.Control = cmbTur;
            lciTur.Location = new Point(0, 0);
            lciTur.Name = "lciTur";
            lciTur.Size = new Size(440, 24);
            lciTur.Text = "Poliçe Türü";
            // 
            // lciMusteri
            // 
            lciMusteri.Control = lkpMusteri;
            lciMusteri.Location = new Point(0, 24);
            lciMusteri.Name = "lciMusteri";
            lciMusteri.Size = new Size(440, 24);
            lciMusteri.Text = "Müşteri";
            // 
            // lciArac
            // 
            lciArac.Control = lkpArac;
            lciArac.Location = new Point(0, 48);
            lciArac.Name = "lciArac";
            lciArac.Size = new Size(440, 24);
            lciArac.Text = "Araç";
            // 
            // lciKademe
            // 
            lciKademe.Control = spnKademe;
            lciKademe.Location = new Point(0, 72);
            lciKademe.Name = "lciKademe";
            lciKademe.Size = new Size(440, 24);
            lciKademe.Text = "Hasarsızlık Kademesi (0-5)";
            // 
            // lciMetrekare
            // 
            lciMetrekare.Control = spnMetrekare;
            lciMetrekare.Location = new Point(0, 96);
            lciMetrekare.Name = "lciMetrekare";
            lciMetrekare.Size = new Size(440, 24);
            lciMetrekare.Text = "Metrekare";
            // 
            // lciBinaYasi
            // 
            lciBinaYasi.Control = spnBinaYasi;
            lciBinaYasi.Location = new Point(0, 120);
            lciBinaYasi.Name = "lciBinaYasi";
            lciBinaYasi.Size = new Size(440, 24);
            lciBinaYasi.Text = "Bina Yaşı";
            // 
            // lciDeprem
            // 
            lciDeprem.Control = spnDeprem;
            lciDeprem.Location = new Point(0, 144);
            lciDeprem.Name = "lciDeprem";
            lciDeprem.Size = new Size(440, 24);
            lciDeprem.Text = "Deprem Bölgesi (1-5)";
            // 
            // lciYas
            // 
            lciYas.Control = spnYas;
            lciYas.Location = new Point(0, 168);
            lciYas.Name = "lciYas";
            lciYas.Size = new Size(440, 24);
            lciYas.Text = "Sigortalı Yaşı";
            // 
            // lciKronik
            // 
            lciKronik.Control = chkKronik;
            lciKronik.Location = new Point(0, 192);
            lciKronik.Name = "lciKronik";
            lciKronik.Size = new Size(440, 24);
            lciKronik.Text = "Kronik Hastalık";
            // 
            // lciBaslangic
            // 
            lciBaslangic.Control = dtBaslangic;
            lciBaslangic.Location = new Point(0, 216);
            lciBaslangic.Name = "lciBaslangic";
            lciBaslangic.Size = new Size(440, 24);
            lciBaslangic.Text = "Başlangıç Tarihi";
            // 
            // lciBitis
            // 
            lciBitis.Control = dtBitis;
            lciBitis.Location = new Point(0, 240);
            lciBitis.Name = "lciBitis";
            lciBitis.Size = new Size(440, 24);
            lciBitis.Text = "Bitiş Tarihi";
            // 
            // lciDurum
            // 
            lciDurum.Control = cmbDurum;
            lciDurum.Location = new Point(0, 264);
            lciDurum.Name = "lciDurum";
            lciDurum.Size = new Size(440, 24);
            lciDurum.Text = "Durum";
            // 
            // lciPrim
            // 
            lciPrim.Control = lblPrim;
            lciPrim.Location = new Point(0, 288);
            lciPrim.Name = "lciPrim";
            lciPrim.Size = new Size(440, 44);
            lciPrim.TextVisible = false;
            // 
            // bosluk
            // 
            bosluk.Location = new Point(0, 332);
            bosluk.Name = "bosluk";
            bosluk.Size = new Size(440, 18);
            // 
            // butonBoslugu
            // 
            butonBoslugu.Location = new Point(0, 350);
            butonBoslugu.Name = "butonBoslugu";
            butonBoslugu.Size = new Size(240, 30);
            // 
            // lciKaydet
            // 
            lciKaydet.Control = btnKaydet;
            lciKaydet.Location = new Point(240, 350);
            lciKaydet.Name = "lciKaydet";
            lciKaydet.Size = new Size(100, 30);
            lciKaydet.TextVisible = false;
            // 
            // lciIptal
            // 
            lciIptal.Control = btnIptal;
            lciIptal.Location = new Point(340, 350);
            lciIptal.Name = "lciIptal";
            lciIptal.Size = new Size(100, 30);
            lciIptal.TextVisible = false;
            // 
            // PoliceDuzenleForm
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(460, 500);
            Controls.Add(layoutControl);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PoliceDuzenleForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Poliçe";
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpMusteri.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpArac.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnKademe.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnMetrekare.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnBinaYasi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnDeprem.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnYas.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkKronik.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtBaslangic.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtBitis.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciTur).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciMusteri).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciArac).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciKademe).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciMetrekare).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciBinaYasi).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciDeprem).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciYas).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciKronik).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciBaslangic).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciBitis).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciDurum).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciPrim).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciKaydet).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciIptal).EndInit();
            ((System.ComponentModel.ISupportInitialize)bosluk).EndInit();
            ((System.ComponentModel.ISupportInitialize)butonBoslugu).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbTur;
        private DevExpress.XtraEditors.LookUpEdit lkpMusteri;
        private DevExpress.XtraEditors.LookUpEdit lkpArac;
        private DevExpress.XtraEditors.SpinEdit spnKademe;
        private DevExpress.XtraEditors.SpinEdit spnMetrekare;
        private DevExpress.XtraEditors.SpinEdit spnBinaYasi;
        private DevExpress.XtraEditors.SpinEdit spnDeprem;
        private DevExpress.XtraEditors.SpinEdit spnYas;
        private DevExpress.XtraEditors.CheckEdit chkKronik;
        private DevExpress.XtraEditors.DateEdit dtBaslangic;
        private DevExpress.XtraEditors.DateEdit dtBitis;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbDurum;
        private DevExpress.XtraEditors.LabelControl lblPrim;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
        private DevExpress.XtraLayout.LayoutControlItem lciTur;
        private DevExpress.XtraLayout.LayoutControlItem lciMusteri;
        private DevExpress.XtraLayout.LayoutControlItem lciArac;
        private DevExpress.XtraLayout.LayoutControlItem lciKademe;
        private DevExpress.XtraLayout.LayoutControlItem lciMetrekare;
        private DevExpress.XtraLayout.LayoutControlItem lciBinaYasi;
        private DevExpress.XtraLayout.LayoutControlItem lciDeprem;
        private DevExpress.XtraLayout.LayoutControlItem lciYas;
        private DevExpress.XtraLayout.LayoutControlItem lciKronik;
        private DevExpress.XtraLayout.LayoutControlItem lciBaslangic;
        private DevExpress.XtraLayout.LayoutControlItem lciBitis;
        private DevExpress.XtraLayout.LayoutControlItem lciDurum;
        private DevExpress.XtraLayout.LayoutControlItem lciPrim;
        private DevExpress.XtraLayout.LayoutControlItem lciKaydet;
        private DevExpress.XtraLayout.LayoutControlItem lciIptal;
        private DevExpress.XtraLayout.EmptySpaceItem bosluk;
        private DevExpress.XtraLayout.EmptySpaceItem butonBoslugu;
    }
}
