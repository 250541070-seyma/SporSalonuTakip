using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;
using SporSalonuTakip.Core;
using SporSalonuTakip.Data;
using SporSalonuTakip.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SporSalonuTakip.Views
{
    public class GirisKayitlariView : XtraUserControl
    {
        private readonly SporSalonuDbContext _context;
        private readonly UyeServisi _uyeServisi;

        private TextEdit _aramaEdit = null!;
        private ComboBoxEdit _filtreCombo = null!;
        private GridControl _gridControl = null!;
        private GridView _gridView = null!;
        private LabelControl _altBilgiLabel = null!;

        public GirisKayitlariView(SporSalonuDbContext context, UyeServisi uyeServisi)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _uyeServisi = uyeServisi ?? throw new ArgumentNullException(nameof(uyeServisi));

            ArayuzuOlustur();
            Load += (_, _) => VerileriYukle();
        }

        private void ArayuzuOlustur()
        {
            Padding = new Padding(12);

            var baslikLabel = new LabelControl
            {
                Text = "Giriş / Çıkış Kayıtları",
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
            filtreTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));
            filtreTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));
            filtreTablosu.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            _aramaEdit = new TextEdit { Dock = DockStyle.Fill, Margin = new Padding(0, 3, 6, 3) };
            _aramaEdit.Properties.NullValuePrompt = "Üye adı veya not ara...";
            _aramaEdit.Properties.NullValuePromptShowForEmptyValue = true;
            _aramaEdit.EditValueChanged += (_, _) => VerileriYukle();

            _filtreCombo = new ComboBoxEdit { Dock = DockStyle.Fill, Margin = new Padding(0, 3, 0, 3) };
            _filtreCombo.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _filtreCombo.Properties.Items.AddRange(new object[]
            {
                "Tümü",
                "Salonda Olanlar",
                "Bugünkü Girişler"
            });
            _filtreCombo.SelectedIndex = 0;
            _filtreCombo.SelectedIndexChanged += (_, _) => VerileriYukle();

            filtreTablosu.Controls.Add(_aramaEdit, 0, 0);
            filtreTablosu.Controls.Add(_filtreCombo, 1, 0);

            var butonAkisi = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,

                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(4, 1, 0, 0)
            };
            butonAkisi.Controls.Add(ButonOlustur("Giriş Yap", 86, (_, _) => YeniGirisAc()));
            butonAkisi.Controls.Add(ButonOlustur("Çıkış Yap", 86, (_, _) => SeciliKayitCikisYap()));
            butonAkisi.Controls.Add(ButonOlustur("Sil", 58, (_, _) => SeciliKayitSil()));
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
            _gridView.RowHeight = 36;
            _gridView.RowStyle += GridSatirRenklendir;

            SutunlariEkle();

            _altBilgiLabel = new LabelControl
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                AutoSizeMode = LabelAutoSizeMode.None,
                Text = "Toplam 0 kayıt"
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

            var girisSutun = SutunTanimla("GirisTarihi", "Giriş Zamanı", sira++, 135, HorzAlignment.Center);
            girisSutun.DisplayFormat.FormatType = FormatType.DateTime;
            girisSutun.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";

            var cikisSutun = SutunTanimla("CikisTarihi", "Çıkış Zamanı", sira++, 135, HorzAlignment.Center);
            cikisSutun.DisplayFormat.FormatType = FormatType.DateTime;
            cikisSutun.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";

            SutunTanimla("SureMetni", "Süre", sira++, 125, HorzAlignment.Center);
            SutunTanimla("DurumMetni", "Durum", sira++, 95, HorzAlignment.Center);
            SutunTanimla("Notlar", "Notlar", sira, 220);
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

            if (_gridView.GetRow(e.RowHandle) is GirisSatir satir && !satir.CikisTarihi.HasValue)
            {
                e.Appearance.BackColor = Color.FromArgb(220, 252, 231);
                e.Appearance.ForeColor = Color.FromArgb(22, 101, 52);
            }
        }

        public void VerileriYukle()
        {
            var kayitlar = _context.GirisKayitlari
                .AsNoTracking()
                .Include(g => g.Uye)
                .OrderByDescending(g => g.GirisTarihi)
                .ToList();

            var bugun = DateTime.Today;
            kayitlar = _filtreCombo.SelectedIndex switch
            {
                1 => kayitlar.Where(g => !g.CikisTarihi.HasValue).ToList(),
                2 => kayitlar.Where(g => g.GirisTarihi.Date == bugun).ToList(),
                _ => kayitlar
            };

            if (!string.IsNullOrWhiteSpace(_aramaEdit.Text))
            {
                var aranan = _aramaEdit.Text.Trim();
                kayitlar = kayitlar.Where(g =>
                    (g.Uye?.AdSoyad.Contains(aranan, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    g.Notlar.Contains(aranan, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var satirlar = kayitlar.Select(g => new GirisSatir(g)).ToList();
            _gridControl.DataSource = satirlar;

            var salondaSayisi = _context.GirisKayitlari.AsNoTracking().Count(g => !g.CikisTarihi.HasValue);
            _altBilgiLabel.Text = $"Gösterilen: {satirlar.Count} kayıt  |  Şu an salonda: {salondaSayisi} üye  •  Yeşil: Salonda";
        }

        private void YeniGirisAc()
        {
            var uyeler = _uyeServisi.TumUyeleriGetir();
            if (uyeler.Count == 0)
            {
                XtraMessageBox.Show(this, "Giriş kaydetmek için önce en az bir üye ekleyin.", "Üye Yok",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new XtraForm
            {
                Text = "Üye Girişi Kaydet",
                Size = new Size(420, 210),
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
                RowCount = 2
            };
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68f));
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));

            var uyeLookup = new LookUpEdit { Dock = DockStyle.Fill, Margin = new Padding(0, 5, 0, 5) };
            uyeLookup.Properties.DataSource = uyeler;
            uyeLookup.Properties.DisplayMember = "AdSoyad";
            uyeLookup.Properties.ValueMember = "Id";
            uyeLookup.Properties.BestFitMode = BestFitMode.BestFitResizePopup;
            uyeLookup.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Üye"));
            uyeLookup.Properties.Columns.Add(new LookUpColumnInfo("Durum", "Durum"));
            uyeLookup.EditValue = uyeler[0].Id;

            var notEdit = new TextEdit { Dock = DockStyle.Fill, Margin = new Padding(0, 5, 0, 5), Text = "Salonda" };

            tablo.Controls.Add(EtiketOlustur("Üye *"), 0, 0);
            tablo.Controls.Add(uyeLookup, 1, 0);
            tablo.Controls.Add(EtiketOlustur("Not"), 0, 1);
            tablo.Controls.Add(notEdit, 1, 1);

            var butonPaneli = new PanelControl { Dock = DockStyle.Bottom, Height = 44, BorderStyle = BorderStyles.NoBorder };
            var kaydetBtn = new SimpleButton { Text = "Giriş Kaydet", Dock = DockStyle.Right, Width = 110, DialogResult = DialogResult.OK };
            var bosluk = new Panel { Dock = DockStyle.Right, Width = 8 };
            var iptalBtn = new SimpleButton { Text = "İptal", Dock = DockStyle.Right, Width = 84, DialogResult = DialogResult.Cancel };
            butonPaneli.Controls.Add(iptalBtn);
            butonPaneli.Controls.Add(bosluk);
            butonPaneli.Controls.Add(kaydetBtn);

            dialog.AcceptButton = kaydetBtn;
            dialog.CancelButton = iptalBtn;
            dialog.Controls.Add(tablo);
            dialog.Controls.Add(butonPaneli);

            if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            if (uyeLookup.EditValue is not int seciliUyeId)
                return;

            var seciliUye = uyeler.First(u => u.Id == seciliUyeId);
            if (seciliUye.Durum != UyelikDurumu.Aktif)
            {
                var devam = XtraMessageBox.Show(
                    this,
                    $"{seciliUye.AdSoyad} adlı üyenin durumu '{seciliUye.Durum}'. Yine de giriş kaydedilsin mi?",
                    "Üyelik Durumu Uyarısı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (devam != DialogResult.Yes)
                    return;
            }

            _context.GirisKayitlari.Add(new GirisKaydi
            {
                UyeId = seciliUyeId,
                GirisTarihi = DateTime.Now,
                Notlar = notEdit.Text.Trim()
            });
            _context.SaveChanges();
            VerileriYukle();
        }

        private void SeciliKayitCikisYap()
        {
            if (_gridView.GetFocusedRow() is not GirisSatir satir)
            {
                XtraMessageBox.Show(this, "Lütfen çıkış yapılacak kaydı seçin.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (satir.CikisTarihi.HasValue)
            {
                XtraMessageBox.Show(this, "Bu kayıt için çıkış zaten yapılmış.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var kayit = _context.GirisKayitlari.Find(satir.Id);
            if (kayit == null)
                return;

            kayit.CikisTarihi = DateTime.Now;
            if (kayit.Notlar == "Salonda")
                kayit.Notlar = "Çıkış yapıldı";

            _context.SaveChanges();
            VerileriYukle();
        }

        private void SeciliKayitSil()
        {
            if (_gridView.GetFocusedRow() is not GirisSatir satir)
            {
                XtraMessageBox.Show(this, "Lütfen silmek için bir kayıt seçin.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var onay = XtraMessageBox.Show(
                this,
                $"{satir.UyeAdi} ({satir.GirisTarihi:dd.MM.yyyy HH:mm}) giriş kaydını silmek istediğinize emin misiniz?",
                "Kayıt Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            var kayit = _context.GirisKayitlari.Find(satir.Id);
            if (kayit == null)
                return;

            _context.GirisKayitlari.Remove(kayit);
            _context.SaveChanges();
            VerileriYukle();
        }

        private static LabelControl EtiketOlustur(string metin)
        {
            var lbl = new LabelControl { Text = metin, Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None };
            lbl.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            return lbl;
        }

        private sealed class GirisSatir
        {
            public GirisKaydi Kayit { get; }
            public int Id => Kayit.Id;
            public string UyeAdi => Kayit.Uye?.AdSoyad ?? "-";
            public DateTime GirisTarihi => Kayit.GirisTarihi;
            public DateTime? CikisTarihi => Kayit.CikisTarihi;
            public string Notlar => Kayit.Notlar;
            public string DurumMetni => CikisTarihi.HasValue ? "Çıkış Yaptı" : "Salonda";

            public string SureMetni
            {
                get
                {
                    if (!CikisTarihi.HasValue)
                        return "Devam ediyor";

                    var dakika = Math.Max(0, (int)(CikisTarihi.Value - GirisTarihi).TotalMinutes);
                    return $"{dakika} dk";
                }
            }

            public GirisSatir(GirisKaydi kayit)
            {
                Kayit = kayit;
            }
        }
    }
}
