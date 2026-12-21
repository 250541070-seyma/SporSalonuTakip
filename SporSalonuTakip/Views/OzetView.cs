using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using SporSalonuTakip.Services;
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace SporSalonuTakip.Views
{
    public class OzetView : XtraUserControl
    {
        private readonly RaporServisi _raporServisi;
        private readonly CultureInfo _trKultur = new("tr-TR");

        private LabelControl _aktifDeger = null!;
        private LabelControl _aktifAlt = null!;
        private LabelControl _yakindaDeger = null!;
        private LabelControl _yakindaAlt = null!;
        private LabelControl _gelirDeger = null!;
        private LabelControl _gelirAlt = null!;
        private LabelControl _girisDeger = null!;
        private LabelControl _girisAlt = null!;

        private ChartControl _paketGrafigi = null!;
        private ChartControl _gelirGrafigi = null!;

        public OzetView(RaporServisi raporServisi)
        {
            _raporServisi = raporServisi ?? throw new ArgumentNullException(nameof(raporServisi));
            ArayuzuOlustur();
            Load += (_, _) => VerileriYukle();
        }

        private void ArayuzuOlustur()
        {
            Padding = new Padding(12);

            var ustPanel = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 52,
                BorderStyle = BorderStyles.NoBorder,
                Padding = new Padding(4, 6, 4, 6)
            };

            var baslikLabel = new LabelControl
            {
                Text = "Spor Salonu Özet Paneli",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            baslikLabel.Appearance.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            baslikLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;

            var yenileButon = new SimpleButton
            {
                Text = "Yenile",
                Dock = DockStyle.Right,
                Width = 100
            };
            yenileButon.Click += (_, _) => VerileriYukle();

            ustPanel.Controls.Add(baslikLabel);
            ustPanel.Controls.Add(yenileButon);

            var kpiPaneli = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 168,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(0, 6, 0, 10)
            };
            kpiPaneli.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            for (int i = 0; i < 4; i++)
            {
                kpiPaneli.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            }

            kpiPaneli.Controls.Add(KpiKartiOlustur("Aktif Üye", Color.FromArgb(37, 99, 235), out _aktifDeger, out _aktifAlt), 0, 0);
            kpiPaneli.Controls.Add(KpiKartiOlustur("Yakında Bitecek", Color.FromArgb(217, 119, 6), out _yakindaDeger, out _yakindaAlt), 1, 0);
            kpiPaneli.Controls.Add(KpiKartiOlustur("Bu Ayki Gelir", Color.FromArgb(22, 163, 74), out _gelirDeger, out _gelirAlt), 2, 0);
            kpiPaneli.Controls.Add(KpiKartiOlustur("Bugünkü Giriş", Color.FromArgb(124, 58, 237), out _girisDeger, out _girisAlt), 3, 0);

            var grafikPaneli = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            grafikPaneli.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            grafikPaneli.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            grafikPaneli.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            _paketGrafigi = new ChartControl { Dock = DockStyle.Fill, Margin = new Padding(6) };
            _gelirGrafigi = new ChartControl { Dock = DockStyle.Fill, Margin = new Padding(6) };

            grafikPaneli.Controls.Add(_paketGrafigi, 0, 0);
            grafikPaneli.Controls.Add(_gelirGrafigi, 1, 0);

            Controls.Add(grafikPaneli);
            Controls.Add(kpiPaneli);
            Controls.Add(ustPanel);
        }

        private static PanelControl KpiKartiOlustur(
            string baslik,
            Color vurguRengi,
            out LabelControl degerLabel,
            out LabelControl altLabel)
        {
            var kart = new PanelControl
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(6),
                Padding = new Padding(0)
            };

            var serit = new Panel
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = vurguRengi
            };

            var icTablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(12, 4, 8, 4)
            };
            icTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            icTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 28f));
            icTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 44f));
            icTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 28f));

            var baslikLabel = new LabelControl
            {
                Text = baslik,
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            baslikLabel.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            baslikLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;

            degerLabel = new LabelControl
            {
                Text = "0",
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            degerLabel.Appearance.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
            degerLabel.Appearance.ForeColor = vurguRengi;
            degerLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;

            altLabel = new LabelControl
            {
                Text = string.Empty,
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            altLabel.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            altLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;

            icTablo.Controls.Add(baslikLabel, 0, 0);
            icTablo.Controls.Add(degerLabel, 0, 1);
            icTablo.Controls.Add(altLabel, 0, 2);

            kart.Controls.Add(icTablo);
            kart.Controls.Add(serit);

            return kart;
        }

        public void VerileriYukle()
        {
            var ozet = _raporServisi.OzetGetir();

            _aktifDeger.Text = ozet.AktifUyeSayisi.ToString("N0", _trKultur);
            _aktifAlt.Text = $"Toplam {ozet.ToplamUyeSayisi} üye ({ozet.DondurulmusUyeSayisi} dondurulmuş)";

            _yakindaDeger.Text = ozet.YakindaBitecekUyeSayisi.ToString("N0", _trKultur);
            _yakindaAlt.Text = $"Önümüzdeki 7 gün ({ozet.SuresiDolmusUyeSayisi} süresi dolmuş)";

            _gelirDeger.Text = ozet.BuAykiGelir.ToString("C0", _trKultur);
            _gelirAlt.Text = $"Toplam: {ozet.ToplamGelir.ToString("C0", _trKultur)}";

            _girisDeger.Text = ozet.BugunkuGirisSayisi.ToString("N0", _trKultur);
            _girisAlt.Text = $"{ozet.AktifAntrenorSayisi} aktif antrenör";

            GrafikleriGuncelle();
        }

        private void GrafikleriGuncelle()
        {
            var paketDagilimi = _raporServisi.PaketDagilimiGetir();
            _paketGrafigi.Series.Clear();
            _paketGrafigi.Titles.Clear();
            _paketGrafigi.Titles.Add(new ChartTitle { Text = "Üye Paket Dağılımı" });

            var paketSerisi = new Series("Paketler", ViewType.Doughnut);
            foreach (var nokta in paketDagilimi)
            {
                paketSerisi.Points.Add(new SeriesPoint(nokta.Etiket, (double)nokta.Deger));
            }
            paketSerisi.LabelsVisibility = DefaultBoolean.True;
            paketSerisi.Label.TextPattern = "{A}: {V:N0} ({VP:P0})";

            _paketGrafigi.Series.Add(paketSerisi);
            _paketGrafigi.Legend.Visibility = DefaultBoolean.True;

            var aylikGelir = _raporServisi.SonAltiAyGelirGetir();
            _gelirGrafigi.Series.Clear();
            _gelirGrafigi.Titles.Clear();
            _gelirGrafigi.Titles.Add(new ChartTitle { Text = "Son 6 Ay Gelir" });

            var gelirSerisi = new Series("Aylık Gelir", ViewType.Bar);
            gelirSerisi.ArgumentScaleType = ScaleType.Qualitative;

            foreach (var nokta in aylikGelir)
            {
                gelirSerisi.Points.Add(new SeriesPoint(nokta.Etiket, (double)nokta.Deger));
            }
            gelirSerisi.LabelsVisibility = DefaultBoolean.True;
            gelirSerisi.Label.TextPattern = "{V:C0}";

            _gelirGrafigi.Series.Add(gelirSerisi);
            _gelirGrafigi.Legend.Visibility = DefaultBoolean.False;

            if (_gelirGrafigi.Diagram is XYDiagram diyagram)
            {
                diyagram.AxisY.Label.TextPattern = "{V:C0}";
                diyagram.AxisY.WholeRange.AlwaysShowZeroLevel = true;
            }
        }
    }
}
