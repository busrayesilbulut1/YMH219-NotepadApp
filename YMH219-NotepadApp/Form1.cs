using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private List<Not> notListesi = new List<Not>();
        private Not? seciliNot = null;
        private readonly string dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notlar.json");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            NotlariYukle();
            ListeyiGuncelle();
        }

        private void NotlariDosyayaKaydet()
        {
            try
            {
                var secenekler = new JsonSerializerOptions { WriteIndented = true };
                string jsonVerisi = JsonSerializer.Serialize(notListesi, secenekler);
                File.WriteAllText(dosyaYolu, jsonVerisi);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Notlar kaydedilirken dosya hatası oluştu:\n{ex.Message}",
                    "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NotlariYukle()
        {
            try
            {
                if (!File.Exists(dosyaYolu))
                {
                    notListesi = new List<Not>();
                    return;
                }

                string jsonVerisi = File.ReadAllText(dosyaYolu);
                if (string.IsNullOrWhiteSpace(jsonVerisi))
                {
                    notListesi = new List<Not>();
                    return;
                }

                var yuklenenNotlar = JsonSerializer.Deserialize<List<Not>>(jsonVerisi);
                notListesi = yuklenenNotlar ?? new List<Not>();
            }
            catch (JsonException)
            {
                MessageBox.Show("Kayıtlı not dosyası (notlar.json) bozulmuş. Boş liste ile devam ediliyor.",
                    "Bozuk Dosya Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                notListesi = new List<Not>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Notlar yüklenirken beklenmeyen bir hata oluştu:\n{ex.Message}",
                    "Okuma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                notListesi = new List<Not>();
            }
        }

        private void ListeyiGuncelle()
        {
            string aramaMetni = txtAra.Text.Trim().ToLower();

            var filtrelenmisListe = string.IsNullOrEmpty(aramaMetni)
                ? notListesi.OrderByDescending(n => n.GuncellemeTarihi).ToList()
                : notListesi.Where(n => n.Baslik.ToLower().Contains(aramaMetni) ||
                                        n.Icerik.ToLower().Contains(aramaMetni))
                            .OrderByDescending(n => n.GuncellemeTarihi)
                            .ToList();

            lstNotlar.DataSource = null;
            lstNotlar.DataSource = filtrelenmisListe;

            if (seciliNot != null && filtrelenmisListe.Contains(seciliNot))
            {
                lstNotlar.SelectedItem = seciliNot;
            }
            else
            {
                lstNotlar.ClearSelected();
            }
        }

        private void FormuTemizle()
        {
            seciliNot = null;
            txtBaslik.Clear();
            rtbIcerik.Clear();
            lstNotlar.ClearSelected();
            lblTarihBilgi.Text = "Durum: Yeni Not Oluşturuluyor";
            txtBaslik.Focus();
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();
            string icerik = rtbIcerik.Text;

            if (string.IsNullOrWhiteSpace(baslik))
            {
                MessageBox.Show("Lütfen not için bir başlık giriniz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return;
            }

            if (seciliNot == null)
            {
                Not yeniNot = new Not
                {
                    Baslik = baslik,
                    Icerik = icerik,
                    OlusturmaTarihi = DateTime.Now,
                    GuncellemeTarihi = DateTime.Now
                };
                notListesi.Add(yeniNot);
                seciliNot = yeniNot;
                MessageBox.Show("Yeni not başarıyla eklendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                seciliNot.Baslik = baslik;
                seciliNot.Icerik = icerik;
                seciliNot.GuncellemeTarihi = DateTime.Now;
                MessageBox.Show("Not başarıyla güncellendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            NotlariDosyayaKaydet();
            ListeyiGuncelle();
            lblTarihBilgi.Text = $"Oluşturma: {seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm}\nGüncelleme: {seciliNot.GuncellemeTarihi:dd.MM.yyyy HH:mm}";
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Lütfen silmek için listeden bir not seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show($"'{seciliNot.Baslik}' başlıklı notu silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                notListesi.Remove(seciliNot);
                NotlariDosyayaKaydet();
                FormuTemizle();
                ListeyiGuncelle();
            }
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text) && string.IsNullOrWhiteSpace(rtbIcerik.Text))
            {
                MessageBox.Show("Dışa aktarılacak bir not içeriği bulunmuyor.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.Title = "Notu Düz Metin Olarak Dışa Aktar";
                sfd.FileName = string.IsNullOrWhiteSpace(txtBaslik.Text) ? "Not" : txtBaslik.Text.Trim();

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(sfd.FileName))
                        {
                            sw.WriteLine($"Başlık: {txtBaslik.Text.Trim()}");
                            sw.WriteLine($"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}");
                            sw.WriteLine(new string('-', 40));
                            sw.WriteLine(rtbIcerik.Text);
                        }
                        MessageBox.Show("Not başarıyla .txt olarak dışa aktarıldı!", "Başarılı",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Dışa aktarma sırasında hata oluştu:\n{ex.Message}", "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is Not secilen)
            {
                seciliNot = secilen;
                txtBaslik.Text = seciliNot.Baslik;
                rtbIcerik.Text = seciliNot.Icerik;
                lblTarihBilgi.Text = $"Oluşturma: {seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm}\nGüncelleme: {seciliNot.GuncellemeTarihi:dd.MM.yyyy HH:mm}";
            }
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            ListeyiGuncelle();
        }
    }
}