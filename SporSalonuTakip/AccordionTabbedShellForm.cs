using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Helpers;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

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
            donutChartViewAccordionElement.Tag = typeof(Views.DonutChartView);
            barChartViewAccordionElement.Tag = typeof(Views.BarChartView);
            areaStackedChartViewAccordionElement.Tag = typeof(Views.AreaStackedChartView);

            navigationAccordion.SelectElement(navigationAccordion.Elements[0].Elements[0]);
        }

        void OnSelectedAccordionElementChanged(object sender, SelectedElementChangedEventArgs e)
        {
            if (e.Element.Tag is not Type viewType)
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
            bciTrackWindowsAppMode.SuperTip.Items.Add("This setting is available for WXI, Basic, and Bezier skins.");
            bciTrackWindowsAppMode.SuperTip.Items[0].Appearance.FontStyleDelta = FontStyle.Bold;
            SkinHelper.InitResetToOriginalPalette(bciOriginalPalette);
            SkinHelper.InitTrackWindowsAccentColor(bciTrackWindowsAccentColor);
            SkinHelper.InitCustomAccentColor(Ribbon.Manager, bbiCustomColors);
            bbiCustomColors.SuperTip = new SuperToolTip();
            bbiCustomColors.SuperTip.Items.Add("Custom Accent Color.");
            bbiCustomColors.SuperTip.Items[0].Appearance.FontStyleDelta = FontStyle.Bold;
            SkinHelper.InitCustomAccentColor2(Ribbon.Manager, bbiCustomColors2);
            bbiCustomColors2.SuperTip = new SuperToolTip();
            bbiCustomColors2.SuperTip.Items.Add("Custom Accent Color 2.");
            bbiCustomColors2.SuperTip.Items[0].Appearance.FontStyleDelta = FontStyle.Bold;
        }

        void tabbedView1_DocumentActivated(object sender, DevExpress.XtraBars.Docking2010.Views.DocumentEventArgs e)
        {
            AccordionControlElement element = navigationAccordion.Elements[0].Elements
                 .First(x => (Type)x.Tag == e.Document.Control.GetType());
            navigationAccordion.SelectedElement = element;
        }

        void tabbedView1_DocumentAdded(object sender, DevExpress.XtraBars.Docking2010.Views.DocumentEventArgs e)
        {
            AccordionControlElement element = navigationAccordion.Elements[0].Elements
                .First(x => (Type)x.Tag == e.Document.Control.GetType());
            e.Document.Caption = element.Text;
        }
    }
}
