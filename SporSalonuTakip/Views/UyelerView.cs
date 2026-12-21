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
using System.Linq;
using System.Windows.Forms;

namespace SporSalonuTakip.Views
{
    public class UyelerView : XtraUserControl
    {
        private readonly UyeServisi _uyeServisi;
        private readonly OdemeServisi _odemeServisi;
        private readonly IRepository<UyelikPaketi> _paketRepo;
        private readonly IRepository<Antrenor> _antrenorRepo;

        private TextEdit _aramaEdit = null!;
        private ComboBoxEdit _durumFiltreCombo = null!;
        private GridControl _gridControl = null!;
        private GridView _gridView = null!;
        private LabelControl _altBilgiLabel = null!;

        public UyelerView(
            UyeServisi uyeServisi,
            OdemeServisi odemeServisi,
            IRepository<UyelikPaketi> paketRepo,
            IRepository<Antrenor> antrenorRepo)
        {
            _uyeServisi = uyeServisi ?? throw new ArgumentNullException(nameof(uyeServisi));
            _odemeServisi = odemeServisi ?? throw new ArgumentNullException(nameof(odemeServisi));
            _paketRepo = paketRepo ?? throw new ArgumentNullException(nameof(paketRepo));
            _antrenorRepo = antrenorRepo ?? throw new ArgumentNullException(nameof(antrenorRepo));

            ArayuzuOlustur();
            Load += (_, _) => VerileriYukle();
        }

        private void ArayuzuOlustur()
        {
            Padding = new Padding(12);

            var baslikLabel = new LabelControl
            {
                Text = "Üye Yönetimi",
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

            var filtreTablosu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 0, 8, 0)
            };
            filtreTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));
            filtreTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
            filtreTablosu.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            _aramaEdit = new TextEdit { Dock = DockStyle.Fill, Margin = new Padding(0, 3, 6, 3) };
            _aramaEdit.Properties.NullValuePrompt = "Ad, soyad, telefon veya e-posta ara...";
            _aramaEdit.Properties.NullValuePromptShowForEmptyValue = true;
            _aramaEdit.EditValueChanged += (_, _) => VerileriYukle();

            _durumFiltreCombo = new ComboBoxEdit { Dock = DockStyle.Fill, Margin = new Padding(0, 3, 0, 3) };
            _durumFiltreCombo.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _durumFiltreCombo.Properties.Items.AddRange(new object[]
            {
                "Tümü",
                "Aktif",
                "Yakında Bitecek",
                "Süresi Dolmuş",
                "Dondurulmuş",
                "Pasif"
            });
            _durumFiltreCombo.SelectedIndex = 0;
            _durumFiltreCombo.SelectedIndexChanged += (_, _) => VerileriYukle();

            filtreTablosu.Controls.Add(_aramaEdit, 0, 0);
            filtreTablosu.Controls.Add(_durumFiltreCombo, 1, 0);

            var butonAkisi = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 448,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(4, 1, 0, 0)
            };

            butonAkisi.Controls.Add(ButonOlustur("Yeni Üye", 84, (_, _) => YeniUyeAc()));
            butonAkisi.Controls.Add(ButonOlustur("Düzenle", 76, (_, _) => SeciliUyeyiDuzenle()));
            butonAkisi.Controls.Add(ButonOlustur("Paket Yenile", 96, (_, _) => SeciliUyeyePaketYenile()));
            butonAkisi.Controls.Add(ButonOlustur("Sil", 58, (_, _) => SeciliUyeyiSil()));
            butonAkisi.Controls.Add(ButonOlustur("Yenile", 72, (_, _) => VerileriYukle()));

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
            _gridView.RowStyle += GridSatirRenklendir;
            _gridView.DoubleClick += (_, _) =>
            {
                var hitInfo = _gridView.CalcHitInfo(_gridControl.PointToClient(Control.MousePosition));
                if (hitInfo.InRow || hitInfo.InRowCell)
                    SeciliUyeyiDuzenle();
            };

            SutunlariEkle();

            _altBilgiLabel = new LabelControl
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                AutoSizeMode = LabelAutoSizeMode.None,
                Text = "Toplam 0 üye"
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
            SutunTanimla("Telefon", "Telefon", sira++, 115);
            SutunTanimla("PaketAdi", "Paket", sira++, 125);
            SutunTanimla("AntrenorAdi", "Antrenör", sira++, 120);

            var bitisSutun = SutunTanimla("BitisTarihi", "Bitiş Tarihi", sira++, 95, HorzAlignment.Center);
            bitisSutun.DisplayFormat.FormatType = FormatType.DateTime;
            bitisSutun.DisplayFormat.FormatString = "dd.MM.yyyy";

            SutunTanimla("KalanGun", "Kalan Gün", sira++, 78, HorzAlignment.Center);
            SutunTanimla("DurumMetni", "Durum", sira++, 135, HorzAlignment.Center);

            var vkiSutun = SutunTanimla("VucutKitleIndeksi", "VKİ", sira, 62, HorzAlignment.Center);
            vkiSutun.DisplayFormat.FormatType = FormatType.Numeric;
            vkiSutun.DisplayFormat.FormatString = "N1";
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

        private void GridSatirRenklendir(object sender, RowStyleEventArgs e)
        {
            if (e.RowHandle < 0 || e.RowHandle == _gridView.FocusedRowHandle)
                return;

            if (_gridView.GetRow(e.RowHandle) is not UyeSatir satir)
                return;

            if (satir.Durum == UyelikDurumu.SuresiDolmus)
            {
                e.Appearance.BackColor = Color.FromArgb(254, 226, 226);
                e.Appearance.ForeColor = Color.FromArgb(127, 29, 29);
            }
            else if (satir.Durum == UyelikDurumu.Aktif && satir.KalanGun <= 7)
            {
                e.Appearance.BackColor = Color.FromArgb(254, 243, 199);
                e.Appearance.ForeColor = Color.FromArgb(120, 53, 15);
            }
            else if (satir.Durum == UyelikDurumu.Dondurulmus)
            {
                e.Appearance.BackColor = Color.FromArgb(226, 232, 240);
                e.Appearance.ForeColor = Color.FromArgb(51, 65, 85);
            }
        }

        public void VerileriYukle()
        {
            var filtreSecimi = _durumFiltreCombo.SelectedItem?.ToString() ?? "Tümü";
            UyelikDurumu? durumFiltresi = filtreSecimi switch
            {
                "Aktif" => UyelikDurumu.Aktif,
                "Yakında Bitecek" => UyelikDurumu.Aktif,
                "Süresi Dolmuş" => UyelikDurumu.SuresiDolmus,
                "Dondurulmuş" => UyelikDurumu.Dondurulmus,
                "Pasif" => UyelikDurumu.Pasif,
                _ => null
            };

            var uyeler = _uyeServisi.Ara(_aramaEdit.Text, durumFiltresi);

            if (filtreSecimi == "Yakında Bitecek")
            {
                uyeler = uyeler.Where(u => u.BitisTarihi.HasValue && u.KalanGun <= 7).ToList();
            }

            var satirlar = uyeler.Select(u => new UyeSatir(u)).ToList();
            _gridControl.DataSource = satirlar;

            _altBilgiLabel.Text = $"Gösterilen: {satirlar.Count} üye  |  Kırmızı: Süresi dolmuş  •  Sarı: 7 gün ve altı kalan  •  Gri: Dondurulmuş";
        }

        private Uye? SeciliUyeGetir()
        {
            return _gridView.GetFocusedRow() is UyeSatir satir ? satir.Uye : null;
        }

        private void YeniUyeAc()
        {
            var paketler = _paketRepo.Filtrele(p => p.AktifMi);
            var antrenorler = _antrenorRepo.Filtrele(a => a.AktifMi);

            using var form = new UyeDuzenleForm(paketler, antrenorler);
            if (form.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            _uyeServisi.UyeEkle(form.UyeSonucu);
            VerileriYukle();
        }

        private void SeciliUyeyiDuzenle()
        {
            var uye = SeciliUyeGetir();
            if (uye == null)
            {
                XtraMessageBox.Show(this, "Lütfen düzenlemek için bir üye seçin.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var paketler = _paketRepo.Filtrele(p => p.AktifMi);
            var antrenorler = _antrenorRepo.Filtrele(a => a.AktifMi);

            using var form = new UyeDuzenleForm(paketler, antrenorler, uye);
            if (form.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            _uyeServisi.UyeGuncelle(form.UyeSonucu);
            VerileriYukle();
        }

        private void SeciliUyeyiSil()
        {
            var uye = SeciliUyeGetir();
            if (uye == null)
            {
                XtraMessageBox.Show(this, "Lütfen silmek için bir üye seçin.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var onay = XtraMessageBox.Show(
                this,
                $"{uye.AdSoyad} kaydını (ilişkili ödeme ve giriş kayıtlarıyla birlikte) silmek istediğinize emin misiniz?",
                "Üye Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            _uyeServisi.UyeSil(uye.Id);
            VerileriYukle();
        }

        private void SeciliUyeyePaketYenile()
        {
            var uye = SeciliUyeGetir();
            if (uye == null)
            {
                XtraMessageBox.Show(this, "Lütfen paket yenilemek için bir üye seçin.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var paketler = _paketRepo.Filtrele(p => p.AktifMi);
            if (paketler.Count == 0)
            {
                XtraMessageBox.Show(this, "Tanımlı aktif üyelik paketi bulunamadı.", "Paket Yok",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new XtraForm
            {
                Text = "Üyelik Paketi Yenile",
                Size = new Size(410, 290),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                Padding = new Padding(14)
            };

            var tablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 5
            };
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));
            for (int i = 0; i < 5; i++)
                tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));

            var uyeLabel = new LabelControl { Text = uye.AdSoyad, Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None };
            uyeLabel.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            uyeLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;

            var paketLookup = new LookUpEdit { Dock = DockStyle.Fill, Margin = new Padding(0, 5, 0, 5) };
            paketLookup.Properties.DataSource = paketler;
            paketLookup.Properties.DisplayMember = "PaketAdi";
            paketLookup.Properties.ValueMember = "Id";
            paketLookup.Properties.BestFitMode = BestFitMode.BestFitResizePopup;
            paketLookup.Properties.Columns.Add(new LookUpColumnInfo("PaketAdi", "Paket"));
            paketLookup.Properties.Columns.Add(new LookUpColumnInfo("SureGun", "Gün"));
            paketLookup.Properties.Columns.Add(new LookUpColumnInfo("Ucret", "Ücret"));
            paketLookup.EditValue = uye.UyelikPaketiId ?? paketler[0].Id;

            var baslangicEdit = new DateEdit
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 5, 0, 5),
                EditValue = uye.BitisTarihi.HasValue && uye.BitisTarihi.Value.Date >= DateTime.Today
                    ? uye.BitisTarihi.Value.Date
                    : DateTime.Today
            };
            baslangicEdit.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            baslangicEdit.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            baslangicEdit.Properties.EditMask = "dd.MM.yyyy";

            var odemeCheck = new CheckEdit
            {
                Text = "Ödeme kaydını da oluştur",
                Checked = true,
                Dock = DockStyle.Fill
            };

            var yontemCombo = new ComboBoxEdit { Dock = DockStyle.Fill, Margin = new Padding(0, 5, 0, 5) };
            yontemCombo.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            yontemCombo.Properties.Items.AddRange(new object[] { "Kredi Kartı", "Nakit", "Havale / EFT" });
            yontemCombo.SelectedIndex = 0;

            tablo.Controls.Add(KucukEtiket("Üye"), 0, 0);
            tablo.Controls.Add(uyeLabel, 1, 0);
            tablo.Controls.Add(KucukEtiket("Yeni Paket"), 0, 1);
            tablo.Controls.Add(paketLookup, 1, 1);
            tablo.Controls.Add(KucukEtiket("Başlangıç"), 0, 2);
            tablo.Controls.Add(baslangicEdit, 1, 2);
            tablo.Controls.Add(KucukEtiket("Ödeme Yöntemi"), 0, 3);
            tablo.Controls.Add(yontemCombo, 1, 3);
            tablo.Controls.Add(odemeCheck, 1, 4);

            var butonPaneli = new PanelControl { Dock = DockStyle.Bottom, Height = 44, BorderStyle = BorderStyles.NoBorder };
            var yenileBtn = new SimpleButton { Text = "Yenile", Dock = DockStyle.Right, Width = 96, DialogResult = DialogResult.OK };
            var bosluk = new Panel { Dock = DockStyle.Right, Width = 8 };
            var iptalBtn = new SimpleButton { Text = "İptal", Dock = DockStyle.Right, Width = 84, DialogResult = DialogResult.Cancel };
            butonPaneli.Controls.Add(iptalBtn);
            butonPaneli.Controls.Add(bosluk);
            butonPaneli.Controls.Add(yenileBtn);

            dialog.AcceptButton = yenileBtn;
            dialog.CancelButton = iptalBtn;
            dialog.Controls.Add(tablo);
            dialog.Controls.Add(butonPaneli);

            if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            if (paketLookup.EditValue is not int seciliPaketId)
                return;

            var baslangic = baslangicEdit.EditValue is DateTime bt ? bt.Date : DateTime.Today;
            var seciliPaket = paketler.First(p => p.Id == seciliPaketId);

            _uyeServisi.PaketYenile(uye.Id, seciliPaketId, baslangic);

            if (odemeCheck.Checked)
            {
                var yontem = yontemCombo.SelectedIndex switch
                {
                    1 => OdemeYontemi.Nakit,
                    2 => OdemeYontemi.HavaleEft,
                    _ => OdemeYontemi.KrediKarti
                };
                _odemeServisi.OdemeEkle(new Odeme
                {
                    UyeId = uye.Id,
                    Tutar = seciliPaket.Ucret,
                    OdemeTarihi = DateTime.Now,
                    Yontem = yontem,
                    Aciklama = $"{seciliPaket.PaketAdi} yenileme"
                });
            }

            VerileriYukle();
            XtraMessageBox.Show(this, $"{uye.AdSoyad} için {seciliPaket.PaketAdi} tanımlandı.", "Yenileme Tamam",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static LabelControl KucukEtiket(string metin)
        {
            var lbl = new LabelControl { Text = metin, Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None };
            lbl.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            return lbl;
        }

        private sealed class UyeSatir
        {
            public Uye Uye { get; }
            public int Id => Uye.Id;
            public string AdSoyad => Uye.AdSoyad;
            public string Telefon => Uye.Telefon;
            public string PaketAdi => Uye.UyelikPaketi?.PaketAdi ?? "Paketsiz";
            public string AntrenorAdi => Uye.Antrenor?.AdSoyad ?? "-";
            public DateTime? BitisTarihi => Uye.BitisTarihi;
            public int KalanGun => Uye.KalanGun;
            public UyelikDurumu Durum => Uye.Durum;
            public double VucutKitleIndeksi => Uye.VucutKitleIndeksi;

            public string DurumMetni => Uye.Durum switch
            {
                UyelikDurumu.Aktif when Uye.KalanGun <= 7 => $"Yakında Bitecek ({Uye.KalanGun}g)",
                UyelikDurumu.Aktif => "Aktif",
                UyelikDurumu.Pasif => "Pasif",
                UyelikDurumu.Dondurulmus => "Dondurulmuş",
                UyelikDurumu.SuresiDolmus => "Süresi Dolmuş",
                _ => Uye.Durum.ToString()
            };

            public UyeSatir(Uye uye)
            {
                Uye = uye;
            }
        }
    }
}
