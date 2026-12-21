namespace SigortaPro.UI.Formlar
{
    partial class PoliceListeForm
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
            gridPoliceler = new DevExpress.XtraGrid.GridControl();
            gridViewPoliceler = new DevExpress.XtraGrid.Views.Grid.GridView();
            colPoliceNo = new DevExpress.XtraGrid.Columns.GridColumn();
            colTur = new DevExpress.XtraGrid.Columns.GridColumn();
            colMusteri = new DevExpress.XtraGrid.Columns.GridColumn();
            colDetay = new DevExpress.XtraGrid.Columns.GridColumn();
            colBaslangic = new DevExpress.XtraGrid.Columns.GridColumn();
            colBitis = new DevExpress.XtraGrid.Columns.GridColumn();
            colPrim = new DevExpress.XtraGrid.Columns.GridColumn();
            colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            repoDurum = new DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox();
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).BeginInit();
            pnlButonlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridPoliceler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewPoliceler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoDurum).BeginInit();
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
            btnYeni.Text = "Yeni Poliçe";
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
            // gridPoliceler
            // 
            gridPoliceler.Dock = DockStyle.Fill;
            gridPoliceler.Location = new Point(0, 46);
            gridPoliceler.MainView = gridViewPoliceler;
            gridPoliceler.Name = "gridPoliceler";
            gridPoliceler.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repoDurum });
            gridPoliceler.Size = new Size(900, 454);
            gridPoliceler.TabIndex = 1;
            gridPoliceler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewPoliceler });
            // 
            // gridViewPoliceler
            // 
            gridViewPoliceler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                colPoliceNo, colTur, colMusteri, colDetay, colBaslangic, colBitis, colPrim, colDurum });
            gridViewPoliceler.GridControl = gridPoliceler;
            gridViewPoliceler.Name = "gridViewPoliceler";
            gridViewPoliceler.OptionsBehavior.Editable = false;
            gridViewPoliceler.OptionsDetail.EnableMasterViewMode = false;
            gridViewPoliceler.OptionsFind.AlwaysVisible = true;
            gridViewPoliceler.OptionsFind.FindNullPrompt = "Poliçe no, müşteri, plaka veya tür ile ara...";
            gridViewPoliceler.OptionsView.ShowGroupPanel = false;
            gridViewPoliceler.DoubleClick += gridViewPoliceler_DoubleClick;
            // 
            // colPoliceNo
            // 
            colPoliceNo.Caption = "Poliçe No";
            colPoliceNo.FieldName = "PoliceNo";
            colPoliceNo.Name = "colPoliceNo";
            colPoliceNo.Visible = true;
            colPoliceNo.VisibleIndex = 0;
            // 
            // colTur
            // 
            colTur.Caption = "Tür";
            colTur.FieldName = "Tur";
            colTur.Name = "colTur";
            colTur.Visible = true;
            colTur.VisibleIndex = 1;
            // 
            // colMusteri
            // 
            colMusteri.Caption = "Müşteri";
            colMusteri.FieldName = "Musteri";
            colMusteri.Name = "colMusteri";
            colMusteri.Visible = true;
            colMusteri.VisibleIndex = 2;
            // 
            // colDetay
            // 
            colDetay.Caption = "Detay";
            colDetay.FieldName = "Detay";
            colDetay.Name = "colDetay";
            colDetay.Visible = true;
            colDetay.VisibleIndex = 3;
            colDetay.Width = 260;
            // 
            // colBaslangic
            // 
            colBaslangic.Caption = "Başlangıç";
            colBaslangic.DisplayFormat.FormatString = "dd.MM.yyyy";
            colBaslangic.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colBaslangic.FieldName = "BaslangicTarihi";
            colBaslangic.Name = "colBaslangic";
            colBaslangic.Visible = true;
            colBaslangic.VisibleIndex = 4;
            // 
            // colBitis
            // 
            colBitis.Caption = "Bitiş";
            colBitis.DisplayFormat.FormatString = "dd.MM.yyyy";
            colBitis.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colBitis.FieldName = "BitisTarihi";
            colBitis.Name = "colBitis";
            colBitis.Visible = true;
            colBitis.VisibleIndex = 5;
            // 
            // colPrim
            // 
            colPrim.Caption = "Prim (TL)";
            colPrim.DisplayFormat.FormatString = "n2";
            colPrim.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colPrim.FieldName = "Prim";
            colPrim.Name = "colPrim";
            colPrim.Visible = true;
            colPrim.VisibleIndex = 6;
            // 
            // colDurum
            // 
            colDurum.Caption = "Durum";
            colDurum.ColumnEdit = repoDurum;
            colDurum.FieldName = "Durum";
            colDurum.Name = "colDurum";
            colDurum.Visible = true;
            colDurum.VisibleIndex = 7;
            // 
            // repoDurum
            // 
            repoDurum.Name = "repoDurum";
            // 
            // PoliceListeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 500);
            Controls.Add(gridPoliceler);
            Controls.Add(pnlButonlar);
            Name = "PoliceListeForm";
            Text = "Poliçeler";
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).EndInit();
            pnlButonlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridPoliceler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewPoliceler).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoDurum).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlButonlar;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private DevExpress.XtraGrid.GridControl gridPoliceler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewPoliceler;
        private DevExpress.XtraGrid.Columns.GridColumn colPoliceNo;
        private DevExpress.XtraGrid.Columns.GridColumn colTur;
        private DevExpress.XtraGrid.Columns.GridColumn colMusteri;
        private DevExpress.XtraGrid.Columns.GridColumn colDetay;
        private DevExpress.XtraGrid.Columns.GridColumn colBaslangic;
        private DevExpress.XtraGrid.Columns.GridColumn colBitis;
        private DevExpress.XtraGrid.Columns.GridColumn colPrim;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
        private DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox repoDurum;
    }
}
