namespace SigortaPro.UI.Formlar
{
    partial class AracListeForm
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
            gridAraclar = new DevExpress.XtraGrid.GridControl();
            gridViewAraclar = new DevExpress.XtraGrid.Views.Grid.GridView();
            colPlaka = new DevExpress.XtraGrid.Columns.GridColumn();
            colMarka = new DevExpress.XtraGrid.Columns.GridColumn();
            colModel = new DevExpress.XtraGrid.Columns.GridColumn();
            colYil = new DevExpress.XtraGrid.Columns.GridColumn();
            colAracTipi = new DevExpress.XtraGrid.Columns.GridColumn();
            repoAracTipi = new DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox();
            colDeger = new DevExpress.XtraGrid.Columns.GridColumn();
            colSahibi = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).BeginInit();
            pnlButonlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridAraclar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewAraclar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoAracTipi).BeginInit();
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
            btnYeni.Text = "Yeni Araç";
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
            // gridAraclar
            // 
            gridAraclar.Dock = DockStyle.Fill;
            gridAraclar.Location = new Point(0, 46);
            gridAraclar.MainView = gridViewAraclar;
            gridAraclar.Name = "gridAraclar";
            gridAraclar.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repoAracTipi });
            gridAraclar.Size = new Size(900, 454);
            gridAraclar.TabIndex = 1;
            gridAraclar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewAraclar });
            // 
            // gridViewAraclar
            // 
            gridViewAraclar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                colPlaka, colMarka, colModel, colYil, colAracTipi, colDeger, colSahibi });
            gridViewAraclar.GridControl = gridAraclar;
            gridViewAraclar.Name = "gridViewAraclar";
            gridViewAraclar.OptionsBehavior.Editable = false;
            gridViewAraclar.OptionsDetail.EnableMasterViewMode = false;
            gridViewAraclar.OptionsFind.AlwaysVisible = true;
            gridViewAraclar.OptionsFind.FindNullPrompt = "Plaka, marka, model veya müşteri adı ile ara...";
            gridViewAraclar.OptionsView.ShowGroupPanel = false;
            gridViewAraclar.DoubleClick += gridViewAraclar_DoubleClick;
            // 
            // colPlaka
            // 
            colPlaka.Caption = "Plaka";
            colPlaka.FieldName = "Plaka";
            colPlaka.Name = "colPlaka";
            colPlaka.Visible = true;
            colPlaka.VisibleIndex = 0;
            // 
            // colMarka
            // 
            colMarka.Caption = "Marka";
            colMarka.FieldName = "Marka";
            colMarka.Name = "colMarka";
            colMarka.Visible = true;
            colMarka.VisibleIndex = 1;
            // 
            // colModel
            // 
            colModel.Caption = "Model";
            colModel.FieldName = "Model";
            colModel.Name = "colModel";
            colModel.Visible = true;
            colModel.VisibleIndex = 2;
            // 
            // colYil
            // 
            colYil.Caption = "Model Yılı";
            colYil.FieldName = "Yil";
            colYil.Name = "colYil";
            colYil.Visible = true;
            colYil.VisibleIndex = 3;
            // 
            // colAracTipi
            // 
            colAracTipi.Caption = "Araç Tipi";
            colAracTipi.ColumnEdit = repoAracTipi;
            colAracTipi.FieldName = "AracTipi";
            colAracTipi.Name = "colAracTipi";
            colAracTipi.Visible = true;
            colAracTipi.VisibleIndex = 4;
            // 
            // repoAracTipi
            // 
            repoAracTipi.Name = "repoAracTipi";
            // 
            // colDeger
            // 
            colDeger.Caption = "Değer (TL)";
            colDeger.DisplayFormat.FormatString = "n2";
            colDeger.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colDeger.FieldName = "Deger";
            colDeger.Name = "colDeger";
            colDeger.Visible = true;
            colDeger.VisibleIndex = 5;
            // 
            // colSahibi
            // 
            colSahibi.Caption = "Sahibi";
            colSahibi.FieldName = "Musteri.AdSoyad";   // ilişkili tablodan (Musteri) gelen alan
            colSahibi.Name = "colSahibi";
            colSahibi.Visible = true;
            colSahibi.VisibleIndex = 6;
            // 
            // AracListeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 500);
            Controls.Add(gridAraclar);
            Controls.Add(pnlButonlar);
            Name = "AracListeForm";
            Text = "Araçlar";
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).EndInit();
            pnlButonlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridAraclar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewAraclar).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoAracTipi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlButonlar;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private DevExpress.XtraGrid.GridControl gridAraclar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewAraclar;
        private DevExpress.XtraGrid.Columns.GridColumn colPlaka;
        private DevExpress.XtraGrid.Columns.GridColumn colMarka;
        private DevExpress.XtraGrid.Columns.GridColumn colModel;
        private DevExpress.XtraGrid.Columns.GridColumn colYil;
        private DevExpress.XtraGrid.Columns.GridColumn colAracTipi;
        private DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox repoAracTipi;
        private DevExpress.XtraGrid.Columns.GridColumn colDeger;
        private DevExpress.XtraGrid.Columns.GridColumn colSahibi;
    }
}
