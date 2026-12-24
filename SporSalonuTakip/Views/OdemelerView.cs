using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using SporSalonuTakip.Core;
using SporSalonuTakip.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace SporSalonuTakip.Views
{
    public class OdemelerView : XtraUserControl
    {
        private readonly OdemeServisi _odemeServisi;
        private readonly UyeServisi _uyeServisi;
        private readonly CultureInfo _trKultur = new("tr-TR");

        private TextEdit _aramaEdit = null!;
        private ComboBoxEdit _yontemFiltreCombo = null!;
        private GridControl _gridControl = null!;
        private GridView _gridView = null!;
        private LabelControl _altBilgiLabel = null!;

        public OdemelerView(OdemeServisi odemeServisi, UyeServisi uyeServisi)
        {
            _odemeServisi = odemeServisi ?? throw new ArgumentNullException(nameof(odemeServisi));
            _uyeServisi = uyeServisi ?? throw new ArgumentNullException(nameof(uyeServisi));

            ArayuzuOlustur();
            Load += (_, _) => VerileriYukle();
        }

        private void ArayuzuOlustur()
        {
            Padding = new Padding(12);

            var baslikLabel = new LabelControl
            {
                Text = "Ödeme Takibi",
                Dock = DockStyle.Top,
                Height = 38,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            baslikLabel.Appearance.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            baslikLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;

            var aracPaneli = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 60,
                BorderStyle = BorderStyles.NoBorder,
                Padding = new Padding(0, 4, 0, 4)
            };

            var filtreTablosu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 0, 8, 0)
            };
            filtreTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64f));
            filtreTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f));
            filtreTablosu.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            _aramaEdit = new TextEdit { Dock = DockStyle.Fill, Margin = new Padding(0, 3, 6, 3) };
            _aramaEdit.Properties.NullValuePrompt = "Üye adı veya açıklama ara...";
            _aramaEdit.Properties.NullValuePromptShowForEmptyValue = true;
            _aramaEdit.EditValueChanged += (_, _) => VerileriYukle();

            _yontemFiltreCombo = new ComboBoxEdit { Dock = DockStyle.Fill, Margin = new Padding(0, 3, 0, 3) };
            _yontemFiltreCombo.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _yontemFiltreCombo.Properties.Items.AddRange(new object[]
            {
                "Tümü",
                "Kredi Kartı",
                "Nakit",
                "Havale / EFT"
            });
            _yontemFiltreCombo.SelectedIndex = 0;
            _yontemFiltreCombo.SelectedIndexChanged += (_, _) => VerileriYukle();

            filtreTablosu.Controls.Add(_aramaEdit, 0, 0);
            filtreTablosu.Controls.Add(_yontemFiltreCombo, 1, 0);

            var butonAkisi = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,

                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(4, 1, 0, 0)
            };
            butonAkisi.Controls.Add(ButonOlustur("Yeni Ödeme", 104, (_, _) => YeniOdemeAc()));
            butonAkisi.Controls.Add(ButonOlustur("Sil", 58, (_, _) => SeciliOdemeyiSil()));
            butonAkisi.Controls.Add(ButonOlustur("Yenile", 72, (_, _) => VerileriYukle()));
            butonAkisi.Controls.Add(ButonOlustur("PDF İndir", 92, (_, _) => PdfDisaAktar()));


            aracPaneli.Controls.Add(filtreTablosu);
            aracPaneli.Controls.Add(butonAkisi);

            _gridControl = new GridControl { Dock = DockStyle.Fill };
            _gridView = new GridView(_gridControl);
            _gridControl.MainView = _gridView;
            _gridControl.ViewCollection.Add(_gridView);

            _gridView.OptionsBehavior.Editable = false;
            _gridView.OptionsView.ShowGroupPanel = false;
            _gridView.OptionsView.ShowAutoFilterRow = true;
            _gridView.OptionsView.ColumnAutoWidth = true;
            _gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
            _gridView.RowHeight = 28;

            SutunlariEkle();

            _altBilgiLabel = new LabelControl
            {
                Dock = DockStyle.Bottom,
                Height = 36,
                AutoSizeMode = LabelAutoSizeMode.None,
                Text = "Toplam 0 ödeme"
            };
            _altBilgiLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            _altBilgiLabel.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            Controls.Add(_gridControl);
            Controls.Add(_altBilgiLabel);
            Controls.Add(aracPaneli);
            Controls.Add(baslikLabel);
        }

        private static SimpleButton ButonOlustur(string metin, int genislik, EventHandler tiklama)
        {
            var btn = new SimpleButton
            {
                Text = metin,
                AutoSize = true,
                MinimumSize = new Size(genislik, 36),
                Margin = new Padding(3, 4, 3, 4)
            };

            btn.Click += tiklama;
            return btn;
        }

        private void SutunlariEkle()
        {
            _gridView.Columns.Clear();
            int sira = 0;

            SutunTanimla("Id", "#", sira++, 46, HorzAlignment.Center);
            SutunTanimla("UyeAdi", "Üye", sira++, 165);

            var tutarSutun = SutunTanimla("Tutar", "Tutar", sira++, 115, HorzAlignment.Far);
            tutarSutun.DisplayFormat.FormatType = FormatType.Numeric;
            tutarSutun.DisplayFormat.FormatString = "C0";

            var tarihSutun = SutunTanimla("OdemeTarihi", "Ödeme Tarihi", sira++, 135, HorzAlignment.Center);
            tarihSutun.DisplayFormat.FormatType = FormatType.DateTime;
            tarihSutun.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";

            SutunTanimla("YontemMetni", "Ödeme Yöntemi", sira++, 120, HorzAlignment.Center);
            SutunTanimla("Aciklama", "Açıklama", sira, 260);
            var paketTutari = SutunTanimla(nameof(OdemeSatir.PaketTutari), "Paket Tutarı", 6, 120, HorzAlignment.Far);
            paketTutari.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            paketTutari.DisplayFormat.FormatString = "c0";

            var kalanBorc = SutunTanimla(nameof(OdemeSatir.KalanBorc), "Kalan Borç", 7, 120, HorzAlignment.Far);
            kalanBorc.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            kalanBorc.DisplayFormat.FormatString = "c0";

        }

        private GridColumn SutunTanimla(
            string alanAdi,
            string baslik,
            int index,
            int genislik,
            HorzAlignment hizalama = HorzAlignment.Near)
        {

            var sutun = new GridColumn
            {
                FieldName = alanAdi,
                Caption = baslik,
                VisibleIndex = index,
                Width = genislik
            };
            sutun.OptionsColumn.AllowEdit = false;
            sutun.AppearanceCell.TextOptions.HAlignment = hizalama;
            sutun.AppearanceHeader.TextOptions.HAlignment = hizalama;
            _gridView.Columns.Add(sutun);
            return sutun;
        }



        public void VerileriYukle()
        {
            var odemeler = _odemeServisi.TumOdemeleriGetir();

            OdemeYontemi? yontemFiltre = _yontemFiltreCombo.SelectedIndex switch
            {
                1 => OdemeYontemi.KrediKarti,
                2 => OdemeYontemi.Nakit,
                3 => OdemeYontemi.HavaleEft,
                _ => null
            };

            if (yontemFiltre.HasValue)
            {
                odemeler = odemeler.Where(o => o.Yontem == yontemFiltre.Value).ToList();
            }

            if (!string.IsNullOrWhiteSpace(_aramaEdit.Text))
            {
                var aranan = _aramaEdit.Text.Trim();
                odemeler = odemeler.Where(o =>
                    (o.Uye?.AdSoyad.Contains(aranan, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    o.Aciklama.Contains(aranan, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var toplamOdenenByUye = odemeler
     .GroupBy(o => o.UyeId)
     .ToDictionary(g => g.Key, g => g.Sum(x => x.Tutar));

            var satirlar = odemeler
                .Select(o => new OdemeSatir(o, toplamOdenenByUye.GetValueOrDefault(o.UyeId, 0)))
                .ToList();

            _gridControl.DataSource = satirlar;

            var toplam = satirlar.Sum(s => s.Tutar);
            _altBilgiLabel.Text = $"Gösterilen: {satirlar.Count} ödeme | Toplam Tutar: {toplam:c0}";
        }

        private void YeniOdemeAc()
        {
            var uyeler = _uyeServisi.TumUyeleriGetir();
            if (uyeler.Count == 0)
            {
                XtraMessageBox.Show(this, "Ödeme eklemek için önce en az bir üye kaydedin.", "Üye Yok",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new OdemeEkleForm(uyeler);
            if (form.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            _odemeServisi.OdemeEkle(form.OdemeSonucu);
            VerileriYukle();
        }

        private void SeciliOdemeyiSil()
        {
            if (_gridView.GetFocusedRow() is not OdemeSatir satir)
            {
                XtraMessageBox.Show(this, "Lütfen silmek için bir ödeme kaydı seçin.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var onay = XtraMessageBox.Show(
                this,
                $"{satir.UyeAdi} - {satir.Tutar.ToString("C0", _trKultur)} ödeme kaydını silmek istediğinize emin misiniz?",
                "Ödeme Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            _odemeServisi.OdemeSil(satir.Id);
            VerileriYukle();

        }
       
        

        // ▼▼▼ PdfDisaAktar() metodunu TAM BURAYA yapıştır ▼▼▼
        private void PdfDisaAktar()
        {
            using var kaydetDiyalog = new SaveFileDialog
            {
                Title = "Ödeme Raporunu PDF Olarak Kaydet",
                Filter = "PDF Dosyası (*.pdf)|*.pdf",
                FileName = $"Odemeler_Raporu_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
            };

            if (kaydetDiyalog.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            try
            {
                _gridControl.ExportToPdf(kaydetDiyalog.FileName);
                XtraMessageBox.Show(
                    this,
                    $"PDF raporu başarıyla kaydedildi:\n{kaydetDiyalog.FileName}",
                    "PDF Çıktısı Hazır",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    this,
                    $"PDF oluşturulurken hata oluştu: {ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }






        internal sealed class OdemeSatir
        {
            public Odeme Odeme { get; }
            public decimal ToplamOdenen { get; }

            public int Id => Odeme.Id;
            public string UyeAdi => Odeme.Uye?.AdSoyad ?? "-";
            public decimal Tutar => Odeme.Tutar;
            public DateTime OdemeTarihi => Odeme.OdemeTarihi;
            public string Aciklama => Odeme.Aciklama;

            // Yeni: Paket tutarı ve kalan borç hesabı
            public decimal PaketTutari => Odeme.Uye?.UyelikPaketi?.Ucret ?? 0m;


            public decimal KalanBorc => Math.Max(0m, PaketTutari - ToplamOdenen);

            public string YontemMetni => Odeme.Yontem switch
            {
                OdemeYontemi.Nakit => "Nakit",
                OdemeYontemi.KrediKarti => "Kredi Kartı",
                OdemeYontemi.HavaleEft => "Havale / EFT",
                _ => Odeme.Yontem.ToString()
            };

            public OdemeSatir(Odeme odeme, decimal toplamOdenen)
            {
                Odeme = odeme;
                ToplamOdenen = toplamOdenen;
            }
        }

        internal sealed class OdemeEkleForm : XtraForm
    {
            private readonly List<Uye> _uyeler;

            private LookUpEdit _uyeLookup = null!;
            private SpinEdit _tutarSpin = null!;
            private DateEdit _tarihEdit = null!;
            private ComboBoxEdit _yontemCombo = null!;
            private TextEdit _aciklamaEdit = null!;

            public Odeme OdemeSonucu { get; private set; } = null!;

            public OdemeEkleForm(List<Uye> uyeler)
            {
                _uyeler = uyeler;
                ArayuzuOlustur();
            }

            private void ArayuzuOlustur()
            {
                Text = "Yeni Ödeme Kaydı";
                Size = new Size(440, 330);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                Padding = new Padding(14);

                var tablo = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 5,
                    Padding = new Padding(4)
                };
                tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f));
                tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64f));

                _uyeLookup = new LookUpEdit();
                _uyeLookup.Properties.DataSource = _uyeler;
                _uyeLookup.Properties.DisplayMember = "AdSoyad";
                _uyeLookup.Properties.ValueMember = "Id";
                _uyeLookup.Properties.NullText = "Üye seçin...";
                _uyeLookup.Properties.BestFitMode = BestFitMode.BestFitResizePopup;
                _uyeLookup.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Üye"));
                _uyeLookup.Properties.Columns.Add(new LookUpColumnInfo("Telefon", "Telefon"));
                _uyeLookup.EditValueChanged += (_, _) =>
                {
                    if (_uyeLookup.EditValue is int seciliId)
                    {
                        var uye = _uyeler.FirstOrDefault(u => u.Id == seciliId);
                        if (uye?.UyelikPaketi != null)
                        {
                            _tutarSpin.Value = uye.UyelikPaketi.Ucret;
                            _aciklamaEdit.Text = $"{uye.UyelikPaketi.PaketAdi} ödemesi";
                        }
                    }
                };
                SatirEkle(tablo, 0, "Üye *", _uyeLookup);

                _tutarSpin = new SpinEdit();
                _tutarSpin.Properties.MinValue = 0;
                _tutarSpin.Properties.MaxValue = 1000000;
                _tutarSpin.Properties.IsFloatValue = true;
                _tutarSpin.Properties.EditMask = "N2";
                SatirEkle(tablo, 1, "Tutar (₺) *", _tutarSpin);

                _tarihEdit = new DateEdit { EditValue = DateTime.Today };
                _tarihEdit.Properties.DisplayFormat.FormatType = FormatType.DateTime;
                _tarihEdit.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
                _tarihEdit.Properties.EditFormat.FormatType = FormatType.DateTime;
                _tarihEdit.Properties.EditFormat.FormatString = "dd.MM.yyyy";
                _tarihEdit.Properties.EditMask = "dd.MM.yyyy";
                SatirEkle(tablo, 2, "Ödeme Tarihi", _tarihEdit);

                _yontemCombo = new ComboBoxEdit();
                _yontemCombo.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
                _yontemCombo.Properties.Items.AddRange(new object[] { "Kredi Kartı", "Nakit", "Havale / EFT" });
                _yontemCombo.SelectedIndex = 0;
                SatirEkle(tablo, 3, "Ödeme Yöntemi", _yontemCombo);

                _aciklamaEdit = new TextEdit();
                SatirEkle(tablo, 4, "Açıklama", _aciklamaEdit);

                var butonPaneli = new PanelControl
                {
                    Dock = DockStyle.Bottom,
                    Height = 48,
                    BorderStyle = BorderStyles.NoBorder,
                    Padding = new Padding(0, 8, 0, 0)
                };
                var kaydetButon = new SimpleButton { Text = "Kaydet", Dock = DockStyle.Right, Width = 100 };
                kaydetButon.Click += KaydetTiklandi;
                var bosluk = new Panel { Dock = DockStyle.Right, Width = 8 };
                var iptalButon = new SimpleButton { Text = "İptal", Dock = DockStyle.Right, Width = 90, DialogResult = DialogResult.Cancel };

                butonPaneli.Controls.Add(iptalButon);
                butonPaneli.Controls.Add(bosluk);
                butonPaneli.Controls.Add(kaydetButon);

                AcceptButton = kaydetButon;
                CancelButton = iptalButon;

                Controls.Add(tablo);
                Controls.Add(butonPaneli);

                if (_uyeler.Count > 0)
                    _uyeLookup.EditValue = _uyeler[0].Id;
            }

            private static void SatirEkle(TableLayoutPanel tablo, int satir, string etiket, Control kontrol)
            {
                tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));

                var label = new LabelControl { Text = etiket, Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None };
                label.Appearance.TextOptions.VAlignment = VertAlignment.Center;
                label.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

                kontrol.Dock = DockStyle.Fill;
                kontrol.Margin = new Padding(0, 5, 0, 5);

                tablo.Controls.Add(label, 0, satir);
                tablo.Controls.Add(kontrol, 1, satir);
            }

            private void KaydetTiklandi(object? sender, EventArgs e)
            {
                try
                {
                    if (_uyeLookup.EditValue is not int uyeId)
                    {
                        XtraMessageBox.Show(this, "Lütfen bir üye seçin.", "Eksik Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (_tutarSpin.Value <= 0)
                    {
                        XtraMessageBox.Show(this, "Ödeme tutarı 0'dan büyük olmalıdır.", "Geçersiz Tutar",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var yontem = _yontemCombo.SelectedIndex switch
                    {
                        1 => OdemeYontemi.Nakit,
                        2 => OdemeYontemi.HavaleEft,
                        _ => OdemeYontemi.KrediKarti
                    };

                    var seciliTarih = _tarihEdit.EditValue is DateTime dt ? dt.Date : DateTime.Today;
                    var odemeZamani = seciliTarih.Add(DateTime.Now.TimeOfDay);

                    OdemeSonucu = new Odeme
                    {
                        UyeId = uyeId,
                        Tutar = _tutarSpin.Value,
                        OdemeTarihi = odemeZamani,
                        Yontem = yontem,
                        Aciklama = _aciklamaEdit.Text.Trim()
                    };

                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show(this, ex.Message, "Doğrulama Hatası",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
