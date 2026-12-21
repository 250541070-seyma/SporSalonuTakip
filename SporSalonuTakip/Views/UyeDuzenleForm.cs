using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using SporSalonuTakip.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SporSalonuTakip.Views
{
    public class UyeDuzenleForm : XtraForm
    {
        private readonly Uye? _mevcutUye;
        private readonly int? _oncekiPaketId;
        private readonly List<UyelikPaketi> _paketler;
        private readonly List<Antrenor> _antrenorler;

        private TextEdit _adEdit = null!;
        private TextEdit _soyadEdit = null!;
        private TextEdit _telefonEdit = null!;
        private TextEdit _emailEdit = null!;
        private ComboBoxEdit _cinsiyetCombo = null!;
        private DateEdit _dogumTarihiEdit = null!;
        private SpinEdit _boySpin = null!;
        private SpinEdit _kiloSpin = null!;
        private TextEdit _hedefEdit = null!;
        private LookUpEdit _paketLookup = null!;
        private DateEdit _baslangicEdit = null!;
        private LookUpEdit _antrenorLookup = null!;
        private ComboBoxEdit _durumCombo = null!;

        public Uye UyeSonucu { get; private set; } = null!;

        public UyeDuzenleForm(
            List<UyelikPaketi> paketler,
            List<Antrenor> antrenorler,
            Uye? mevcutUye = null)
        {
            _paketler = paketler ?? new List<UyelikPaketi>();
            _antrenorler = antrenorler ?? new List<Antrenor>();
            _mevcutUye = mevcutUye;
            _oncekiPaketId = mevcutUye?.UyelikPaketiId;

            ArayuzuOlustur();
            VerileriDoldur();
        }

        private void ArayuzuOlustur()
        {
            Text = _mevcutUye == null ? "Yeni Üye Ekle" : "Üye Bilgilerini Düzenle";
            Size = new Size(490, 620);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Padding = new Padding(14);

            var tablo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 13,
                AutoScroll = true,
                Padding = new Padding(4)
            };
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f));
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64f));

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

            _dogumTarihiEdit = new DateEdit();
            _dogumTarihiEdit.Properties.AllowNullInput = DefaultBoolean.True;
            _dogumTarihiEdit.Properties.NullText = "Seçilmedi";
            _dogumTarihiEdit.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            _dogumTarihiEdit.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            _dogumTarihiEdit.Properties.EditFormat.FormatType = FormatType.DateTime;
            _dogumTarihiEdit.Properties.EditFormat.FormatString = "dd.MM.yyyy";
            _dogumTarihiEdit.Properties.EditMask = "dd.MM.yyyy";
            SatirEkle(tablo, satir++, "Doğum Tarihi", _dogumTarihiEdit);

            _boySpin = new SpinEdit();
            _boySpin.Properties.MinValue = 0;
            _boySpin.Properties.MaxValue = 250;
            _boySpin.Properties.IsFloatValue = true;
            _boySpin.Properties.EditMask = "N1";
            SatirEkle(tablo, satir++, "Boy (cm)", _boySpin);

            _kiloSpin = new SpinEdit();
            _kiloSpin.Properties.MinValue = 0;
            _kiloSpin.Properties.MaxValue = 300;
            _kiloSpin.Properties.IsFloatValue = true;
            _kiloSpin.Properties.EditMask = "N1";
            SatirEkle(tablo, satir++, "Kilo (kg)", _kiloSpin);

            _hedefEdit = new TextEdit();
            SatirEkle(tablo, satir++, "Hedef", _hedefEdit);

            _paketLookup = new LookUpEdit();
            _paketLookup.Properties.DataSource = _paketler;
            _paketLookup.Properties.DisplayMember = "PaketAdi";
            _paketLookup.Properties.ValueMember = "Id";
            _paketLookup.Properties.AllowNullInput = DefaultBoolean.True;
            _paketLookup.Properties.NullText = "Paket seçilmedi";
            _paketLookup.Properties.BestFitMode = BestFitMode.BestFitResizePopup;
            _paketLookup.Properties.Columns.Add(new LookUpColumnInfo("PaketAdi", "Paket"));
            _paketLookup.Properties.Columns.Add(new LookUpColumnInfo("SureGun", "Gün"));
            _paketLookup.Properties.Columns.Add(new LookUpColumnInfo("Ucret", "Ücret"));
            SatirEkle(tablo, satir++, "Üyelik Paketi", _paketLookup);

            _baslangicEdit = new DateEdit();
            _baslangicEdit.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            _baslangicEdit.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
            _baslangicEdit.Properties.EditFormat.FormatType = FormatType.DateTime;
            _baslangicEdit.Properties.EditFormat.FormatString = "dd.MM.yyyy";
            _baslangicEdit.Properties.EditMask = "dd.MM.yyyy";
            SatirEkle(tablo, satir++, "Başlangıç Tarihi", _baslangicEdit);

            _antrenorLookup = new LookUpEdit();
            _antrenorLookup.Properties.DataSource = _antrenorler;
            _antrenorLookup.Properties.DisplayMember = "AdSoyad";
            _antrenorLookup.Properties.ValueMember = "Id";
            _antrenorLookup.Properties.AllowNullInput = DefaultBoolean.True;
            _antrenorLookup.Properties.NullText = "Antrenör seçilmedi";
            _antrenorLookup.Properties.BestFitMode = BestFitMode.BestFitResizePopup;
            _antrenorLookup.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Antrenör"));
            _antrenorLookup.Properties.Columns.Add(new LookUpColumnInfo("UzmanlikAlani", "Uzmanlık"));
            SatirEkle(tablo, satir++, "Antrenör", _antrenorLookup);

            _durumCombo = new ComboBoxEdit();
            _durumCombo.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _durumCombo.Properties.Items.AddRange(new object[]
            {
                new SecimOgesi<UyelikDurumu>(UyelikDurumu.Aktif, "Aktif"),
                new SecimOgesi<UyelikDurumu>(UyelikDurumu.Pasif, "Pasif"),
                new SecimOgesi<UyelikDurumu>(UyelikDurumu.Dondurulmus, "Dondurulmuş"),
                new SecimOgesi<UyelikDurumu>(UyelikDurumu.SuresiDolmus, "Süresi Dolmuş")
            });
            SatirEkle(tablo, satir, "Durum", _durumCombo);

            var butonPaneli = new PanelControl
            {
                Dock = DockStyle.Bottom,
                Height = 48,
                BorderStyle = BorderStyles.NoBorder,
                Padding = new Padding(0, 8, 0, 0)
            };

            var kaydetButon = new SimpleButton
            {
                Text = "Kaydet",
                Dock = DockStyle.Right,
                Width = 100
            };
            kaydetButon.Click += KaydetTiklandi;

            var bosluk = new Panel { Dock = DockStyle.Right, Width = 8 };

            var iptalButon = new SimpleButton
            {
                Text = "İptal",
                Dock = DockStyle.Right,
                Width = 90,
                DialogResult = DialogResult.Cancel
            };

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
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));

            var label = new LabelControl
            {
                Text = etiket,
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            label.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            label.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            kontrol.Dock = DockStyle.Fill;
            kontrol.Margin = new Padding(0, 5, 0, 5);

            tablo.Controls.Add(label, 0, satir);
            tablo.Controls.Add(kontrol, 1, satir);
        }

        private void VerileriDoldur()
        {
            if (_mevcutUye == null)
            {
                _cinsiyetCombo.SelectedIndex = 0;
                _durumCombo.SelectedIndex = 0;
                _baslangicEdit.EditValue = DateTime.Today;
                _dogumTarihiEdit.EditValue = null;
                return;
            }

            _adEdit.Text = _mevcutUye.Ad;
            _soyadEdit.Text = _mevcutUye.Soyad;
            _telefonEdit.Text = _mevcutUye.Telefon;
            _emailEdit.Text = _mevcutUye.Email;
            _dogumTarihiEdit.EditValue = _mevcutUye.DogumTarihi;
            _boySpin.Value = Convert.ToDecimal(_mevcutUye.BoyCm);
            _kiloSpin.Value = Convert.ToDecimal(_mevcutUye.KiloKg);
            _hedefEdit.Text = _mevcutUye.Hedef;
            _paketLookup.EditValue = _mevcutUye.UyelikPaketiId;
            _baslangicEdit.EditValue = _mevcutUye.BaslangicTarihi ?? DateTime.Today;
            _antrenorLookup.EditValue = _mevcutUye.AntrenorId;

            SecimYap(_cinsiyetCombo, _mevcutUye.Cinsiyet);
            SecimYap(_durumCombo, _mevcutUye.Durum);
        }

        private static void SecimYap<T>(ComboBoxEdit combo, T deger)
        {
            for (int i = 0; i < combo.Properties.Items.Count; i++)
            {
                if (combo.Properties.Items[i] is SecimOgesi<T> oge && EqualityComparer<T>.Default.Equals(oge.Deger, deger))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            if (combo.Properties.Items.Count > 0)
                combo.SelectedIndex = 0;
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
                var seciliDurum = (_durumCombo.SelectedItem as SecimOgesi<UyelikDurumu>)?.Deger ?? UyelikDurumu.Aktif;
                var seciliPaketId = _paketLookup.EditValue is int pid ? pid : (int?)null;
                var seciliPaket = seciliPaketId.HasValue
                    ? _paketler.FirstOrDefault(p => p.Id == seciliPaketId.Value)
                    : null;
                var seciliAntrenorId = _antrenorLookup.EditValue is int aid ? aid : (int?)null;
                var baslangic = _baslangicEdit.EditValue is DateTime bt ? bt.Date : DateTime.Today;

                var sonuc = new Uye
                {
                    Id = _mevcutUye?.Id ?? 0,
                    Ad = ad,
                    Soyad = soyad,
                    Telefon = _telefonEdit.Text.Trim(),
                    Email = _emailEdit.Text.Trim(),
                    Cinsiyet = cinsiyet,
                    DogumTarihi = _dogumTarihiEdit.EditValue is DateTime dt ? dt.Date : null,
                    BoyCm = Convert.ToDouble(_boySpin.Value),
                    KiloKg = Convert.ToDouble(_kiloSpin.Value),
                    Hedef = _hedefEdit.Text.Trim(),
                    KayitTarihi = _mevcutUye?.KayitTarihi ?? DateTime.Today,
                    BaslangicTarihi = _mevcutUye?.BaslangicTarihi,
                    BitisTarihi = _mevcutUye?.BitisTarihi,
                    AntrenorId = seciliAntrenorId,
                    Durum = seciliDurum
                };

                if (_mevcutUye == null)
                {
                    if (seciliPaket != null)
                        sonuc.PaketTanimla(seciliPaket, baslangic);
                }
                else
                {
                    if (seciliPaket != null && seciliPaket.Id != _oncekiPaketId)
                        sonuc.PaketTanimla(seciliPaket, baslangic);
                    else
                        sonuc.UyelikPaketiId = seciliPaket?.Id;

                    sonuc.Durum = seciliDurum;
                }

                UyeSonucu = sonuc;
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
