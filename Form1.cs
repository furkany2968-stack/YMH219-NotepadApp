using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using YMH219_NotepadApp.Models;
using YMH219_NotepadApp.Services;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private readonly NotDosyaServisi _dosyaServisi = new();
        private List<Not> _notlar = new();
        private Not? _seciliNot;
        private bool _listeGuncelleniyor;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            NotlariDosyadanYukle(ilkAcilis: true);
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try
            {
                _dosyaServisi.NotlariKaydet(_notlar);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Kapanış sırasında notlar kaydedilemedi:\n{ex.Message}",
                    "Kaydetme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void NotlariDosyadanYukle(bool ilkAcilis)
        {
            try
            {
                if (ilkAcilis && !_dosyaServisi.KayitDosyasiVarMi())
                {
                    _notlar = new List<Not>();
                    ListeyiYenile();
                    AlanlariTemizle();
                    lblDurum.Text = "Kayıt dosyası henüz oluşturulmadı. Yeni not ekleyebilirsiniz.";
                    return;
                }

                _notlar = _dosyaServisi.NotlariYukle();
                ListeyiYenile();
                AlanlariTemizle();
                lblDurum.Text = $"{_notlar.Count} not yüklendi.";
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show(
                    "Kayıt dosyası bulunamadı. Önce not ekleyip kaydetmelisiniz.",
                    "Dosya Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                lblDurum.Text = "Kayıt dosyası bulunamadı.";
            }
            catch (JsonException)
            {
                _notlar = new List<Not>();
                ListeyiYenile();
                AlanlariTemizle();
                MessageBox.Show(
                    "Kayıtlı JSON dosyası bozuk veya okunabilir biçimde değil. Boş liste ile devam ediliyor.",
                    "Bozuk Dosya Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                lblDurum.Text = "Bozuk dosya nedeniyle boş liste açıldı.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Notlar yüklenirken beklenmeyen bir hata oluştu:\n{ex.Message}",
                    "Yükleme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                lblDurum.Text = "Yükleme başarısız.";
            }
        }

        private bool NotlariDosyayaKaydet()
        {
            try
            {
                _dosyaServisi.NotlariKaydet(_notlar);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Notlar dosyaya kaydedilemedi:\n{ex.Message}",
                    "Kaydetme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                lblDurum.Text = "Kaydetme hatası oluştu.";
                return false;
            }
        }

        private void ListeyiYenile(Not? secilecekNot = null)
        {
            _listeGuncelleniyor = true;
            lstNotlar.Items.Clear();

            foreach (Not not in _notlar)
            {
                lstNotlar.Items.Add(not);
            }

            if (secilecekNot != null)
            {
                int indeks = _notlar.IndexOf(secilecekNot);
                if (indeks >= 0)
                {
                    lstNotlar.SelectedIndex = indeks;
                }
            }

            _listeGuncelleniyor = false;
        }

        private void AlanlariTemizle()
        {
            _seciliNot = null;
            _listeGuncelleniyor = true;
            lstNotlar.ClearSelected();
            _listeGuncelleniyor = false;

            txtBaslik.Clear();
            rtbIcerik.Clear();
            lblTarihler.Text = "Oluşturma: - | Düzenleme: -";
            txtBaslik.Focus();
        }

        private void TarihEtiketiniGuncelle(Not not)
        {
            lblTarihler.Text = $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm} | Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        }

        private void lstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_listeGuncelleniyor)
            {
                return;
            }

            if (lstNotlar.SelectedItem is Not secilen)
            {
                _seciliNot = secilen;
                txtBaslik.Text = secilen.Baslik;
                rtbIcerik.Text = secilen.Icerik;
                TarihEtiketiniGuncelle(secilen);
                lblDurum.Text = $"Seçili not: {secilen.Baslik}";
            }
        }

        private void btnYeni_Click(object? sender, EventArgs e)
        {
            AlanlariTemizle();
            lblDurum.Text = "Yeni not oluşturuluyor...";
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();
            string icerik = rtbIcerik.Text;

            if (string.IsNullOrWhiteSpace(baslik))
            {
                MessageBox.Show(
                    "Not başlığı boş bırakılamaz.",
                    "Eksik Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return;
            }

            if (_seciliNot == null)
            {
                DateTime simdi = DateTime.Now;
                var yeniNot = new Not
                {
                    Baslik = baslik,
                    Icerik = icerik,
                    OlusturmaTarihi = simdi,
                    DuzenlemeTarihi = simdi
                };

                _notlar.Add(yeniNot);
                _seciliNot = yeniNot;
                lblDurum.Text = "Yeni not eklendi ve kaydedildi.";
            }
            else
            {
                _seciliNot.Baslik = baslik;
                _seciliNot.Icerik = icerik;
                _seciliNot.DuzenlemeTarihi = DateTime.Now;
                lblDurum.Text = "Not güncellendi ve kaydedildi.";
            }

            TarihEtiketiniGuncelle(_seciliNot);
            ListeyiYenile(_seciliNot);
            NotlariDosyayaKaydet();
        }

        private void btnSil_Click(object? sender, EventArgs e)
        {
            if (_seciliNot == null)
            {
                MessageBox.Show(
                    "Silmek için listeden bir not seçmelisiniz.",
                    "Not Seçilmedi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult onay = MessageBox.Show(
                $"\"{_seciliNot.Baslik}\" başlıklı notu silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
            {
                return;
            }

            _notlar.Remove(_seciliNot);
            AlanlariTemizle();
            ListeyiYenile();

            if (NotlariDosyayaKaydet())
            {
                lblDurum.Text = "Not silindi.";
            }
        }

        private void btnDisaAktar_Click(object? sender, EventArgs e)
        {
            if (_seciliNot == null)
            {
                MessageBox.Show(
                    "Dışa aktarmak için listeden bir not seçmelisiniz.",
                    "Not Seçilmedi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using var saveDialog = new SaveFileDialog
            {
                Filter = "Metin Dosyası (*.txt)|*.txt",
                Title = "Notu Düz Metin Olarak Dışa Aktar",
                FileName = DosyaAdiniTemizle(_seciliNot.Baslik) + ".txt"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                _dosyaServisi.MetinOlarakDisaAktar(_seciliNot, saveDialog.FileName);
                lblDurum.Text = $"Not dışa aktarıldı: {Path.GetFileName(saveDialog.FileName)}";
                MessageBox.Show(
                    "Not başarıyla .txt dosyası olarak dışa aktarıldı.",
                    "Dışa Aktarma Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Dosya dışa aktarılırken hata oluştu:\n{ex.Message}",
                    "Dışa Aktarma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void kaydetToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (NotlariDosyayaKaydet())
            {
                lblDurum.Text = "Tüm notlar dosyaya kaydedildi.";
            }
        }

        private void yukleToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            NotlariDosyadanYukle(ilkAcilis: false);
        }

        private void cikisToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private static string DosyaAdiniTemizle(string hamAd)
        {
            string temiz = hamAd;
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                temiz = temiz.Replace(c, '_');
            }
            return string.IsNullOrWhiteSpace(temiz) ? "not" : temiz;
        }
    }
}
