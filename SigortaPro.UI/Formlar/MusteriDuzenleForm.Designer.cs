namespace SigortaPro.UI.Formlar
{
    partial class MusteriDuzenleForm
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
            txtAd = new DevExpress.XtraEditors.TextEdit();
            txtSoyad = new DevExpress.XtraEditors.TextEdit();
            txtTcKimlikNo = new DevExpress.XtraEditors.TextEdit();
            txtTelefon = new DevExpress.XtraEditors.TextEdit();
            txtEposta = new DevExpress.XtraEditors.TextEdit();
            memoAdres = new DevExpress.XtraEditors.MemoEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnIptal = new DevExpress.XtraEditors.SimpleButton();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            lciAd = new DevExpress.XtraLayout.LayoutControlItem();
            lciSoyad = new DevExpress.XtraLayout.LayoutControlItem();
            lciTcKimlikNo = new DevExpress.XtraLayout.LayoutControlItem();
            lciTelefon = new DevExpress.XtraLayout.LayoutControlItem();
            lciEposta = new DevExpress.XtraLayout.LayoutControlItem();
            lciAdres = new DevExpress.XtraLayout.LayoutControlItem();
            bosluk = new DevExpress.XtraLayout.EmptySpaceItem();
            butonBoslugu = new DevExpress.XtraLayout.EmptySpaceItem();
            lciKaydet = new DevExpress.XtraLayout.LayoutControlItem();
            lciIptal = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
            layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTcKimlikNo.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtEposta.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoAdres.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciAd).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciSoyad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciTcKimlikNo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciTelefon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciEposta).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciAdres).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bosluk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)butonBoslugu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciKaydet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lciIptal).BeginInit();
            SuspendLayout();
            // 
            // layoutControl
            // 
            layoutControl.Controls.Add(txtAd);
            layoutControl.Controls.Add(txtSoyad);
            layoutControl.Controls.Add(txtTcKimlikNo);
            layoutControl.Controls.Add(txtTelefon);
            layoutControl.Controls.Add(txtEposta);
            layoutControl.Controls.Add(memoAdres);
            layoutControl.Controls.Add(btnKaydet);
            layoutControl.Controls.Add(btnIptal);
            layoutControl.Dock = DockStyle.Fill;
            layoutControl.Location = new Point(0, 0);
            layoutControl.Name = "layoutControl";
            layoutControl.Root = Root;
            layoutControl.Size = new Size(460, 330);
            layoutControl.TabIndex = 0;
            // 
            // txtAd
            // 
            txtAd.Name = "txtAd";
            txtAd.Properties.MaxLength = 50;
            txtAd.StyleController = layoutControl;
            txtAd.TabIndex = 0;
            // 
            // txtSoyad
            // 
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Properties.MaxLength = 50;
            txtSoyad.StyleController = layoutControl;
            txtSoyad.TabIndex = 1;
            // 
            // txtTcKimlikNo
            // 
            txtTcKimlikNo.Name = "txtTcKimlikNo";
            txtTcKimlikNo.Properties.MaxLength = 11;
            txtTcKimlikNo.Properties.NullValuePrompt = "11 haneli";
            txtTcKimlikNo.StyleController = layoutControl;
            txtTcKimlikNo.TabIndex = 2;
            // 
            // txtTelefon
            // 
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Properties.MaxLength = 11;
            txtTelefon.Properties.NullValuePrompt = "05XXXXXXXXX";
            txtTelefon.StyleController = layoutControl;
            txtTelefon.TabIndex = 3;
            // 
            // txtEposta
            // 
            txtEposta.Name = "txtEposta";
            txtEposta.Properties.MaxLength = 100;
            txtEposta.Properties.NullValuePrompt = "İsteğe bağlı";
            txtEposta.StyleController = layoutControl;
            txtEposta.TabIndex = 4;
            // 
            // memoAdres
            // 
            memoAdres.Name = "memoAdres";
            memoAdres.Properties.MaxLength = 250;
            memoAdres.Properties.NullValuePrompt = "İsteğe bağlı";
            memoAdres.StyleController = layoutControl;
            memoAdres.TabIndex = 5;
            // 
            // btnKaydet
            // 
            btnKaydet.Name = "btnKaydet";
            btnKaydet.StyleController = layoutControl;
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnIptal
            // 
            btnIptal.Name = "btnIptal";
            btnIptal.StyleController = layoutControl;
            btnIptal.TabIndex = 7;
            btnIptal.Text = "İptal";
            btnIptal.Click += btnIptal_Click;
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
                lciAd, lciSoyad, lciTcKimlikNo, lciTelefon, lciEposta, lciAdres,
                bosluk, butonBoslugu, lciKaydet, lciIptal });
            Root.Name = "Root";
            Root.Size = new Size(460, 330);
            Root.TextVisible = false;
            // 
            // lciAd
            // 
            lciAd.Control = txtAd;
            lciAd.Location = new Point(0, 0);
            lciAd.Name = "lciAd";
            lciAd.Size = new Size(440, 24);
            lciAd.Text = "Ad";
            // 
            // lciSoyad
            // 
            lciSoyad.Control = txtSoyad;
            lciSoyad.Location = new Point(0, 24);
            lciSoyad.Name = "lciSoyad";
            lciSoyad.Size = new Size(440, 24);
            lciSoyad.Text = "Soyad";
            // 
            // lciTcKimlikNo
            // 
            lciTcKimlikNo.Control = txtTcKimlikNo;
            lciTcKimlikNo.Location = new Point(0, 48);
            lciTcKimlikNo.Name = "lciTcKimlikNo";
            lciTcKimlikNo.Size = new Size(440, 24);
            lciTcKimlikNo.Text = "TC Kimlik No";
            // 
            // lciTelefon
            // 
            lciTelefon.Control = txtTelefon;
            lciTelefon.Location = new Point(0, 72);
            lciTelefon.Name = "lciTelefon";
            lciTelefon.Size = new Size(440, 24);
            lciTelefon.Text = "Telefon";
            // 
            // lciEposta
            // 
            lciEposta.Control = txtEposta;
            lciEposta.Location = new Point(0, 96);
            lciEposta.Name = "lciEposta";
            lciEposta.Size = new Size(440, 24);
            lciEposta.Text = "E-posta";
            // 
            // lciAdres
            // 
            lciAdres.Control = memoAdres;
            lciAdres.Location = new Point(0, 120);
            lciAdres.Name = "lciAdres";
            lciAdres.Size = new Size(440, 80);
            lciAdres.Text = "Adres";
            // 
            // bosluk
            // 
            bosluk.Location = new Point(0, 200);
            bosluk.Name = "bosluk";
            bosluk.Size = new Size(440, 80);
            // 
            // butonBoslugu
            // 
            butonBoslugu.Location = new Point(0, 280);
            butonBoslugu.Name = "butonBoslugu";
            butonBoslugu.Size = new Size(240, 30);
            // 
            // lciKaydet
            // 
            lciKaydet.Control = btnKaydet;
            lciKaydet.Location = new Point(240, 280);
            lciKaydet.Name = "lciKaydet";
            lciKaydet.Size = new Size(100, 30);
            lciKaydet.TextVisible = false;
            // 
            // lciIptal
            // 
            lciIptal.Control = btnIptal;
            lciIptal.Location = new Point(340, 280);
            lciIptal.Name = "lciIptal";
            lciIptal.Size = new Size(100, 30);
            lciIptal.TextVisible = false;
            // 
            // MusteriDuzenleForm
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(460, 330);
            Controls.Add(layoutControl);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MusteriDuzenleForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Müşteri";
            ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
            layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTcKimlikNo.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtEposta.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoAdres.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciAd).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciSoyad).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciTcKimlikNo).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciTelefon).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciEposta).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciAdres).EndInit();
            ((System.ComponentModel.ISupportInitialize)bosluk).EndInit();
            ((System.ComponentModel.ISupportInitialize)butonBoslugu).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciKaydet).EndInit();
            ((System.ComponentModel.ISupportInitialize)lciIptal).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.TextEdit txtSoyad;
        private DevExpress.XtraEditors.TextEdit txtTcKimlikNo;
        private DevExpress.XtraEditors.TextEdit txtTelefon;
        private DevExpress.XtraEditors.TextEdit txtEposta;
        private DevExpress.XtraEditors.MemoEdit memoAdres;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
        private DevExpress.XtraLayout.LayoutControlItem lciAd;
        private DevExpress.XtraLayout.LayoutControlItem lciSoyad;
        private DevExpress.XtraLayout.LayoutControlItem lciTcKimlikNo;
        private DevExpress.XtraLayout.LayoutControlItem lciTelefon;
        private DevExpress.XtraLayout.LayoutControlItem lciEposta;
        private DevExpress.XtraLayout.LayoutControlItem lciAdres;
        private DevExpress.XtraLayout.EmptySpaceItem bosluk;
        private DevExpress.XtraLayout.EmptySpaceItem butonBoslugu;
        private DevExpress.XtraLayout.LayoutControlItem lciKaydet;
        private DevExpress.XtraLayout.LayoutControlItem lciIptal;
    }
}
