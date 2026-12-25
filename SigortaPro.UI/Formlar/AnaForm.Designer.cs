namespace SigortaPro.UI.Formlar
{
    partial class AnaForm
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
            components = new System.ComponentModel.Container();
            ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnMusteriler = new DevExpress.XtraBars.BarButtonItem();
            btnAraclar = new DevExpress.XtraBars.BarButtonItem();
            btnPoliceler = new DevExpress.XtraBars.BarButtonItem();
            btnOdemeler = new DevExpress.XtraBars.BarButtonItem();
            btnHasarlar = new DevExpress.XtraBars.BarButtonItem();
            btnOturumuKapat = new DevExpress.XtraBars.BarButtonItem();
            btnPoliceRaporu = new DevExpress.XtraBars.BarButtonItem();
            btnDashboard = new DevExpress.XtraBars.BarButtonItem();
            btnPoliceYenileme = new DevExpress.XtraBars.BarButtonItem();
            lblKullanici = new DevExpress.XtraBars.BarStaticItem();
            lblTarih = new DevExpress.XtraBars.BarStaticItem();
            pageIslemler = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grpMusteri = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpPolice = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpOdemeHasar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpOturum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpRaporlar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            documentManager = new DevExpress.XtraBars.Docking2010.DocumentManager(components);
            tabbedView = new DevExpress.XtraBars.Docking2010.Views.Tabbed.TabbedView(components);
            ((System.ComponentModel.ISupportInitialize)ribbon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)documentManager).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tabbedView).BeginInit();
            SuspendLayout();
            // 
            // ribbon
            // 
            ribbon.ExpandCollapseItem.Id = 0;
            ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
                ribbon.ExpandCollapseItem, btnMusteriler, btnAraclar, btnPoliceler,
                btnOdemeler, btnHasarlar, btnOturumuKapat, lblKullanici, lblTarih, btnPoliceRaporu, btnDashboard, btnPoliceYenileme });
            ribbon.Location = new Point(0, 0);
            ribbon.MaxItemId = 12;
            ribbon.Name = "ribbon";
            ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { pageIslemler });
            ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            ribbon.ShowToolbarCustomizeItem = false;
            ribbon.Size = new Size(1100, 158);
            ribbon.StatusBar = ribbonStatusBar;
            ribbon.Toolbar.ShowCustomizeItem = false;
            // 
            // btnMusteriler
            // 
            btnMusteriler.Caption = "Müşteriler";
            btnMusteriler.Id = 1;
            btnMusteriler.Name = "btnMusteriler";
            btnMusteriler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnMusteriler.ItemClick += btnMusteriler_ItemClick;
            // 
            // btnPoliceRaporu
            // 
            btnPoliceRaporu.Caption = "Poliçe Raporu";
            btnPoliceRaporu.Id = 9;
            btnPoliceRaporu.Name = "btnPoliceRaporu";
            btnPoliceRaporu.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnPoliceRaporu.ItemClick += btnPoliceRaporu_ItemClick;
            // 
            // btnDashboard
            // 
            btnDashboard.Caption = "Gösterge Paneli";
            btnDashboard.Id = 10;
            btnDashboard.Name = "btnDashboard";
            btnDashboard.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnDashboard.ItemClick += btnDashboard_ItemClick;
            // 
            // btnPoliceYenileme
            // 
            btnPoliceYenileme.Caption = "Poliçe Yenileme";
            btnPoliceYenileme.Id = 11;
            btnPoliceYenileme.Name = "btnPoliceYenileme";
            btnPoliceYenileme.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnPoliceYenileme.ItemClick += btnPoliceYenileme_ItemClick;
            // 
            // btnAraclar
            // 
            btnAraclar.Caption = "Araçlar";
            btnAraclar.Id = 2;
            btnAraclar.Name = "btnAraclar";
            btnAraclar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnAraclar.ItemClick += btnAraclar_ItemClick;
            // 
            // btnPoliceler
            // 
            btnPoliceler.Caption = "Poliçeler";
            btnPoliceler.Id = 3;
            btnPoliceler.Name = "btnPoliceler";
            btnPoliceler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnPoliceler.ItemClick += btnPoliceler_ItemClick;
            // 
            // btnOdemeler
            // 
            btnOdemeler.Caption = "Ödemeler";
            btnOdemeler.Id = 4;
            btnOdemeler.Name = "btnOdemeler";
            btnOdemeler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnOdemeler.ItemClick += btnOdemeler_ItemClick;
            // 
            // btnHasarlar
            // 
            btnHasarlar.Caption = "Hasar Dosyaları";
            btnHasarlar.Id = 5;
            btnHasarlar.Name = "btnHasarlar";
            btnHasarlar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnHasarlar.ItemClick += btnHasarlar_ItemClick;
            // 
            // btnOturumuKapat
            // 
            btnOturumuKapat.Caption = "Oturumu Kapat";
            btnOturumuKapat.Id = 6;
            btnOturumuKapat.Name = "btnOturumuKapat";
            btnOturumuKapat.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnOturumuKapat.ItemClick += btnOturumuKapat_ItemClick;
            // 
            // lblKullanici
            // 
            lblKullanici.Caption = "Kullanıcı:";
            lblKullanici.Id = 7;
            lblKullanici.Name = "lblKullanici";
            // 
            // lblTarih
            // 
            lblTarih.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            lblTarih.Caption = "Tarih";
            lblTarih.Id = 8;
            lblTarih.Name = "lblTarih";
            // 
            // pageIslemler
            // 
            pageIslemler.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
                grpMusteri, grpPolice, grpOdemeHasar, grpRaporlar, grpOturum });
            pageIslemler.Name = "pageIslemler";
            pageIslemler.Text = "İşlemler";
            // 
            // grpMusteri
            // 
            grpMusteri.ItemLinks.Add(btnMusteriler);
            grpMusteri.ItemLinks.Add(btnAraclar);
            grpMusteri.Name = "grpMusteri";
            grpMusteri.Text = "Müşteri";
            // 
            // grpPolice
            // 
            grpPolice.ItemLinks.Add(btnPoliceler);
            grpPolice.ItemLinks.Add(btnPoliceYenileme);
            grpPolice.Name = "grpPolice";
            grpPolice.Text = "Poliçe";
            // 
            // grpOdemeHasar
            // 
            grpOdemeHasar.ItemLinks.Add(btnOdemeler);
            grpOdemeHasar.ItemLinks.Add(btnHasarlar);
            grpOdemeHasar.Name = "grpOdemeHasar";
            grpOdemeHasar.Text = "Ödeme ve Hasar";
            // 
            // grpRaporlar
            // 
            grpRaporlar.ItemLinks.Add(btnDashboard);
            grpRaporlar.ItemLinks.Add(btnPoliceRaporu);
            grpRaporlar.Name = "grpRaporlar";
            grpRaporlar.Text = "Raporlar";
            // 
            // grpOturum
            // 
            grpOturum.ItemLinks.Add(btnOturumuKapat);
            grpOturum.Name = "grpOturum";
            grpOturum.Text = "Oturum";
            // 
            // ribbonStatusBar
            // 
            ribbonStatusBar.ItemLinks.Add(lblKullanici);
            ribbonStatusBar.ItemLinks.Add(lblTarih);
            ribbonStatusBar.Location = new Point(0, 676);
            ribbonStatusBar.Name = "ribbonStatusBar";
            ribbonStatusBar.Ribbon = ribbon;
            ribbonStatusBar.Size = new Size(1100, 24);
            // 
            // documentManager (açılan ekranlar sekme olarak görünür)
            // 
            documentManager.MdiParent = this;
            documentManager.MenuManager = ribbon;
            documentManager.View = tabbedView;
            documentManager.ViewCollection.AddRange(new DevExpress.XtraBars.Docking2010.Views.BaseView[] { tabbedView });
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 700);
            Controls.Add(ribbonStatusBar);
            Controls.Add(ribbon);
            IsMdiContainer = true;
            Name = "AnaForm";
            Ribbon = ribbon;
            StartPosition = FormStartPosition.CenterScreen;
            StatusBar = ribbonStatusBar;
            Text = "SigortaPro - Sigorta Acentesi Otomasyonu";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)ribbon).EndInit();
            ((System.ComponentModel.ISupportInitialize)documentManager).EndInit();
            ((System.ComponentModel.ISupportInitialize)tabbedView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.BarButtonItem btnMusteriler;
        private DevExpress.XtraBars.BarButtonItem btnAraclar;
        private DevExpress.XtraBars.BarButtonItem btnPoliceler;
        private DevExpress.XtraBars.BarButtonItem btnOdemeler;
        private DevExpress.XtraBars.BarButtonItem btnHasarlar;
        private DevExpress.XtraBars.BarButtonItem btnOturumuKapat;
        private DevExpress.XtraBars.BarButtonItem btnPoliceRaporu;
        private DevExpress.XtraBars.BarButtonItem btnDashboard;
        private DevExpress.XtraBars.BarButtonItem btnPoliceYenileme;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpRaporlar;
        private DevExpress.XtraBars.BarStaticItem lblKullanici;
        private DevExpress.XtraBars.BarStaticItem lblTarih;
        private DevExpress.XtraBars.Ribbon.RibbonPage pageIslemler;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpMusteri;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpPolice;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpOdemeHasar;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpOturum;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraBars.Docking2010.DocumentManager documentManager;
        private DevExpress.XtraBars.Docking2010.Views.Tabbed.TabbedView tabbedView;
    }
}
