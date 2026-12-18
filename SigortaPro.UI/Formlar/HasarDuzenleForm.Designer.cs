namespace SigortaPro.UI.Formlar
{
    partial class HasarDuzenleForm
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
            lkpPolice = new DevExpress.XtraEditors.LookUpEdit();
            dtTarih = new DevExpress.XtraEditors.DateEdit();
            memoAciklama = new DevExpress.XtraEditors.MemoEdit();
            spnTutar = new DevExpress.XtraEditors.SpinEdit();
            cmbDurum = new DevExpress.XtraEditors.ImageComboBoxEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnIptal = new DevExpress.XtraEditors.SimpleButton();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            lciPolice = new DevExpress.XtraLayout.LayoutControlItem();
            lciTarih = new DevExpress.XtraLayout.LayoutControlItem();
            lciAciklama = new DevExpress.XtraLayout.LayoutControlItem();
            lciTutar = new DevExpress.XtraLayout.LayoutControlItem();
            lciDurum = new DevExpress.XtraLayout.LayoutControlItem();
            lciKaydet = new DevExpress.XtraLayout.LayoutControlItem();
            lciIptal = new DevExpress.XtraLayout.LayoutControlItem();
            bosluk = new DevExpress.XtraLayout.EmptySpaceItem();
            butonBoslugu = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lkpPolice.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoAciklama.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnTutar.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciPolice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciTarih).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciAciklama).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciTutar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciDurum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciKaydet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciIptal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bosluk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)butonBoslugu).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.Controls.Add(lkpPolice);
            layoutControl.Controls.Add(dtTarih);
            layoutControl.Controls.Add(memoAciklama);
            layoutControl.Controls.Add(spnTutar);
            layoutControl.Controls.Add(cmbDurum);
            layoutControl.Controls.Add(btnKaydet);
            layoutControl.Controls.Add(btnIptal);
            layoutControl.Dock = DockStyle.Fill;
            layoutControl.Location = new Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = Root;
            layoutControl.Size = new Size(480, 320);
            layoutControl.TabIndex = 0;
            // 
            // lkpPolice
            // 
            lkpPolice.Name = "lkpPolice";
            lkpPolice.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpPolice.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PoliceNo", "Poliçe No"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Tur", "Tür"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Musteri", "Müşteri") });
            lkpPolice.Properties.DisplayMember = "PoliceNo";
            lkpPolice.Properties.ValueMember = "Id";
            lkpPolice.Properties.NullText = "Poliçe seçin";
            lkpPolice.Properties.PopupWidth = 420;
            lkpPolice.StyleController = layoutControl;
            lkpPolice.TabIndex = 0;
            // 
            // dtTarih
            // 
            dtTarih.Name = "dtTarih";
            dtTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtTarih.StyleController = layoutControl;
            dtTarih.TabIndex = 1;
            // 
            // memoAciklama
            // 
            memoAciklama.Name = "memoAciklama";
            memoAciklama.Properties.MaxLength = 2000;
            memoAciklama.Properties.NullValuePrompt = "Hasarın nasıl olduğunu ayrıntılı yazın (en az 20 karakter)";
            memoAciklama.EditValueChanged += memoAciklama_EditValueChanged;
            memoAciklama.StyleController = layoutControl;
            memoAciklama.TabIndex = 2;
            // 
            // spnTutar
            // 
            spnTutar.Name = "spnTutar";
            spnTutar.Properties.DisplayFormat.FormatString = "n2";
            spnTutar.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            spnTutar.Properties.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            spnTutar.Properties.MaxValue = new decimal(new int[] { 100000000, 0, 0, 0 });
            spnTutar.StyleController = layoutControl;
            spnTutar.TabIndex = 3;
            // 
            // cmbDurum
            // 
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbDurum.StyleController = layoutControl;
            cmbDurum.TabIndex = 4;
            // 
            // btnKaydet
            // 
            btnKaydet.Name = "btnKaydet";
            btnKaydet.StyleController = layoutControl;
            btnKaydet.TabIndex = 5;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnIptal
            // 
            btnIptal.Name = "btnIptal";
            btnIptal.StyleController = layoutControl;
            btnIptal.TabIndex = 6;
            btnIptal.Text = "İptal";
            btnIptal.Click += btnIptal_Click;
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
                lciPolice, lciTarih, lciAciklama, lciTutar, lciDurum, bosluk, butonBoslugu, lciKaydet, lciIptal });
            Root.Name = "Root";
            Root.Size = new Size(480, 320);
            Root.TextVisible = false;
            // 
            // lciPolice
            // 
            lciPolice.Control = lkpPolice;
            lciPolice.Location = new Point(0, 0);
            lciPolice.Name = "lciPolice";
            lciPolice.Size = new Size(460, 24);
            lciPolice.Text = "Poliçe";
            // 
            // lciTarih
            // 
            lciTarih.Control = dtTarih;
            lciTarih.Location = new Point(0, 24);
            lciTarih.Name = "lciTarih";
            lciTarih.Size = new Size(460, 24);
            lciTarih.Text = "Hasar Tarihi";
            // 
            // lciAciklama
            // 
            lciAciklama.Control = memoAciklama;
            lciAciklama.Location = new Point(0, 48);
            lciAciklama.Name = "lciAciklama";
            lciAciklama.Size = new Size(460, 110);
            lciAciklama.Text = "Açıklama";
            lciAciklama.TextLocation = DevExpress.Utils.Locations.Top;
            // 
            // lciTutar
            // 
            lciTutar.Control = spnTutar;
            lciTutar.Location = new Point(0, 158);
            lciTutar.Name = "lciTutar";
            lciTutar.Size = new Size(460, 24);
            lciTutar.Text = "Tahmini Tutar (TL)";
            // 
            // lciDurum
            // 
            lciDurum.Control = cmbDurum;
            lciDurum.Location = new Point(0, 182);
            lciDurum.Name = "lciDurum";
            lciDurum.Size = new Size(460, 24);
            lciDurum.Text = "Durum";
            // 
            // bosluk
            // 
            bosluk.Location = new Point(0, 206);
            bosluk.Name = "bosluk";
            bosluk.Size = new Size(460, 64);
            // 
            // butonBoslugu
            // 
            butonBoslugu.Location = new Point(0, 270);
            butonBoslugu.Name = "butonBoslugu";
            butonBoslugu.Size = new Size(260, 30);
            // 
            // lciKaydet
            // 
            lciKaydet.Control = btnKaydet;
            lciKaydet.Location = new Point(260, 270);
            lciKaydet.Name = "lciKaydet";
            lciKaydet.Size = new Size(100, 30);
            lciKaydet.TextVisible = false;
            // 
            // lciIptal
            // 
            lciIptal.Control = btnIptal;
            lciIptal.Location = new Point(360, 270);
            lciIptal.Name = "lciIptal";
            lciIptal.Size = new Size(100, 30);
            lciIptal.TextVisible = false;
            // 
            // HasarDuzenleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(480, 420);
            Controls.Add(layoutControl);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "HasarDuzenleForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Hasar Dosyası";
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)lkpPolice.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoAciklama.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnTutar.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbDurum.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciPolice).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciTarih).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciAciklama).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciTutar).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciDurum).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciKaydet).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciIptal).EndInit();
            ((System.ComponentModel.ISupportInitialize)bosluk).EndInit();
            ((System.ComponentModel.ISupportInitialize)butonBoslugu).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.LookUpEdit lkpPolice;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.MemoEdit memoAciklama;
        private DevExpress.XtraEditors.SpinEdit spnTutar;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbDurum;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
        private DevExpress.XtraLayout.LayoutControlItem lciPolice;
        private DevExpress.XtraLayout.LayoutControlItem lciTarih;
        private DevExpress.XtraLayout.LayoutControlItem lciAciklama;
        private DevExpress.XtraLayout.LayoutControlItem lciTutar;
        private DevExpress.XtraLayout.LayoutControlItem lciDurum;
        private DevExpress.XtraLayout.LayoutControlItem lciKaydet;
        private DevExpress.XtraLayout.LayoutControlItem lciIptal;
        private DevExpress.XtraLayout.EmptySpaceItem bosluk;
        private DevExpress.XtraLayout.EmptySpaceItem butonBoslugu;
    }
}
