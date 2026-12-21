using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Helpers;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    public partial class AccordionTabbedShellForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        AccordionTabbedShellForm()
        {
            InitializeComponent();
        }

        public AccordionTabbedShellForm(IServiceProvider serviceProvider) : this()
        {
            Services = serviceProvider;
            InitNavigationItems();
            InitAccentColors();
        }

            void InitNavigationItems()
     {
         Text = "Spor Salonu & Üye Takip Sistemi";
            WindowState = FormWindowState.Maximized;


            var anaGrup = navigationAccordion.Elements[0];
         anaGrup.Text = "Menü";
         anaGrup.Expanded = true;
         anaGrup.Elements.Clear();

         var ozetItem = MenuOgesiOlustur("Özet Paneli", typeof(Views.OzetView));
         anaGrup.Elements.Add(ozetItem);
         anaGrup.Elements.Add(MenuOgesiOlustur("Üyeler", typeof(Views.UyelerView)));
         anaGrup.Elements.Add(MenuOgesiOlustur("Antrenörler", typeof(Views.AntrenorlerView)));
         anaGrup.Elements.Add(MenuOgesiOlustur("Üyelik Paketleri", typeof(Views.PaketlerView)));
            anaGrup.Elements.Add(MenuOgesiOlustur("Ödemeler", typeof(Views.OdemelerView)));
            anaGrup.Elements.Add(MenuOgesiOlustur("Giriş Kayıtları", typeof(Views.GirisKayitlariView)));
            anaGrup.Elements.Add(MenuOgesiOlustur("AI Asistan", typeof(Views.AiAsistanView)));


            navigationAccordion.SelectElement(ozetItem);
     }

     private static AccordionControlElement MenuOgesiOlustur(string metin, Type viewType)
     {
         return new AccordionControlElement
         {
             Style = ElementStyle.Item,
             Text = metin,
             Tag = viewType
         };
     }


        void OnSelectedAccordionElementChanged(object sender, SelectedElementChangedEventArgs e)
        {
            if (e.Element?.Tag is not Type viewType)
            {
                return;
            }
            documentManager1.View.AddOrActivateDocument(
                x => x.Control.GetType() == viewType,
                () => (Control)Services.GetRequiredService(viewType));
        }

        public IServiceProvider Services { get; private set; } = null!;

        void InitAccentColors()
        {
            SkinHelper.InitTrackWindowsAppMode(bciTrackWindowsAppMode);
            bciTrackWindowsAppMode.SuperTip = new SuperToolTip();
            bciTrackWindowsAppMode.SuperTip.Items.Add("Bu ayar WXI, Basic ve Bezier temalarında kullanılabilir.");
            bciTrackWindowsAppMode.SuperTip.Items[0].Appearance.FontStyleDelta = FontStyle.Bold;
            SkinHelper.InitResetToOriginalPalette(bciOriginalPalette);
            SkinHelper.InitTrackWindowsAccentColor(bciTrackWindowsAccentColor);
            SkinHelper.InitCustomAccentColor(Ribbon.Manager, bbiCustomColors);
            bbiCustomColors.SuperTip = new SuperToolTip();
            bbiCustomColors.SuperTip.Items.Add("Özel vurgu rengi.");
            bbiCustomColors.SuperTip.Items[0].Appearance.FontStyleDelta = FontStyle.Bold;
            SkinHelper.InitCustomAccentColor2(Ribbon.Manager, bbiCustomColors2);
            bbiCustomColors2.SuperTip = new SuperToolTip();
            bbiCustomColors2.SuperTip.Items.Add("İkinci özel vurgu rengi.");
            bbiCustomColors2.SuperTip.Items[0].Appearance.FontStyleDelta = FontStyle.Bold;
        }

        void tabbedView1_DocumentActivated(object sender, DevExpress.XtraBars.Docking2010.Views.DocumentEventArgs e)
        {
            var element = navigationAccordion.Elements[0].Elements
                .FirstOrDefault(x => x.Tag is Type t && t == e.Document.Control.GetType());
            if (element != null)
                navigationAccordion.SelectedElement = element;
        }

        void tabbedView1_DocumentAdded(object sender, DevExpress.XtraBars.Docking2010.Views.DocumentEventArgs e)
        {
            var element = navigationAccordion.Elements[0].Elements
                .FirstOrDefault(x => x.Tag is Type t && t == e.Document.Control.GetType());
            if (element != null)
                e.Document.Caption = element.Text;
        }
    }
}
