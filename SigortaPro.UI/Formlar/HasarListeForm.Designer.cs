namespace SigortaPro.UI.Formlar
{
    partial class HasarListeForm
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
            btnAnaliz = new DevExpress.XtraEditors.SimpleButton();
            btnExcel = new DevExpress.XtraEditors.SimpleButton();
            gridHasarlar = new DevExpress.XtraGrid.GridControl();
            gridViewHasarlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colPoliceNo = new DevExpress.XtraGrid.Columns.GridColumn();
            colMusteri = new DevExpress.XtraGrid.Columns.GridColumn();
            colTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            colAciklama = new DevExpress.XtraGrid.Columns.GridColumn();
            colTutar = new DevExpress.XtraGrid.Columns.GridColumn();
            colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            repoDurum = new DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox();
            colRisk = new DevExpress.XtraGrid.Columns.GridColumn();
            colOzet = new DevExpress.XtraGrid.Columns.GridColumn();
            repoRisk = new DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox();
            repoOzet = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).BeginInit();
            pnlButonlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridHasarlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewHasarlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoDurum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoRisk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoOzet).BeginInit();
            SuspendLayout();
            // 
            // pnlButonlar
            // 
            pnlButonlar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlButonlar.Controls.Add(btnExcel);
            pnlButonlar.Controls.Add(btnAnaliz);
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
            btnYeni.Size = new Size(140, 30);
            btnYeni.TabIndex = 0;
            btnYeni.Text = "Yeni Hasar Dosyası";
            btnYeni.Click += btnYeni_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Location = new Point(158, 8);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(110, 30);
            btnDuzenle.TabIndex = 1;
            btnDuzenle.Text = "Düzenle";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(276, 8);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(110, 30);
            btnSil.TabIndex = 2;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // btnYenile
            // 
            btnYenile.Location = new Point(394, 8);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(110, 30);
            btnYenile.TabIndex = 3;
            btnYenile.Text = "Yenile";
            btnYenile.Click += btnYenile_Click;
            // 
            // btnAnaliz
            // 
            btnAnaliz.Appearance.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnAnaliz.Appearance.Options.UseFont = true;
            btnAnaliz.Location = new Point(530, 8);
            btnAnaliz.Name = "btnAnaliz";
            btnAnaliz.Size = new Size(200, 30);
            btnAnaliz.TabIndex = 4;
            btnAnaliz.Text = "Yapay Zeka ile Analiz Et";
            btnAnaliz.Click += btnAnaliz_Click;
            // 
            // btnExcel
            // 
            btnExcel.Location = new Point(738, 8);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(120, 30);
            btnExcel.TabIndex = 20;
            btnExcel.Text = "Excel'e Aktar";
            btnExcel.Click += btnExcel_Click;
            // 
            // gridHasarlar
            // 
            gridHasarlar.Dock = DockStyle.Fill;
            gridHasarlar.Location = new Point(0, 46);
            gridHasarlar.MainView = gridViewHasarlar;
            gridHasarlar.Name = "gridHasarlar";
            gridHasarlar.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repoDurum, repoRisk, repoOzet });
            gridHasarlar.Size = new Size(900, 454);
            gridHasarlar.TabIndex = 1;
            gridHasarlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewHasarlar });
            // 
            // gridViewHasarlar
            // 
            gridViewHasarlar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                colPoliceNo, colMusteri, colTarih, colAciklama, colTutar, colDurum, colRisk, colOzet });
            gridViewHasarlar.GridControl = gridHasarlar;
            gridViewHasarlar.Name = "gridViewHasarlar";
            gridViewHasarlar.OptionsBehavior.Editable = false;
            gridViewHasarlar.OptionsDetail.EnableMasterViewMode = false;
            gridViewHasarlar.OptionsFind.AlwaysVisible = true;
            gridViewHasarlar.OptionsFind.FindNullPrompt = "Poliçe no, müşteri veya açıklama ile ara...";
            gridViewHasarlar.OptionsView.ShowGroupPanel = false;
            gridViewHasarlar.OptionsView.RowAutoHeight = true;
            gridViewHasarlar.DoubleClick += gridViewHasarlar_DoubleClick;
            gridViewHasarlar.RowCellStyle += gridViewHasarlar_RowCellStyle;
            // 
            // colPoliceNo
            // 
            colPoliceNo.Caption = "Poliçe No";
            colPoliceNo.Width = 105;
            colPoliceNo.FieldName = "Police.PoliceNo";
            colPoliceNo.Name = "colPoliceNo";
            colPoliceNo.Visible = true;
            colPoliceNo.VisibleIndex = 0;
            // 
            // colMusteri
            // 
            colMusteri.Caption = "Müşteri";
            colMusteri.Width = 95;
            colMusteri.FieldName = "Police.Musteri.AdSoyad";
            colMusteri.Name = "colMusteri";
            colMusteri.Visible = true;
            colMusteri.VisibleIndex = 1;
            // 
            // colTarih
            // 
            colTarih.Caption = "Hasar Tarihi";
            colTarih.Width = 95;
            colTarih.DisplayFormat.FormatString = "dd.MM.yyyy";
            colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colTarih.FieldName = "Tarih";
            colTarih.Name = "colTarih";
            colTarih.Visible = true;
            colTarih.VisibleIndex = 2;
            // 
            // colAciklama
            // 
            colAciklama.Caption = "Açıklama";
            colAciklama.FieldName = "Aciklama";
            colAciklama.Name = "colAciklama";
            colAciklama.Visible = true;
            colAciklama.VisibleIndex = 3;
            colAciklama.Width = 300;
            // 
            // colTutar
            // 
            colTutar.Caption = "Tahmini Tutar (TL)";
            colTutar.Width = 135;
            colTutar.DisplayFormat.FormatString = "n2";
            colTutar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colTutar.FieldName = "TahminiTutar";
            colTutar.Name = "colTutar";
            colTutar.Visible = true;
            colTutar.VisibleIndex = 4;
            // 
            // colDurum
            // 
            colDurum.Caption = "Durum";
            colDurum.ColumnEdit = repoDurum;
            colDurum.FieldName = "Durum";
            colDurum.Name = "colDurum";
            colDurum.Visible = true;
            colDurum.VisibleIndex = 5;
            // 
            // colRisk
            // 
            colRisk.Caption = "Risk (YZ)";
            colRisk.ColumnEdit = repoRisk;
            colRisk.FieldName = "RiskSeviyesi";
            colRisk.Name = "colRisk";
            colRisk.Visible = true;
            colRisk.VisibleIndex = 6;
            colRisk.Width = 80;
            // 
            // colOzet
            // 
            colOzet.Caption = "Yapay Zeka Özeti";
            colOzet.ColumnEdit = repoOzet;
            colOzet.FieldName = "YapayZekaOzeti";
            colOzet.Name = "colOzet";
            colOzet.Visible = true;
            colOzet.VisibleIndex = 7;
            colOzet.Width = 420;
            // 
            // repoDurum
            // 
            repoDurum.Name = "repoDurum";
            // 
            // repoRisk
            // 
            repoRisk.Name = "repoRisk";
            // 
            // repoOzet (uzun özet satır içinde alt alta görünsün diye)
            // 
            repoOzet.Name = "repoOzet";
            // 
            // HasarListeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 500);
            Controls.Add(gridHasarlar);
            Controls.Add(pnlButonlar);
            Name = "HasarListeForm";
            Text = "Hasar Dosyaları";
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).EndInit();
            pnlButonlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridHasarlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewHasarlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoDurum).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoRisk).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoOzet).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlButonlar;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraGrid.GridControl gridHasarlar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewHasarlar;
        private DevExpress.XtraGrid.Columns.GridColumn colPoliceNo;
        private DevExpress.XtraGrid.Columns.GridColumn colMusteri;
        private DevExpress.XtraGrid.Columns.GridColumn colTarih;
        private DevExpress.XtraGrid.Columns.GridColumn colAciklama;
        private DevExpress.XtraGrid.Columns.GridColumn colTutar;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
        private DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox repoDurum;
        private DevExpress.XtraEditors.SimpleButton btnAnaliz;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private DevExpress.XtraGrid.Columns.GridColumn colRisk;
        private DevExpress.XtraGrid.Columns.GridColumn colOzet;
        private DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox repoRisk;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit repoOzet;
    }
}
