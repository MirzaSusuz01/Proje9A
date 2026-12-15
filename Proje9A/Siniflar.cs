using System;

namespace Proje9A
{
    // 1. SOYUTLAMA (ABSTRACTION): Doğrudan nesnesi (new Kisi()) üretilemeyen temel şablon sınıf
    public abstract class Kisi
    {
        // 2. KAPSÜLLEME (ENCAPSULATION): Dışarıdan doğrudan erişilemeyen gizli (private) değişken
        private string _ad;

        // Kontrollü veri girişi sağlayan özellik (Property)
        public string Ad
        {
            get { return _ad; } // Değeri dışarıya okutur
            set
            {
                // Boş isim girilmesini engelleyip hata fırlatır
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Aday adı boş bırakılamaz!");
                _ad = value.Trim(); // Başındaki ve sonundaki boşlukları temizleyip kaydeder
            }
        }

        // Alt sınıfların kendi yapısına göre doldurmak zorunda olduğu gövdesiz soyut metot
        public abstract string BilgiGetir();
    }

    // Departman ve pozisyon bilgilerini tutan sınıf
    public class Pozisyon
    {
        public string Departman { get; set; }     // Departman adı (Örn: Yazılım)
        public string PozisyonAdi { get; set; }   // Pozisyon adı (Örn: C# Geliştirici)
        public string ArananYetenek { get; set; } // Aranan yetkinlikler (Örn: C#, SQL)

        // ComboBox içinde pozisyonun "Yazılım - C# Geliştirici" şeklinde görünmesini sağlar
        public override string ToString()
        {
            return Departman + " - " + PozisyonAdi;
        }
    }

    // 3. KALITIM (INHERITANCE): Aday sınıfı, Kisi soyut sınıfından miras alır
    public class Aday : Kisi
    {
        private decimal _teklifMaas; // Kapsüllenen maaş değişkeni

        public string Yetenekler { get; set; }             // Adayın bildiği yetenekler
        public Pozisyon BasvurulanPozisyon { get; set; }   // Adayın başvurduğu pozisyon nesnesi
        public string Asama { get; set; } = "Başvuru";     // Varsayılan mülakat aşaması

        public decimal TeklifMaas
        {
            get { return _teklifMaas; }
            set
            {
                // Sıfır veya negatif maaş teklifini kapsülleme ile engeller
                if (value <= 0)
                    throw new Exception("Teklif maaşı 0'dan büyük olmalıdır!");
                _teklifMaas = value;
            }
        }

        // 4. POLİMORFİZM (POLYMORPHISM): Alt sınıfların ezebileceği (virtual) eşleştirme motoru
        public virtual int PuanHesapla()
        {
            // Pozisyonda aranan yetenekleri virgülle ayırıp küçük harfe çevirir
            string[] arananlar = (BasvurulanPozisyon.ArananYetenek ?? "").ToLower().Split(',');
            string adayYetenek = (Yetenekler ?? "").ToLower();
            int puan = 0;

            foreach (string yetenek in arananlar)
            {
                // Adayın yetenekleri içinde aranan kelime geçiyorsa +25 puan ekler
                if (!string.IsNullOrWhiteSpace(yetenek) && adayYetenek.Contains(yetenek.Trim()))
                    puan += 25;
            }

            // Toplam puan 100'ü geçerse 100 olarak sabitler
            return puan > 100 ? 100 : puan;
        }

        // Kisi sınıfındaki abstract metodun zorunlu uygulaması
        public override string BilgiGetir()
        {
            string teklif = TeklifMaas > 0 ? TeklifMaas + " TL Teklif" : "Teklif Yok";
            return $"{Ad} | {BasvurulanPozisyon.PozisyonAdi} | Uyum: %{PuanHesapla()} | Aşama: {Asama} | {teklif}";
        }

        // ListBox satırında aday bilgilerinin özetini gösterir
        public override string ToString()
        {
            return BilgiGetir();
        }
    }

    // KALITIM + POLİMORFİZM: Aday sınıfından türeyen özelleştirilmiş alt sınıf
    public class DeneyimliAday : Aday
    {
        // PuanHesapla metodunu eziyoruz (override): Deneyimli adaya +15 bonus puan ekler
        public override int PuanHesapla()
        {
            int toplam = base.PuanHesapla() + 15;
            return toplam > 100 ? 100 : toplam;
        }
    }
}