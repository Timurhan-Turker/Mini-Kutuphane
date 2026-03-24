using System;
using System.Collections.Generic;
using System.IO;

namespace KutuphaneSistemi
{
    class Program
    {
        static void Main (string[] args)
        {
            Console.WriteLine("--- MİNİ KÜTÜPHANE v3.0 (Kalıcı Hafızalı)---");
            List<Kitap> kutuphane = new List<Kitap>();
            string dosyaYolu = "kutuphane_verileri.txt";
            if (File.Exists(dosyaYolu))
            {
                try
                {
                    string[] okunanSatirlar = File.ReadAllLines(dosyaYolu);

                    foreach(string satir in okunanSatirlar)
                    {
                        // Satırı '|' işaretinden bölüp parçalara ayırıyoruz
                        string[] parcalar = satir.Split('|');

                        // Eğer doğru şekilde 3 parçaya bölündüyse (Ad, Yazar, Fiyat)
                        if(parcalar.Length == 3)
                        {
                            string ad = parcalar[0];
                            string yazar = parcalar[1];
                            double fiyat = Convert.ToDouble(parcalar[2]);

                            // Kitabı oluşturup listeye geri ekliyoruz
                            kutuphane.Add(new Kitap(ad, yazar, fiyat));
                        }
                    }
                    Console.WriteLine("📂 Kaydedilmiş kitaplar dosyadan başarıyla yüklendi!\n");
                }
                catch (Exception)
                {
                    Console.WriteLine("❌ Dosya okunurken bir hata oluştu. Veriler bozulmuş olabilir.");
                }
            }
            else
            {
                Console.WriteLine("ℹ️ Önceden kaydedilmiş veri bulunamadı. Yeni bir veritabanı oluşturulacak.\n");
            }
            
            while (true)
            {
                try
                {
                    Console.WriteLine("\n------------------------------------------------");
                    Console.WriteLine("1- Kitap Ekle | 2- Kitapları Listele | 3- Çıkış | 4- Ara | 5- Sil");
                    Console.Write("Lütfen Yapmak istediğiniz işlem numarasını giriniz..: ");
                    int secim = Convert.ToInt32(Console.ReadLine());
                    
                    if (secim == 1)
                    {
                        Console.Write("Lütfen Kitap Adını Giriniz..: ");
                        string girilenAd = Console.ReadLine() ?? "";
                        
                        Console.Write("Lütfen Kitabın Yazarını Giriniz..: ");
                        string girilenYazar = Console.ReadLine() ?? "";
                        
                        Console.Write("Lütfen Kitabın Fiyatını Giriniz..: ");
                        double girilenFiyat = Convert.ToDouble(Console.ReadLine());
                        
                        kutuphane.Add(new Kitap(girilenAd, girilenYazar, girilenFiyat));
                        Console.WriteLine("✅ Kitap Başarıyla Listeye Eklendi!\n");
                    }
                    else if (secim == 2)
                    {
                        Console.WriteLine("\n--- KÜTÜPHANEDEKİ KİTAPLAR ---");
                        if (kutuphane.Count == 0)
                        {
                            Console.WriteLine("Kütüphanede henüz kitap yok.");
                        }
                        else
                        {
                            foreach(Kitap kitap in kutuphane)
                            {
                                Console.WriteLine($"Ad: {kitap.Ad} | Yazar: {kitap.Yazar} | Fiyat: {kitap.Fiyat} TL");
                            }
                        }
                    }
                    else if(secim == 3)
                    {
                        // --- 2. Aşama Çıkarken verileri dosyaya yazma (SAVE) ---
                        Console.WriteLine("\n💾 Veriler dosyaya kaydediliyor...");
                        
                        List<string> kaydedilecekSatirlar = new List<string>();

                        foreach(Kitap kitap in kutuphane)
                        {
                            // Kitap bilgilerini araya '|' koyarak birleştiriyoruz
                            string formatliYazi = $"{kitap.Ad}|{kitap.Yazar}|{kitap.Fiyat}";
                            kaydedilecekSatirlar.Add(formatliYazi);
                        }
                        // Tüm listeyi tek seferde .txt dosyasına yazdırıyoruz (Eski dosyanın üzerine yazar)
                        File.WriteAllLines(dosyaYolu, kaydedilecekSatirlar);
                        Console.WriteLine("✅ Kayıt tamamlandı. Çıkış Yapılıyor... İyi günler!");
                        break;
                    }
                    else if(secim == 4)
                    {
                        Console.Write("Aramak istediğiniz kitabın adını giriniz..: ");
                        string aranan = Console.ReadLine()??"";
                        Console.WriteLine("\n--- Arama Sonuçları ---");
                        bool bulunduMu = false;
                        foreach (Kitap kitap in kutuphane)
                        {
                            if (kitap.Ad.ToLower().Contains(aranan.ToLower()))
                            {
                                Console.WriteLine($"Bulunan Kitap -> Ad: {kitap.Ad} | Yazar: {kitap.Yazar}");
                                bulunduMu = true;
                            }
                        }
                        if (!bulunduMu)
                        {
                            Console.WriteLine("Aramanıza uygun kitap bulunamadı.");
                        }
                    }
                    else if (secim == 5)
                    {
                        Console.Write("Silmek istediğiniz kitabın tam adını girin: ");
                        string silinecekAd = Console.ReadLine() ?? "";

                        Kitap? silinecekKitap = null;
                        foreach (Kitap kitap in kutuphane)
                        {
                            if(kitap.Ad.ToLower() == silinecekAd.ToLower())
                            {
                                silinecekKitap = kitap;
                                break;
                            }
                            
                        }
                         if(silinecekKitap != null)
                        {
                            kutuphane.Remove(silinecekKitap);
                            Console.WriteLine("✅ Kitap başarıyla silindi!");
                        }
                        else
                        {
                            Console.WriteLine("❌ Böyle bir kitap bulunamadı!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Geçersiz seçim!");
                    }
                }
                catch (FormatException)
                {
                    // Sayı girilmesi gereken yere harf girilirse buraya düşer
                    Console.WriteLine("\n❌ HATALI GİRİŞ YAPTINIZ! Lütfen sayısal değerler kullanın.");
                } 
                catch (Exception)
                {
                    // Diğer tüm hatalar için
                    Console.WriteLine("\n❌ BEKLENMEDİK BİR HATA OLUŞTU!");
                }
            }
        }
    }
    public class Kitap
    {
        public string Ad { get; set; } = "";
        public string Yazar { get; set;} = "";
        public double Fiyat { get; set;}

        public Kitap(string ad, string yazar, double fiyat)
        {
            Ad = ad;
            Yazar = yazar;
            Fiyat = fiyat;
        }
    }
}