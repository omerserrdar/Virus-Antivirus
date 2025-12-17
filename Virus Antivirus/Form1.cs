using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography; // Şifreleme kütüphanesi (Hash için)
using System.IO; // Dosya işlemleri için

namespace Virus_Antivirus
{
    public partial class Form1 : Form
    {
        List<string> VirusImzalari = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Test için bir "Virüs İmzası" ekleyelim.
            // "DENEME_VIRUS" yazan bir metin dosyasının MD5 karşılığı budur:
            VirusImzalari.Add("5E3F5927513C7B08035D8900E4878239");

            lblStatus.Text = "Veritabanı Yüklendi. Taramaya Hazır.";

        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = ofd.FileName;
            }
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            string dosyaYolu = txtPath.Text;

            if (!File.Exists(dosyaYolu))
            {
                MessageBox.Show("Lütfen geçerli bir dosya seçin!");
                return;
            }

            lstLog.Items.Add($"Tarama Başladı: {dosyaYolu}");
            // Dosyanın parmak izini (MD5) hesapla
            string dosyaHash = MD5Hesapla(dosyaYolu);
            lstLog.Items.Add($"Dosya İmzası: {dosyaHash}");

            // Karşılaştırma Yap
            if (VirusImzalari.Contains(dosyaHash))
            {
                // VİRÜS BULUNDU!
                lblStatus.Text = "TEHDİT ALGILANDI!";
                lblStatus.ForeColor = Color.Red;
                MessageBox.Show("DİKKAT! Bu dosya virüs veritabanıyla eşleşti!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // Karantinaya taşı (Opsiyonel)
                KarantinayaAl(dosyaYolu);
            }
            else
            {
                // TEMİZ
                lblStatus.Text = "Dosya Temiz";
                lblStatus.ForeColor = Color.Green;
                lstLog.Items.Add("Sonuç: Temiz.");
            }
        }
        private string MD5Hesapla(string dosyaYolu)
        {
            using (var md5 = MD5.Create())
            {
                using (var stream = File.OpenRead(dosyaYolu))
                {
                    var hash = md5.ComputeHash(stream);
                    // Byte dizisini stringe çevir (Örn: A3F5...)
                    return BitConverter.ToString(hash).Replace("-", "").ToUpperInvariant();
                }
            }
        }
                    private void KarantinayaAl(string dosyaYolu)
        {
            try
            {
                string karantinaKlasoru = Path.Combine(Application.StartupPath, "Karantina");

                // Klasör yoksa oluştur
                if (!Directory.Exists(karantinaKlasoru))
                    Directory.CreateDirectory(karantinaKlasoru);

                string dosyaAdi = Path.GetFileName(dosyaYolu);
                string hedefYol = Path.Combine(karantinaKlasoru, dosyaAdi);

                // Dosyayı taşı
                File.Move(dosyaYolu, hedefYol);
                lstLog.Items.Add($"Dosya karantinaya taşındı: {hedefYol}");
                MessageBox.Show("Dosya güvenli bölgeye (Karantina) taşındı.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Karantina hatası: " + ex.Message);
            }
        }
            }

        }
    
