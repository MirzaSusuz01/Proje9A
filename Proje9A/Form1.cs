using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Proje9A
{
    public partial class Form1 : Form
    {
        // Adayları bellekte tutan ana listemiz (Veritabanı kurulumu gerektirmeden hızlı çalışır)
        List<Aday> adaylar = new List<Aday>();

        public Form1()
        {
            InitializeComponent();
        }

        // Form ilk açıldığında mülakat aşamalarını açılır kutuya (ComboBox) yükler
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbAsama.Items.AddRange(new string[] { "Başvuru", "İK Mülakatı", "Teknik Mülakat", "Teklif Yapıldı", "İşe Alındı", "Red" });
            cmbAsama.SelectedIndex = 0; // İlk seçeneği varsayılan olarak seçer
        }

        // 1. BUTON: DEPARTMAN VE POZİSYON TANIMLAMA
        private void btnPozisyonEkle_Click(object sender, EventArgs e)
        {
            try // Hata yakalama bloğu başlangıcı
            {
                // Departman veya pozisyon adı boş bırakılırsa hata fırlatır
                if (string.IsNullOrWhiteSpace(txtDepartman.Text) || string.IsNullOrWhiteSpace(txtPozisyon.Text))
                    throw new Exception("Departman ve pozisyon adı boş bırakılamaz!");

                // Yeni Pozisyon nesnesi oluşturur ve kutulardaki verileri aktarır
                Pozisyon p = new Pozisyon();
                p.Departman = txtDepartman.Text;
                p.PozisyonAdi = txtPozisyon.Text;
                p.ArananYetenek = txtAranan.Text;

                cmbPozisyon.Items.Add(p);   // Pozisyonu adayların seçebileceği kutuya ekler
                cmbPozisyon.SelectedIndex = 0;

                // Yeni giriş için kutuları temizler
                txtDepartman.Clear();
                txtPozisyon.Clear();
                txtAranan.Clear();
            }
            catch (Exception ex) // Hata olursa program çökmez, kullanıcıya uyarı penceresi açar
            {
                MessageBox.Show("Uyarı: " + ex.Message);
            }
        }

        // 2. BUTON: ADAY EKLEME VE YETKİNLİK EŞLEŞTİRME
        private void btnAdayEkle_Click(object sender, EventArgs e)
        {
            try
            {
                // Henüz pozisyon tanımlanmamışsa uyarı verir
                if (cmbPozisyon.SelectedItem == null)
                    throw new Exception("Önce bir pozisyon ekleyin ve seçin!");

                Aday yeniAday;

                // POLİMORFİZM: Kutucuk işaretli ise DeneyimliAday (+15 puan), değilse normal Aday üretilir
                if (chkDeneyimli.Checked)
                    yeniAday = new DeneyimliAday();
                else
                    yeniAday = new Aday();

                // Kapsülleme kontrolü burada çalışır (Ad boşsa Kisi sınıfı hata fırlatır)
                yeniAday.Ad = txtAdayAd.Text;
                yeniAday.Yetenekler = txtAdayYetenek.Text;
                yeniAday.BasvurulanPozisyon = (Pozisyon)cmbPozisyon.SelectedItem;

                adaylar.Add(yeniAday); // Adayı listeye ekler
                ListeyiYenile();       // Ekrandaki ListBox görünümünü günceller

                txtAdayAd.Clear();
                txtAdayYetenek.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Uyarı: " + ex.Message);
            }
        }

        // 3. BUTON: MÜLAKAT AŞAMASI VE TEKLİF YÖNETİMİ
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                // Listeden bir aday seçilmemişse uyarı verir
                if (lstAdaylar.SelectedItem == null)
                    throw new Exception("Lütfen listeden bir aday seçin!");

                // ListBox'ta seçili satırdaki Aday nesnesini alır
                Aday secili = (Aday)lstAdaylar.SelectedItem;

                // Seçilen mülakat aşamasını adaya atar
                secili.Asama = cmbAsama.Text;

                // Maaş kutusuna değer yazılmışsa teklif olarak kaydeder
                if (!string.IsNullOrWhiteSpace(txtMaas.Text))
                {
                    // Sayı yerine harf girilirse Convert.ToDecimal otomatik hata fırlatır
                    secili.TeklifMaas = Convert.ToDecimal(txtMaas.Text);
                }

                ListeyiYenile(); // Güncel durumu ekrana yansıtır
                txtMaas.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Uyarı: " + ex.Message);
            }
        }

        // ListBox içindeki kayıtları tazeleyen yardımcı metot (Kod tekrarını önler)
        private void ListeyiYenile()
        {
            lstAdaylar.Items.Clear();
            foreach (Aday a in adaylar)
            {
                lstAdaylar.Items.Add(a);
            }
        }
    }
}