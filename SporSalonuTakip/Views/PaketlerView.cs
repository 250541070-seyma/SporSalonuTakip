using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using SporSalonuTakip.Core;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SporSalonuTakip.Views
{
    public class PaketlerView : XtraUserControl
    {
        private readonly IRepository<UyelikPaketi> _paketRepo;

        private TextEdit _aramaEdit = null!;
        private GridControl _gridControl = null!;
        private GridView _gridView = null!;
        private LabelControl _altBilgiLabel = null!;

        public PaketlerView(IRepository<UyelikPaketi> paketRepo)
        {
            _paketRepo = paketRepo ?? throw new ArgumentNullException(nameof(paketRepo));
            ArayuzuOlustur();
            Load += (_, _) => VerileriYukle();
        }

        private void ArayuzuOlustur()
        {
            Padding = new Padding(12);

            var baslikLabel = new LabelControl
            {
                Text = "Üyelik Paketleri",
                Dock = DockStyle.Top,
                Height = 38,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            baslikLabel.Appearance.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            baslikLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;

            var aracPaneli = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 46,
                BorderStyle = BorderStyles.NoBorder,
                Padding = new Padding(0, 6, 0, 6)
            };

            _aramaEdit = new TextEdit { Dock = DockStyle.Fill };
            _aramaEdit.Properties.NullValuePrompt = "Paket adı veya açıklama ara...";
            _aramaEdit.Properties.NullValuePromptShowForEmptyValue = true;
            _aramaEdit.EditValueChanged += (_, _) => VerileriYukle();

            var butonAkisi = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 345,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(8, 1, 0, 0)
            };
            butonAkisi.Controls.Add(ButonOlustur("Yeni Paket", 96, (_, _) => YeniPaketAc()));
            butonAkisi.Controls.Add(ButonOlustur("Düzenle", 76, (_, _) => SeciliPaketiDuzenle()));
            butonAkisi.Controls.Add(ButonOlustur("Sil", 58, (_, _) => SeciliPaketiSil()));
            butonAkisi.Controls.Add(ButonOlustur("Yenile", 72, (_, _) => VerileriYukle()));

            aracPaneli.Controls.Add(_aramaEdit);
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
            _gridView.DoubleClick += (_, _) =>
            {
                var hitInfo = _gridView.CalcHitInfo(_gridControl.PointToClient(Control.MousePosition));
                if (hitInfo.InRow || hitInfo.InRowCell)
                    SeciliPaketiDuzenle();
            };

            SutunlariEkle();

            _altBilgiLabel = new LabelControl
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                AutoSizeMode = LabelAutoSizeMode.None,
                Text = "Toplam 0 paket"
            };
            _altBilgiLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            _altBilgiLabel.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Regular);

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
                Width = genislik,
                Height = 30,
                Margin = new Padding(3, 1, 3, 1)
            };
            btn.Click += tiklama;
            return btn;
        }

        private void SutunlariEkle()
        {
            _gridView.Columns.Clear();
            int sira = 0;

            SutunTanimla("Id", "#", sira++, 46, HorzAlignment.Center);
            SutunTanimla("PaketAdi", "Paket Adı", sira++, 165);
            SutunTanimla("SureGun", "Süre (Gün)", sira++, 90, HorzAlignment.Center);

            var ucretSutun = SutunTanimla("Ucret", "Ücret", sira++, 105, HorzAlignment.Far);
            ucretSutun.DisplayFormat.FormatType = FormatType.Numeric;
            ucretSutun.DisplayFormat.FormatString = "C0";

            SutunTanimla("Aciklama", "Açıklama", sira++, 260);
            SutunTanimla("AktifMi", "Aktif", sira, 65, HorzAlignment.Center);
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
            var paketler = _paketRepo.TumunuGetir();

            if (!string.IsNullOrWhiteSpace(_aramaEdit.Text))
            {
                var aranan = _aramaEdit.Text.Trim();
                paketler = paketler.Where(p =>
                    p.PaketAdi.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                    p.Aciklama.Contains(aranan, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            paketler = paketler.OrderBy(p => p.SureGun).ThenBy(p => p.PaketAdi).ToList();
            _gridControl.DataSource = paketler;
            _altBilgiLabel.Text = $"Gösterilen: {paketler.Count} paket ({paketler.Count(p => p.AktifMi)} aktif)";
        }

        private UyelikPaketi? SeciliPaketGetir()
        {
            return _gridView.GetFocusedRow() as UyelikPaketi;
        }

        private void YeniPaketAc()
        {
            using var form = new PaketDuzenleForm();
            if (form.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            _paketRepo.Ekle(form.PaketSonucu);
            VerileriYukle();
        }

        private void SeciliPaketiDuzenle()
        {
            var paket = SeciliPaketGetir();
            if (paket == null)
            {
                XtraMessageBox.Show(this, "Lütfen düzenlemek için bir paket seçin.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var form = new PaketDuzenleForm(paket);
            if (form.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            _paketRepo.Guncelle(form.PaketSonucu);
            VerileriYukle();
        }

        private void SeciliPaketiSil()
        {
            var paket = SeciliPaketGetir();
            if (paket == null)
            {
                XtraMessageBox.Show(this, "Lütfen silmek için bir paket seçin.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var onay = XtraMessageBox.Show(
                this,
                $"{paket.PaketAdi} paketini silmek istediğinize emin misiniz?\n(Bu pakete bağlı üyelerin paket bilgisi boş kalacaktır.)",
                "Paket Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            _paketRepo.Sil(paket.Id);
            VerileriYukle();
        }

        private sealed class PaketDuzenleForm : XtraForm
        {
            private readonly UyelikPaketi? _mevcutPaket;

            private TextEdit _paketAdiEdit = null!;
            private SpinEdit _sureGunSpin = null!;
            private SpinEdit _ucretSpin = null!;
            private MemoEdit _aciklamaEdit = null!;
            private CheckEdit _aktifCheck = null!;

            public UyelikPaketi PaketSonucu { get; private set; } = null!;

            public PaketDuzenleForm(UyelikPaketi? mevcutPaket = null)
            {
                _mevcutPaket = mevcutPaket;
                ArayuzuOlustur();
                VerileriDoldur();
            }

            private void ArayuzuOlustur()
            {
                Text = _mevcutPaket == null ? "Yeni Üyelik Paketi" : "Üyelik Paketini Düzenle";
                Size = new Size(440, 385);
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
                tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35f));
                tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65f));

                _paketAdiEdit = new TextEdit();
                SatirEkle(tablo, 0, "Paket Adı *", _paketAdiEdit, 40f);

                _sureGunSpin = new SpinEdit();
                _sureGunSpin.Properties.MinValue = 1;
                _sureGunSpin.Properties.MaxValue = 3650;
                _sureGunSpin.Properties.IsFloatValue = false;
                _sureGunSpin.Properties.EditMask = "N0";
                SatirEkle(tablo, 1, "Süre (Gün) *", _sureGunSpin, 40f);

                _ucretSpin = new SpinEdit();
                _ucretSpin.Properties.MinValue = 0;
                _ucretSpin.Properties.MaxValue = 1000000;
                _ucretSpin.Properties.IsFloatValue = true;
                _ucretSpin.Properties.EditMask = "N2";
                SatirEkle(tablo, 2, "Ücret (₺) *", _ucretSpin, 40f);

                _aciklamaEdit = new MemoEdit();
                SatirEkle(tablo, 3, "Açıklama", _aciklamaEdit, 82f);

                _aktifCheck = new CheckEdit { Text = "Paket aktif (satışta)" };
                SatirEkle(tablo, 4, "Durum", _aktifCheck, 38f);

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

                CancelButton = iptalButon;

                Controls.Add(tablo);
                Controls.Add(butonPaneli);
            }

            private static void SatirEkle(TableLayoutPanel tablo, int satir, string etiket, Control kontrol, float yukseklik)
            {
                tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));

                var label = new LabelControl { Text = etiket, Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None };
                label.Appearance.TextOptions.VAlignment = VertAlignment.Center;
                label.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

                kontrol.Dock = DockStyle.Fill;
                kontrol.Margin = new Padding(0, 5, 0, 5);

                tablo.Controls.Add(label, 0, satir);
                tablo.Controls.Add(kontrol, 1, satir);
            }

            private void VerileriDoldur()
            {
                if (_mevcutPaket == null)
                {
                    _sureGunSpin.Value = 30;
                    _ucretSpin.Value = 1500m;
                    _aktifCheck.Checked = true;
                    return;
                }

                _paketAdiEdit.Text = _mevcutPaket.PaketAdi;
                _sureGunSpin.Value = _mevcutPaket.SureGun;
                _ucretSpin.Value = _mevcutPaket.Ucret;
                _aciklamaEdit.Text = _mevcutPaket.Aciklama;
                _aktifCheck.Checked = _mevcutPaket.AktifMi;
            }

            private void KaydetTiklandi(object? sender, EventArgs e)
            {
                try
                {
                    var ad = _paketAdiEdit.Text.Trim();
                    if (string.IsNullOrWhiteSpace(ad))
                    {
                        XtraMessageBox.Show(this, "Paket adı zorunludur.", "Eksik Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    PaketSonucu = new UyelikPaketi
                    {
                        Id = _mevcutPaket?.Id ?? 0,
                        OlusturulmaTarihi = _mevcutPaket?.OlusturulmaTarihi ?? DateTime.Now,
                        PaketAdi = ad,
                        SureGun = Convert.ToInt32(_sureGunSpin.Value),
                        Ucret = _ucretSpin.Value,
                        Aciklama = _aciklamaEdit.Text.Trim(),
                        AktifMi = _aktifCheck.Checked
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
