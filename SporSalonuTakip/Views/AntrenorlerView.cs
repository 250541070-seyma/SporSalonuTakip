using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using SporSalonuTakip.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SporSalonuTakip.Views
{
    public class AntrenorlerView : XtraUserControl
    {
        private readonly IRepository<Antrenor> _antrenorRepo;

        private TextEdit _aramaEdit = null!;
        private GridControl _gridControl = null!;
        private GridView _gridView = null!;
        private LabelControl _altBilgiLabel = null!;

        public AntrenorlerView(IRepository<Antrenor> antrenorRepo)
        {
            _antrenorRepo = antrenorRepo ?? throw new ArgumentNullException(nameof(antrenorRepo));
            ArayuzuOlustur();
            Load += (_, _) => VerileriYukle();
        }

        private void ArayuzuOlustur()
        {
            Padding = new Padding(12);

            var baslikLabel = new LabelControl
            {
                Text = "Antrenör Yönetimi",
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
            _aramaEdit.Properties.NullValuePrompt = "Ad, soyad, uzmanlık veya telefon ara...";
            _aramaEdit.Properties.NullValuePromptShowForEmptyValue = true;
            _aramaEdit.EditValueChanged += (_, _) => VerileriYukle();

            var butonAkisi = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 360,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(8, 1, 0, 0)
            };
            butonAkisi.Controls.Add(ButonOlustur("Yeni Antrenör", 110, (_, _) => YeniAntrenorAc()));
            butonAkisi.Controls.Add(ButonOlustur("Düzenle", 76, (_, _) => SeciliAntrenoruDuzenle()));
            butonAkisi.Controls.Add(ButonOlustur("Sil", 58, (_, _) => SeciliAntrenoruSil()));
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
                    SeciliAntrenoruDuzenle();
            };

            SutunlariEkle();

            _altBilgiLabel = new LabelControl
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                AutoSizeMode = LabelAutoSizeMode.None,
                Text = "Toplam 0 antrenör"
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
            SutunTanimla("AdSoyad", "Ad Soyad", sira++, 145);
            SutunTanimla("UzmanlikAlani", "Uzmanlık Alanı", sira++, 185);
            SutunTanimla("DeneyimYili", "Deneyim (Yıl)", sira++, 92, HorzAlignment.Center);

            var ucretSutun = SutunTanimla("SaatlikUcret", "Saatlik Ücret", sira++, 105, HorzAlignment.Far);
            ucretSutun.DisplayFormat.FormatType = FormatType.Numeric;
            ucretSutun.DisplayFormat.FormatString = "C0";

            SutunTanimla("Telefon", "Telefon", sira++, 115);
            SutunTanimla("Email", "E-posta", sira++, 175);
            SutunTanimla("AktifMi", "Aktif", sira, 60, HorzAlignment.Center);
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
            var antrenorler = _antrenorRepo.TumunuGetir();

            if (!string.IsNullOrWhiteSpace(_aramaEdit.Text))
            {
                var aranan = _aramaEdit.Text.Trim();
                antrenorler = antrenorler.Where(a =>
                    a.AdSoyad.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                    a.UzmanlikAlani.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                    a.Telefon.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                    a.Email.Contains(aranan, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            antrenorler = antrenorler.OrderBy(a => a.Ad).ThenBy(a => a.Soyad).ToList();
            _gridControl.DataSource = antrenorler;
            _altBilgiLabel.Text = $"Gösterilen: {antrenorler.Count} antrenör ({antrenorler.Count(a => a.AktifMi)} aktif)";
        }

        private Antrenor? SeciliAntrenorGetir()
        {
            return _gridView.GetFocusedRow() as Antrenor;
        }

        private void YeniAntrenorAc()
        {
            using var form = new AntrenorDuzenleForm();
            if (form.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            _antrenorRepo.Ekle(form.AntrenorSonucu);
            VerileriYukle();
        }

        private void SeciliAntrenoruDuzenle()
        {
            var antrenor = SeciliAntrenorGetir();
            if (antrenor == null)
            {
                XtraMessageBox.Show(this, "Lütfen düzenlemek için bir antrenör seçin.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var form = new AntrenorDuzenleForm(antrenor);
            if (form.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            _antrenorRepo.Guncelle(form.AntrenorSonucu);
            VerileriYukle();
        }

        private void SeciliAntrenoruSil()
        {
            var antrenor = SeciliAntrenorGetir();
            if (antrenor == null)
            {
                XtraMessageBox.Show(this, "Lütfen silmek için bir antrenör seçin.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var onay = XtraMessageBox.Show(
                this,
                $"{antrenor.AdSoyad} kaydını silmek istediğinize emin misiniz?\n(Bu antrenöre bağlı üyelerin antrenör bilgisi boş kalacaktır.)",
                "Antrenör Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            _antrenorRepo.Sil(antrenor.Id);
            VerileriYukle();
        }

        private sealed class AntrenorDuzenleForm : XtraForm
        {
            private readonly Antrenor? _mevcutAntrenor;

            private TextEdit _adEdit = null!;
            private TextEdit _soyadEdit = null!;
            private TextEdit _telefonEdit = null!;
            private TextEdit _emailEdit = null!;
            private ComboBoxEdit _cinsiyetCombo = null!;
            private TextEdit _uzmanlikEdit = null!;
            private SpinEdit _deneyimSpin = null!;
            private SpinEdit _ucretSpin = null!;
            private CheckEdit _aktifCheck = null!;

            public Antrenor AntrenorSonucu { get; private set; } = null!;

            public AntrenorDuzenleForm(Antrenor? mevcutAntrenor = null)
            {
                _mevcutAntrenor = mevcutAntrenor;
                ArayuzuOlustur();
                VerileriDoldur();
            }

            private void ArayuzuOlustur()
            {
                Text = _mevcutAntrenor == null ? "Yeni Antrenör Ekle" : "Antrenör Bilgilerini Düzenle";
                Size = new Size(460, 500);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                Padding = new Padding(14);

                var tablo = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 9,
                    Padding = new Padding(4)
                };
                tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37f));
                tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 63f));

                int satir = 0;
                _adEdit = new TextEdit();
                SatirEkle(tablo, satir++, "Ad *", _adEdit);

                _soyadEdit = new TextEdit();
                SatirEkle(tablo, satir++, "Soyad *", _soyadEdit);

                _telefonEdit = new TextEdit();
                SatirEkle(tablo, satir++, "Telefon", _telefonEdit);

                _emailEdit = new TextEdit();
                SatirEkle(tablo, satir++, "E-posta", _emailEdit);

                _cinsiyetCombo = new ComboBoxEdit();
                _cinsiyetCombo.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
                _cinsiyetCombo.Properties.Items.AddRange(new object[]
                {
                    new SecimOgesi<Cinsiyet>(Cinsiyet.Belirtilmedi, "Belirtilmedi"),
                    new SecimOgesi<Cinsiyet>(Cinsiyet.Kadin, "Kadın"),
                    new SecimOgesi<Cinsiyet>(Cinsiyet.Erkek, "Erkek")
                });
                SatirEkle(tablo, satir++, "Cinsiyet", _cinsiyetCombo);

                _uzmanlikEdit = new TextEdit();
                SatirEkle(tablo, satir++, "Uzmanlık Alanı", _uzmanlikEdit);

                _deneyimSpin = new SpinEdit();
                _deneyimSpin.Properties.MinValue = 0;
                _deneyimSpin.Properties.MaxValue = 60;
                _deneyimSpin.Properties.IsFloatValue = false;
                _deneyimSpin.Properties.EditMask = "N0";
                SatirEkle(tablo, satir++, "Deneyim (Yıl)", _deneyimSpin);

                _ucretSpin = new SpinEdit();
                _ucretSpin.Properties.MinValue = 0;
                _ucretSpin.Properties.MaxValue = 100000;
                _ucretSpin.Properties.IsFloatValue = true;
                _ucretSpin.Properties.EditMask = "N2";
                SatirEkle(tablo, satir++, "Saatlik Ücret (₺)", _ucretSpin);

                _aktifCheck = new CheckEdit { Text = "Aktif olarak çalışıyor" };
                SatirEkle(tablo, satir, "Durum", _aktifCheck);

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

            private void VerileriDoldur()
            {
                if (_mevcutAntrenor == null)
                {
                    _cinsiyetCombo.SelectedIndex = 0;
                    _aktifCheck.Checked = true;
                    return;
                }

                _adEdit.Text = _mevcutAntrenor.Ad;
                _soyadEdit.Text = _mevcutAntrenor.Soyad;
                _telefonEdit.Text = _mevcutAntrenor.Telefon;
                _emailEdit.Text = _mevcutAntrenor.Email;
                _uzmanlikEdit.Text = _mevcutAntrenor.UzmanlikAlani;
                _deneyimSpin.Value = _mevcutAntrenor.DeneyimYili;
                _ucretSpin.Value = _mevcutAntrenor.SaatlikUcret;
                _aktifCheck.Checked = _mevcutAntrenor.AktifMi;

                for (int i = 0; i < _cinsiyetCombo.Properties.Items.Count; i++)
                {
                    if (_cinsiyetCombo.Properties.Items[i] is SecimOgesi<Cinsiyet> oge &&
                        EqualityComparer<Cinsiyet>.Default.Equals(oge.Deger, _mevcutAntrenor.Cinsiyet))
                    {
                        _cinsiyetCombo.SelectedIndex = i;
                        return;
                    }
                }
                _cinsiyetCombo.SelectedIndex = 0;
            }

            private void KaydetTiklandi(object? sender, EventArgs e)
            {
                try
                {
                    var ad = _adEdit.Text.Trim();
                    var soyad = _soyadEdit.Text.Trim();

                    if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad))
                    {
                        XtraMessageBox.Show(this, "Ad ve soyad alanları zorunludur.", "Eksik Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var cinsiyet = (_cinsiyetCombo.SelectedItem as SecimOgesi<Cinsiyet>)?.Deger ?? Cinsiyet.Belirtilmedi;

                    AntrenorSonucu = new Antrenor
                    {
                        Id = _mevcutAntrenor?.Id ?? 0,
                        OlusturulmaTarihi = _mevcutAntrenor?.OlusturulmaTarihi ?? DateTime.Now,
                        Ad = ad,
                        Soyad = soyad,
                        Telefon = _telefonEdit.Text.Trim(),
                        Email = _emailEdit.Text.Trim(),
                        Cinsiyet = cinsiyet,
                        UzmanlikAlani = _uzmanlikEdit.Text.Trim(),
                        DeneyimYili = Convert.ToInt32(_deneyimSpin.Value),
                        SaatlikUcret = _ucretSpin.Value,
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

            private sealed class SecimOgesi<T>
            {
                public T Deger { get; }
                public string Metin { get; }

                public SecimOgesi(T deger, string metin)
                {
                    Deger = deger;
                    Metin = metin;
                }

                public override string ToString() => Metin;
            }
        }
    }
}
