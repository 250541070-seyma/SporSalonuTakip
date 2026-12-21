using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using SporSalonuTakip.Core;
using SporSalonuTakip.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SporSalonuTakip.Views
{
    public class AiAsistanView : XtraUserControl
    {
        private readonly IAiAsistanServisi _aiServisi;
        private readonly UyeServisi _uyeServisi;
        private List<Uye> _uyeler = new();

        private LabelControl _durumLabel = null!;
        private LookUpEdit _uyeLookup = null!;
        private TextEdit _ekNotEdit = null!;
        private TextEdit _soruEdit = null!;
        private MemoEdit _yanitMemo = null!;

        private SimpleButton _antrenmanBtn = null!;
        private SimpleButton _beslenmeBtn = null!;
        private SimpleButton _sorBtn = null!;
        private SimpleButton _temizleBtn = null!;
        private SimpleButton _uyeYenileBtn = null!;

        public AiAsistanView(IAiAsistanServisi aiServisi, UyeServisi uyeServisi)
        {
            _aiServisi = aiServisi ?? throw new ArgumentNullException(nameof(aiServisi));
            _uyeServisi = uyeServisi ?? throw new ArgumentNullException(nameof(uyeServisi));

            ArayuzuOlustur();
            Load += (_, _) => UyeleriYukle();
        }

        private void ArayuzuOlustur()
        {
            Padding = new Padding(12);

            var baslikLabel = new LabelControl
            {
                Text = "AI Fitness Asistanı (Gemini)",
                Dock = DockStyle.Top,
                Height = 38,
                AutoSizeMode = LabelAutoSizeMode.None
            };
            baslikLabel.Appearance.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            baslikLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;

            _durumLabel = new LabelControl
            {
                Dock = DockStyle.Top,
                Height = 32,
                AutoSizeMode = LabelAutoSizeMode.None,
                Padding = new Padding(8, 0, 8, 0)
            };
            _durumLabel.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _durumLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            if (_aiServisi.YapilandirildiMi)
            {
                _durumLabel.Text = "Durum: Gemini API anahtarı hazır (GEMINI_API_KEY algılandı).";
                _durumLabel.Appearance.ForeColor = Color.FromArgb(22, 101, 52);
            }
            else
            {
                _durumLabel.Text = "Durum: GEMINI_API_KEY ortam değişkeni tanımlı değil. Anahtarı ekleyip uygulamayı yeniden başlatın.";
                _durumLabel.Appearance.ForeColor = Color.FromArgb(180, 83, 9);
            }

            var girisTablosu = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 156,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(0, 6, 0, 4)
            };
            girisTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            girisTablosu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80f));
            girisTablosu.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));
            girisTablosu.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));
            girisTablosu.RowStyles.Add(new RowStyle(SizeType.Absolute, 48f));

            var uyeSecimPaneli = new PanelControl { Dock = DockStyle.Fill, BorderStyle = BorderStyles.NoBorder, Padding = new Padding(0, 4, 0, 4) };

            _uyeLookup = new LookUpEdit { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 6, 4) };
            _uyeLookup.Properties.DisplayMember = "AdSoyad";
            _uyeLookup.Properties.ValueMember = "Id";
            _uyeLookup.Properties.AllowNullInput = DefaultBoolean.True;
            _uyeLookup.Properties.NullText = "Üye seçin (serbest soruda isteğe bağlı)...";
            _uyeLookup.Properties.BestFitMode = BestFitMode.BestFitResizePopup;
            _uyeLookup.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Üye"));
            _uyeLookup.Properties.Columns.Add(new LookUpColumnInfo("BoyCm", "Boy"));
            _uyeLookup.Properties.Columns.Add(new LookUpColumnInfo("KiloKg", "Kilo"));
            _uyeLookup.Properties.Columns.Add(new LookUpColumnInfo("Hedef", "Hedef"));

            _uyeYenileBtn = new SimpleButton { Text = "Listeyi Yenile", Dock = DockStyle.Right, AutoSize = true, MinimumSize = new Size(120, 36) };

            _uyeYenileBtn.Click += (_, _) => UyeleriYukle();
            uyeSecimPaneli.Controls.Add(_uyeLookup);
            uyeSecimPaneli.Controls.Add(_uyeYenileBtn);

            _ekNotEdit = new TextEdit { Dock = DockStyle.Fill, Margin = new Padding(0, 5, 0, 5) };
            _ekNotEdit.Properties.NullValuePrompt = "Örn: Haftada 3 gün, makinelerle çalışma, sakatlık/hassasiyet notu...";
            _ekNotEdit.Properties.NullValuePromptShowForEmptyValue = true;

            _soruEdit = new TextEdit { Dock = DockStyle.Fill, Margin = new Padding(0, 5, 0, 5) };
            _soruEdit.Properties.NullValuePrompt = "Serbest sorunuzu buraya yazın...";
            _soruEdit.Properties.NullValuePromptShowForEmptyValue = true;
            _soruEdit.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await SerbestSoruGonderAsync();
                }
            };

            girisTablosu.Controls.Add(EtiketOlustur("Üye"), 0, 0);
            girisTablosu.Controls.Add(uyeSecimPaneli, 1, 0);
            girisTablosu.Controls.Add(EtiketOlustur("Ek Not"), 0, 1);
            girisTablosu.Controls.Add(_ekNotEdit, 1, 1);
            girisTablosu.Controls.Add(EtiketOlustur("Serbest Soru"), 0, 2);
            girisTablosu.Controls.Add(_soruEdit, 1, 2);

            var butonPaneli = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 4)
            };

            _antrenmanBtn = ButonOlustur("Antrenman Planı Öner", 160, async (_, _) => await AntrenmanPlaniIsteAsync());
            _beslenmeBtn = ButonOlustur("Beslenme Önerisi Getir", 165, async (_, _) => await BeslenmeOnerisiIsteAsync());
            _sorBtn = ButonOlustur("Soruyu Gönder", 120, async (_, _) => await SerbestSoruGonderAsync());
            _temizleBtn = ButonOlustur("Temizle", 85, (_, _) => _yanitMemo.Text = string.Empty);

            butonPaneli.Controls.Add(_antrenmanBtn);
            butonPaneli.Controls.Add(_beslenmeBtn);
            butonPaneli.Controls.Add(_sorBtn);
            butonPaneli.Controls.Add(_temizleBtn);

            _yanitMemo = new MemoEdit
            {
                Dock = DockStyle.Fill,
                Properties =
                {
                    ReadOnly = true,
                    ScrollBars = ScrollBars.Vertical,
                    WordWrap = true
                }
            };
            _yanitMemo.Properties.Appearance.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            _yanitMemo.Text = "Bir üye seçip 'Antrenman Planı Öner' veya 'Beslenme Önerisi Getir' butonuna tıklayın ya da serbest soru sorun.";

            Controls.Add(_yanitMemo);
            Controls.Add(butonPaneli);
            Controls.Add(girisTablosu);
            Controls.Add(_durumLabel);
            Controls.Add(baslikLabel);
        }

        private static LabelControl EtiketOlustur(string metin)
        {
            var lbl = new LabelControl { Text = metin, Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None };
            lbl.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            lbl.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            return lbl;
        }

        private static SimpleButton ButonOlustur(string metin, int genislik, EventHandler tiklama)
        {
            var btn = new SimpleButton
            {
                Text = metin,
                AutoSize = true,
                MinimumSize = new Size(genislik, 36),
                Margin = new Padding(0, 4, 8, 4)
            };

       
            btn.Click += tiklama;
            return btn;
        }

        public void UyeleriYukle()
        {
            var oncekiId = _uyeLookup.EditValue is int id ? id : (int?)null;
            _uyeler = _uyeServisi.TumUyeleriGetir();
            _uyeLookup.Properties.DataSource = _uyeler;

            if (oncekiId.HasValue && _uyeler.Any(u => u.Id == oncekiId.Value))
                _uyeLookup.EditValue = oncekiId.Value;
            else if (_uyeler.Count > 0 && _uyeLookup.EditValue == null)
                _uyeLookup.EditValue = _uyeler[0].Id;
        }

        private Uye? SeciliUyeGetir()
        {
            return _uyeLookup.EditValue is int id
                ? _uyeler.FirstOrDefault(u => u.Id == id)
                : null;
        }

        private async Task AntrenmanPlaniIsteAsync()
        {
            var uye = SeciliUyeGetir();
            if (uye == null)
            {
                XtraMessageBox.Show(this, "Lütfen önce bir üye seçin.", "Üye Seçilmedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await IstekCalistirAsync(() => _aiServisi.AntrenmanPlaniOnerAsync(uye, _ekNotEdit.Text.Trim()));
        }

        private async Task BeslenmeOnerisiIsteAsync()
        {
            var uye = SeciliUyeGetir();
            if (uye == null)
            {
                XtraMessageBox.Show(this, "Lütfen önce bir üye seçin.", "Üye Seçilmedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await IstekCalistirAsync(() => _aiServisi.BeslenmeOnerisiGetirAsync(uye, _ekNotEdit.Text.Trim()));
        }

        private async Task SerbestSoruGonderAsync()
        {
            var soru = _soruEdit.Text.Trim();
            if (string.IsNullOrWhiteSpace(soru))
            {
                XtraMessageBox.Show(this, "Lütfen bir soru yazın.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var uye = SeciliUyeGetir();
            var ozet = uye == null
                ? null
                : $"{uye.AdSoyad} | Boy: {uye.BoyCm} cm | Kilo: {uye.KiloKg} kg | VKİ: {uye.VucutKitleIndeksi} | Hedef: {uye.Hedef}";

            await IstekCalistirAsync(() => _aiServisi.SerbestSoruSorAsync(soru, ozet));
        }

        private async Task IstekCalistirAsync(Func<Task<string>> islem)
        {
            IslemDurumuAyarla(true);
            _yanitMemo.Text = "Gemini yanıtı bekleniyor...";

            try
            {
                var yanit = await islem();
                if (IsDisposed)
                    return;

                _yanitMemo.Text = yanit
                    .Replace("\r\n", "\n")
                    .Replace("\n", Environment.NewLine);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    _yanitMemo.Text = $"Hata oluştu: {ex.Message}";
            }
            finally
            {
                if (!IsDisposed)
                    IslemDurumuAyarla(false);
            }
        }

        private void IslemDurumuAyarla(bool mesgul)
        {
            _antrenmanBtn.Enabled = !mesgul;
            _beslenmeBtn.Enabled = !mesgul;
            _sorBtn.Enabled = !mesgul;
            _temizleBtn.Enabled = !mesgul;
            _uyeYenileBtn.Enabled = !mesgul;
            Cursor = mesgul ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
