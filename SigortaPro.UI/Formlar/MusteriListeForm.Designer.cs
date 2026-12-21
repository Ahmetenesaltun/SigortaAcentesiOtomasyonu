namespace SigortaPro.UI.Formlar
{
    partial class MusteriListeForm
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
            pnlButonlar = new DevExpress.XtraEditors.PanelControl();
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            btnYenile = new DevExpress.XtraEditors.SimpleButton();
            btnExcel = new DevExpress.XtraEditors.SimpleButton();
            gridMusteriler = new DevExpress.XtraGrid.GridControl();
            gridViewMusteriler = new DevExpress.XtraGrid.Views.Grid.GridView();
            colAd = new DevExpress.XtraGrid.Columns.GridColumn();
            colSoyad = new DevExpress.XtraGrid.Columns.GridColumn();
            colTcKimlikNo = new DevExpress.XtraGrid.Columns.GridColumn();
            colTelefon = new DevExpress.XtraGrid.Columns.GridColumn();
            colEposta = new DevExpress.XtraGrid.Columns.GridColumn();
            colAdres = new DevExpress.XtraGrid.Columns.GridColumn();
            colKayitTarihi = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).BeginInit();
            pnlButonlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridMusteriler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewMusteriler).BeginInit();
            SuspendLayout();
            // 
            // pnlButonlar
            // 
            pnlButonlar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlButonlar.Controls.Add(btnExcel);
            pnlButonlar.Controls.Add(btnYenile);
            pnlButonlar.Controls.Add(btnSil);
            pnlButonlar.Controls.Add(btnDuzenle);
            pnlButonlar.Controls.Add(btnYeni);
            pnlButonlar.Dock = DockStyle.Top;
            pnlButonlar.Location = new Point(0, 0);
            pnlButonlar.Name = "pnlButonlar";
            pnlButonlar.Size = new Size(900, 46);
            pnlButonlar.TabIndex = 0;
            // 
            // btnYeni
            // 
            btnYeni.Location = new Point(10, 8);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(110, 30);
            btnYeni.TabIndex = 0;
            btnYeni.Text = "Yeni Müşteri";
            btnYeni.Click += btnYeni_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Location = new Point(128, 8);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(110, 30);
            btnDuzenle.TabIndex = 1;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(246, 8);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(110, 30);
            btnSil.TabIndex = 2;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // btnYenile
            // 
            btnYenile.Location = new Point(364, 8);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(110, 30);
            btnYenile.TabIndex = 3;
            btnYenile.Text = "Yenile";
            btnYenile.Click += btnYenile_Click;
            // 
            // btnExcel
            // 
            btnExcel.Location = new Point(482, 8);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(120, 30);
            btnExcel.TabIndex = 20;
            btnExcel.Text = "Excel'e Aktar";
            btnExcel.Click += btnExcel_Click;
            // 
            // gridMusteriler
            // 
            gridMusteriler.Dock = DockStyle.Fill;
            gridMusteriler.Location = new Point(0, 46);
            gridMusteriler.MainView = gridViewMusteriler;
            gridMusteriler.Name = "gridMusteriler";
            gridMusteriler.Size = new Size(900, 454);
            gridMusteriler.TabIndex = 1;
            gridMusteriler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewMusteriler });
            // 
            // gridViewMusteriler
            // 
            gridViewMusteriler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                colAd, colSoyad, colTcKimlikNo, colTelefon, colEposta, colAdres, colKayitTarihi });
            gridViewMusteriler.GridControl = gridMusteriler;
            gridViewMusteriler.Name = "gridViewMusteriler";
            gridViewMusteriler.OptionsBehavior.Editable = false;          // Tabloda doğrudan düzenleme yok
            gridViewMusteriler.OptionsDetail.EnableMasterViewMode = false; // Araç/poliçe alt tablosu açılmasın
            gridViewMusteriler.OptionsFind.AlwaysVisible = true;         // Üstte arama kutusu
            gridViewMusteriler.OptionsFind.FindNullPrompt = "Ad, soyad, TC veya telefon ile ara...";
            gridViewMusteriler.OptionsView.ShowGroupPanel = false;
            gridViewMusteriler.DoubleClick += gridViewMusteriler_DoubleClick;
            // 
            // colAd
            // 
            colAd.Caption = "Ad";
            colAd.FieldName = "Ad";
            colAd.Name = "colAd";
            colAd.Visible = true;
            colAd.VisibleIndex = 0;
            // 
            // colSoyad
            // 
            colSoyad.Caption = "Soyad";
            colSoyad.FieldName = "Soyad";
            colSoyad.Name = "colSoyad";
            colSoyad.Visible = true;
            colSoyad.VisibleIndex = 1;
            // 
            // colTcKimlikNo
            // 
            colTcKimlikNo.Caption = "TC Kimlik No";
            colTcKimlikNo.FieldName = "TcKimlikNo";
            colTcKimlikNo.Name = "colTcKimlikNo";
            colTcKimlikNo.Visible = true;
            colTcKimlikNo.VisibleIndex = 2;
            // 
            // colTelefon
            // 
            colTelefon.Caption = "Telefon";
            colTelefon.FieldName = "Telefon";
            colTelefon.Name = "colTelefon";
            colTelefon.Visible = true;
            colTelefon.VisibleIndex = 3;
            // 
            // colEposta
            // 
            colEposta.Caption = "E-posta";
            colEposta.FieldName = "Eposta";
            colEposta.Name = "colEposta";
            colEposta.Visible = true;
            colEposta.VisibleIndex = 4;
            // 
            // colAdres
            // 
            colAdres.Caption = "Adres";
            colAdres.FieldName = "Adres";
            colAdres.Name = "colAdres";
            colAdres.Visible = true;
            colAdres.VisibleIndex = 5;
            // 
            // colKayitTarihi
            // 
            colKayitTarihi.Caption = "Kayıt Tarihi";
            colKayitTarihi.DisplayFormat.FormatString = "dd.MM.yyyy";
            colKayitTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colKayitTarihi.FieldName = "KayitTarihi";
            colKayitTarihi.Name = "colKayitTarihi";
            colKayitTarihi.Visible = true;
            colKayitTarihi.VisibleIndex = 6;
            // 
            // MusteriListeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 500);
            Controls.Add(gridMusteriler);
            Controls.Add(pnlButonlar);
            Name = "MusteriListeForm";
            Text = "Müşteriler";
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).EndInit();
            pnlButonlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridMusteriler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewMusteriler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlButonlar;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private DevExpress.XtraGrid.GridControl gridMusteriler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewMusteriler;
        private DevExpress.XtraGrid.Columns.GridColumn colAd;
        private DevExpress.XtraGrid.Columns.GridColumn colSoyad;
        private DevExpress.XtraGrid.Columns.GridColumn colTcKimlikNo;
        private DevExpress.XtraGrid.Columns.GridColumn colTelefon;
        private DevExpress.XtraGrid.Columns.GridColumn colEposta;
        private DevExpress.XtraGrid.Columns.GridColumn colAdres;
        private DevExpress.XtraGrid.Columns.GridColumn colKayitTarihi;
    }
}
