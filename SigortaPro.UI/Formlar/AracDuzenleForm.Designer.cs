namespace SigortaPro.UI.Formlar
{
    partial class AracDuzenleForm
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
            lkpMusteri = new DevExpress.XtraEditors.LookUpEdit();
            txtPlaka = new DevExpress.XtraEditors.TextEdit();
            txtMarka = new DevExpress.XtraEditors.TextEdit();
            txtModel = new DevExpress.XtraEditors.TextEdit();
            spnYil = new DevExpress.XtraEditors.SpinEdit();
            cmbAracTipi = new DevExpress.XtraEditors.ImageComboBoxEdit();
            spnDeger = new DevExpress.XtraEditors.SpinEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnIptal = new DevExpress.XtraEditors.SimpleButton();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            lciMusteri = new DevExpress.XtraLayout.LayoutControlItem();
            lciPlaka = new DevExpress.XtraLayout.LayoutControlItem();
            lciMarka = new DevExpress.XtraLayout.LayoutControlItem();
            lciModel = new DevExpress.XtraLayout.LayoutControlItem();
            lciYil = new DevExpress.XtraLayout.LayoutControlItem();
            lciAracTipi = new DevExpress.XtraLayout.LayoutControlItem();
            lciDeger = new DevExpress.XtraLayout.LayoutControlItem();
            bosluk = new DevExpress.XtraLayout.EmptySpaceItem();
            butonBoslugu = new DevExpress.XtraLayout.EmptySpaceItem();
            lciKaydet = new DevExpress.XtraLayout.LayoutControlItem();
            lciIptal = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lkpMusteri.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPlaka.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtMarka.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtModel.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnYil.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbAracTipi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnDeger.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciMusteri).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciPlaka).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciMarka).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciModel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciYil).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciAracTipi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciDeger).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bosluk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)butonBoslugu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciKaydet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciIptal).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.Controls.Add(lkpMusteri);
            layoutControl.Controls.Add(txtPlaka);
            layoutControl.Controls.Add(txtMarka);
            layoutControl.Controls.Add(txtModel);
            layoutControl.Controls.Add(spnYil);
            layoutControl.Controls.Add(cmbAracTipi);
            layoutControl.Controls.Add(spnDeger);
            layoutControl.Controls.Add(btnKaydet);
            layoutControl.Controls.Add(btnIptal);
            layoutControl.Dock = DockStyle.Fill;
            layoutControl.Location = new Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = Root;
            layoutControl.Size = new Size(460, 300);
            layoutControl.TabIndex = 0;
            // 
            // lkpMusteri
            // 
            lkpMusteri.Name = "lkpMusteri";
            lkpMusteri.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpMusteri.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo("AdSoyad", "Ad Soyad"),
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo("TcKimlikNo", "TC Kimlik No") });
            lkpMusteri.Properties.DisplayMember = "AdSoyad";
            lkpMusteri.Properties.ValueMember = "Id";
            lkpMusteri.Properties.NullText = "Müşteri seçin";
            lkpMusteri.StyleController = layoutControl;
            lkpMusteri.TabIndex = 0;
            // 
            // txtPlaka
            // 
            txtPlaka.Name = "txtPlaka";
            txtPlaka.Properties.CharacterCasing = CharacterCasing.Upper;
            txtPlaka.Properties.MaxLength = 12;
            txtPlaka.Properties.NullValuePrompt = "Örnek: 34ABC123";
            txtPlaka.StyleController = layoutControl;
            txtPlaka.TabIndex = 1;
            // 
            // txtMarka
            // 
            txtMarka.Name = "txtMarka";
            txtMarka.Properties.MaxLength = 50;
            txtMarka.StyleController = layoutControl;
            txtMarka.TabIndex = 2;
            // 
            // txtModel
            // 
            txtModel.Name = "txtModel";
            txtModel.Properties.MaxLength = 50;
            txtModel.StyleController = layoutControl;
            txtModel.TabIndex = 3;
            // 
            // spnYil
            // 
            spnYil.Name = "spnYil";
            spnYil.Properties.IsFloatValue = false;
            spnYil.Properties.MinValue = new decimal(new int[] { 1900, 0, 0, 0 });
            spnYil.Properties.MaxValue = new decimal(new int[] { 2100, 0, 0, 0 });
            spnYil.StyleController = layoutControl;
            spnYil.TabIndex = 4;
            // 
            // cmbAracTipi
            // 
            cmbAracTipi.Name = "cmbAracTipi";
            cmbAracTipi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbAracTipi.StyleController = layoutControl;
            cmbAracTipi.TabIndex = 5;
            // 
            // spnDeger
            // 
            spnDeger.Name = "spnDeger";
            spnDeger.Properties.DisplayFormat.FormatString = "n2";
            spnDeger.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            spnDeger.Properties.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            spnDeger.Properties.MaxValue = new decimal(new int[] { 100000000, 0, 0, 0 });
            spnDeger.StyleController = layoutControl;
            spnDeger.TabIndex = 6;
            // 
            // btnKaydet
            // 
            btnKaydet.Name = "btnKaydet";
            btnKaydet.StyleController = layoutControl;
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnIptal
            // 
            btnIptal.Name = "btnIptal";
            btnIptal.StyleController = layoutControl;
            btnIptal.TabIndex = 8;
            btnIptal.Text = "İptal";
            btnIptal.Click += btnIptal_Click;
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
                lciMusteri, lciPlaka, lciMarka, lciModel, lciYil, lciAracTipi, lciDeger,
                bosluk, butonBoslugu, lciKaydet, lciIptal });
            Root.Name = "Root";
            Root.Size = new Size(460, 300);
            Root.TextVisible = false;
            // 
            // lciMusteri
            // 
            lciMusteri.Control = lkpMusteri;
            lciMusteri.Location = new Point(0, 0);
            lciMusteri.Name = "lciMusteri";
            lciMusteri.Size = new Size(440, 24);
            lciMusteri.Text = "Sahibi (Müşteri)";
            // 
            // lciPlaka
            // 
            lciPlaka.Control = txtPlaka;
            lciPlaka.Location = new Point(0, 24);
            lciPlaka.Name = "lciPlaka";
            lciPlaka.Size = new Size(440, 24);
            lciPlaka.Text = "Plaka";
            // 
            // lciMarka
            // 
            lciMarka.Control = txtMarka;
            lciMarka.Location = new Point(0, 48);
            lciMarka.Name = "lciMarka";
            lciMarka.Size = new Size(440, 24);
            lciMarka.Text = "Marka";
            // 
            // lciModel
            // 
            lciModel.Control = txtModel;
            lciModel.Location = new Point(0, 72);
            lciModel.Name = "lciModel";
            lciModel.Size = new Size(440, 24);
            lciModel.Text = "Model";
            // 
            // lciYil
            // 
            lciYil.Control = spnYil;
            lciYil.Location = new Point(0, 96);
            lciYil.Name = "lciYil";
            lciYil.Size = new Size(440, 24);
            lciYil.Text = "Model Yılı";
            // 
            // lciAracTipi
            // 
            lciAracTipi.Control = cmbAracTipi;
            lciAracTipi.Location = new Point(0, 120);
            lciAracTipi.Name = "lciAracTipi";
            lciAracTipi.Size = new Size(440, 24);
            lciAracTipi.Text = "Araç Tipi";
            // 
            // lciDeger
            // 
            lciDeger.Control = spnDeger;
            lciDeger.Location = new Point(0, 144);
            lciDeger.Name = "lciDeger";
            lciDeger.Size = new Size(440, 24);
            lciDeger.Text = "Araç Değeri (TL)";
            // 
            // bosluk
            // 
            bosluk.Location = new Point(0, 168);
            bosluk.Name = "bosluk";
            bosluk.Size = new Size(440, 82);
            // 
            // butonBoslugu
            // 
            butonBoslugu.Location = new Point(0, 250);
            butonBoslugu.Name = "butonBoslugu";
            butonBoslugu.Size = new Size(240, 30);
            // 
            // lciKaydet
            // 
            lciKaydet.Control = btnKaydet;
            lciKaydet.Location = new Point(240, 250);
            lciKaydet.Name = "lciKaydet";
            lciKaydet.Size = new Size(100, 30);
            lciKaydet.TextVisible = false;
            // 
            // lciIptal
            // 
            lciIptal.Control = btnIptal;
            lciIptal.Location = new Point(340, 250);
            lciIptal.Name = "lciIptal";
            lciIptal.Size = new Size(100, 30);
            lciIptal.TextVisible = false;
            // 
            // AracDuzenleForm
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(460, 360);
            Controls.Add(layoutControl);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AracDuzenleForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Araç";
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)lkpMusteri.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPlaka.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtMarka.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtModel.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnYil.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbAracTipi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnDeger.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciMusteri).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciPlaka).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciMarka).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciModel).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciYil).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciAracTipi).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciDeger).EndInit();
            ((System.ComponentModel.ISupportInitialize)bosluk).EndInit();
            ((System.ComponentModel.ISupportInitialize)butonBoslugu).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciKaydet).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciIptal).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.LookUpEdit lkpMusteri;
        private DevExpress.XtraEditors.TextEdit txtPlaka;
        private DevExpress.XtraEditors.TextEdit txtMarka;
        private DevExpress.XtraEditors.TextEdit txtModel;
        private DevExpress.XtraEditors.SpinEdit spnYil;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbAracTipi;
        private DevExpress.XtraEditors.SpinEdit spnDeger;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
        private DevExpress.XtraLayout.LayoutControlItem lciMusteri;
        private DevExpress.XtraLayout.LayoutControlItem lciPlaka;
        private DevExpress.XtraLayout.LayoutControlItem lciMarka;
        private DevExpress.XtraLayout.LayoutControlItem lciModel;
        private DevExpress.XtraLayout.LayoutControlItem lciYil;
        private DevExpress.XtraLayout.LayoutControlItem lciAracTipi;
        private DevExpress.XtraLayout.LayoutControlItem lciDeger;
        private DevExpress.XtraLayout.EmptySpaceItem bosluk;
        private DevExpress.XtraLayout.EmptySpaceItem butonBoslugu;
        private DevExpress.XtraLayout.LayoutControlItem lciKaydet;
        private DevExpress.XtraLayout.LayoutControlItem lciIptal;
    }
}
