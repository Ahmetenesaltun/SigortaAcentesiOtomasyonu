namespace SigortaPro.UI.Formlar
{
    partial class OdemeForm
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
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            lblPolice = new DevExpress.XtraEditors.LabelControl();
            lkpPolice = new DevExpress.XtraEditors.LookUpEdit();
            lblTaksitSayisi = new DevExpress.XtraEditors.LabelControl();
            spnTaksitSayisi = new DevExpress.XtraEditors.SpinEdit();
            btnPlanOlustur = new DevExpress.XtraEditors.SimpleButton();
            btnOde = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            btnYenile = new DevExpress.XtraEditors.SimpleButton();
            btnExcel = new DevExpress.XtraEditors.SimpleButton();
            pnlAlt = new DevExpress.XtraEditors.PanelControl();
            lblOzet = new DevExpress.XtraEditors.LabelControl();
            gridTaksitler = new DevExpress.XtraGrid.GridControl();
            gridViewTaksitler = new DevExpress.XtraGrid.Views.Grid.GridView();
            colTaksitNo = new DevExpress.XtraGrid.Columns.GridColumn();
            colTutar = new DevExpress.XtraGrid.Columns.GridColumn();
            colVade = new DevExpress.XtraGrid.Columns.GridColumn();
            colOdendiMi = new DevExpress.XtraGrid.Columns.GridColumn();
            colOdemeTarihi = new DevExpress.XtraGrid.Columns.GridColumn();
            colGecikmis = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lkpPolice.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnTaksitSayisi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
            pnlAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridTaksitler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewTaksitler).BeginInit();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlUst.Controls.Add(lblPolice);
            pnlUst.Controls.Add(lkpPolice);
            pnlUst.Controls.Add(lblTaksitSayisi);
            pnlUst.Controls.Add(spnTaksitSayisi);
            pnlUst.Controls.Add(btnPlanOlustur);
            pnlUst.Controls.Add(btnOde);
            pnlUst.Controls.Add(btnSil);
            pnlUst.Controls.Add(btnExcel);
            pnlUst.Controls.Add(btnYenile);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(900, 88);
            pnlUst.TabIndex = 0;
            // 
            // lblPolice
            // 
            lblPolice.Location = new Point(10, 15);
            lblPolice.Name = "lblPolice";
            lblPolice.Text = "Poliçe:";
            // 
            // lkpPolice
            // 
            lkpPolice.Location = new Point(70, 11);
            lkpPolice.Name = "lkpPolice";
            lkpPolice.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpPolice.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PoliceNo", "Poliçe No"),
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Tur", "Tür"),
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Musteri", "Müşteri"),
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Prim", "Prim (TL)") { FormatType = DevExpress.Utils.FormatType.Numeric, FormatString = "n2" } });
            lkpPolice.Properties.DisplayMember = "PoliceNo";
            lkpPolice.Properties.ValueMember = "Id";
            lkpPolice.Properties.NullText = "Poliçe seçin";
            lkpPolice.Properties.PopupWidth = 520;
            lkpPolice.Size = new Size(400, 22);
            lkpPolice.TabIndex = 0;
            lkpPolice.EditValueChanged += lkpPolice_EditValueChanged;
            // 
            // lblTaksitSayisi
            // 
            lblTaksitSayisi.Location = new Point(490, 15);
            lblTaksitSayisi.Name = "lblTaksitSayisi";
            lblTaksitSayisi.Text = "Taksit sayısı:";
            // 
            // spnTaksitSayisi
            // 
            spnTaksitSayisi.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnTaksitSayisi.Location = new Point(570, 11);
            spnTaksitSayisi.Name = "spnTaksitSayisi";
            spnTaksitSayisi.Properties.IsFloatValue = false;
            spnTaksitSayisi.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spnTaksitSayisi.Properties.MaxValue = new decimal(new int[] { 12, 0, 0, 0 });
            spnTaksitSayisi.Size = new Size(60, 22);
            spnTaksitSayisi.TabIndex = 1;
            // 
            // btnPlanOlustur
            // 
            btnPlanOlustur.Location = new Point(640, 8);
            btnPlanOlustur.Name = "btnPlanOlustur";
            btnPlanOlustur.Size = new Size(160, 30);
            btnPlanOlustur.TabIndex = 2;
            btnPlanOlustur.Text = "Taksit Planı Oluştur";
            btnPlanOlustur.Click += btnPlanOlustur_Click;
            // 
            // btnOde
            // 
            btnOde.Location = new Point(10, 48);
            btnOde.Name = "btnOde";
            btnOde.Size = new Size(150, 30);
            btnOde.TabIndex = 3;
            btnOde.Text = "Seçili Taksiti Öde";
            btnOde.Click += btnOde_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(168, 48);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(150, 30);
            btnSil.TabIndex = 4;
            btnSil.Text = "Seçili Taksiti Sil";
            btnSil.Click += btnSil_Click;
            // 
            // btnYenile
            // 
            btnYenile.Location = new Point(326, 48);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(110, 30);
            btnYenile.TabIndex = 5;
            btnYenile.Text = "Yenile";
            btnYenile.Click += btnYenile_Click;
            // 
            // btnExcel
            // 
            btnExcel.Location = new Point(444, 48);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(120, 30);
            btnExcel.TabIndex = 20;
            btnExcel.Text = "Excel'e Aktar";
            btnExcel.Click += btnExcel_Click;
            // 
            // pnlAlt
            // 
            pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlAlt.Controls.Add(lblOzet);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Location = new Point(0, 464);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new Size(900, 36);
            pnlAlt.TabIndex = 2;
            // 
            // lblOzet
            // 
            lblOzet.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOzet.Appearance.Options.UseFont = true;
            lblOzet.Location = new Point(10, 9);
            lblOzet.Name = "lblOzet";
            lblOzet.Text = "Taksitleri görmek için bir poliçe seçin.";
            // 
            // gridTaksitler
            // 
            gridTaksitler.Dock = DockStyle.Fill;
            gridTaksitler.Location = new Point(0, 88);
            gridTaksitler.MainView = gridViewTaksitler;
            gridTaksitler.Name = "gridTaksitler";
            gridTaksitler.Size = new Size(900, 376);
            gridTaksitler.TabIndex = 1;
            gridTaksitler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewTaksitler });
            // 
            // gridViewTaksitler
            // 
            gridViewTaksitler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                colTaksitNo, colTutar, colVade, colOdendiMi, colOdemeTarihi, colGecikmis });
            gridViewTaksitler.GridControl = gridTaksitler;
            gridViewTaksitler.Name = "gridViewTaksitler";
            gridViewTaksitler.OptionsBehavior.Editable = false;
            gridViewTaksitler.OptionsDetail.EnableMasterViewMode = false;
            gridViewTaksitler.OptionsView.ShowGroupPanel = false;
            gridViewTaksitler.RowStyle += gridViewTaksitler_RowStyle;
            // 
            // colTaksitNo
            // 
            colTaksitNo.Caption = "Taksit No";
            colTaksitNo.FieldName = "TaksitNo";
            colTaksitNo.Name = "colTaksitNo";
            colTaksitNo.Visible = true;
            colTaksitNo.VisibleIndex = 0;
            // 
            // colTutar
            // 
            colTutar.Caption = "Tutar (TL)";
            colTutar.DisplayFormat.FormatString = "n2";
            colTutar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colTutar.FieldName = "Tutar";
            colTutar.Name = "colTutar";
            colTutar.Visible = true;
            colTutar.VisibleIndex = 1;
            // 
            // colVade
            // 
            colVade.Caption = "Vade Tarihi";
            colVade.DisplayFormat.FormatString = "dd.MM.yyyy";
            colVade.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colVade.FieldName = "VadeTarihi";
            colVade.Name = "colVade";
            colVade.Visible = true;
            colVade.VisibleIndex = 2;
            // 
            // colOdendiMi
            // 
            colOdendiMi.Caption = "Ödendi";
            colOdendiMi.FieldName = "OdendiMi";
            colOdendiMi.Name = "colOdendiMi";
            colOdendiMi.Visible = true;
            colOdendiMi.VisibleIndex = 3;
            // 
            // colOdemeTarihi
            // 
            colOdemeTarihi.Caption = "Ödeme Tarihi";
            colOdemeTarihi.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            colOdemeTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colOdemeTarihi.FieldName = "OdemeTarihi";
            colOdemeTarihi.Name = "colOdemeTarihi";
            colOdemeTarihi.Visible = true;
            colOdemeTarihi.VisibleIndex = 4;
            // 
            // colGecikmis
            // 
            colGecikmis.Caption = "Gecikmiş";
            colGecikmis.FieldName = "GecikmisMi";
            colGecikmis.Name = "colGecikmis";
            colGecikmis.Visible = true;
            colGecikmis.VisibleIndex = 5;
            // 
            // OdemeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 500);
            Controls.Add(gridTaksitler);
            Controls.Add(pnlAlt);
            Controls.Add(pnlUst);
            Name = "OdemeForm";
            Text = "Ödemeler";
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)lkpPolice.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnTaksitSayisi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridTaksitler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewTaksitler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblPolice;
        private DevExpress.XtraEditors.LookUpEdit lkpPolice;
        private DevExpress.XtraEditors.LabelControl lblTaksitSayisi;
        private DevExpress.XtraEditors.SpinEdit spnTaksitSayisi;
        private DevExpress.XtraEditors.SimpleButton btnPlanOlustur;
        private DevExpress.XtraEditors.SimpleButton btnOde;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private DevExpress.XtraEditors.PanelControl pnlAlt;
        private DevExpress.XtraEditors.LabelControl lblOzet;
        private DevExpress.XtraGrid.GridControl gridTaksitler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewTaksitler;
        private DevExpress.XtraGrid.Columns.GridColumn colTaksitNo;
        private DevExpress.XtraGrid.Columns.GridColumn colTutar;
        private DevExpress.XtraGrid.Columns.GridColumn colVade;
        private DevExpress.XtraGrid.Columns.GridColumn colOdendiMi;
        private DevExpress.XtraGrid.Columns.GridColumn colOdemeTarihi;
        private DevExpress.XtraGrid.Columns.GridColumn colGecikmis;
    }
}
