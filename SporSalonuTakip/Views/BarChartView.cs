using DevExpress.XtraEditors;
using SporSalonuTakip.Infrastructure;

namespace SporSalonuTakip.Views
{
    public partial class BarChartView : XtraUserControl
    {
        public BarChartView()
        {
            InitializeComponent();
        }

        public BarChartView(ICommonDataService dataService) : this()
        {
            chartDataBindingSource.DataSource = dataService.GetOrders();
        }
    }
}
