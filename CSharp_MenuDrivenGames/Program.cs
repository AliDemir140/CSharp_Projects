#region veriTipleri

int seviye = 1;
bool kontrol = true;
int secim = 0;
int jeton = 0;
int z = 0;
int adet = 0;
decimal[] kahveFiyatlari = { 90, 120, 150, 150 };
decimal toplamTutar = 0;

string musteriBilgisi = "";
string[] siparisler = new string[3];
string tanimliKullaniciAd = "admin";
string tanimliSifre = "1234";
string gelenKullaniciAd = "";
string gelenSifre = "";

string[] kahveMenu = { "Filtre", "Latte", "Americano", "Espresso" };

string[] menu = new string[] { "Sayı Tahmin", "Barbut", "Yolcu Listesi", "Kahve Sipariş Uygulaması" };

string[] students = { "Hakan", "Sedat", "Arda", "Kenan", "Ali", "Muhammet", "Yiğit", "Berkay" };

string[] countries = { "Danimarka", "Fransa", "Kanada", "Almanya", "İtalya", "İspanya", "Brezilya", "Arjantin" };

string[] passengers = new string[students.Length];

Random rnd = new Random();

DateTime now = DateTime.Now;
DateTime ileriTarih = new DateTime(2100, 01, 01);

int day = DateTime.Now.Day;
int month = DateTime.Now.Month;
int year = DateTime.Now.Year;
int hour = DateTime.Now.Hour;

#endregion veriTipleri

#region Kod
Console.WriteLine("Hangi işlemi yapmak istiyorsunuz? ");

for (int i = 0; i < menu.Length; i++)
{
    Console.WriteLine($"{i + 1}-{menu[i]}");
}

try
{
    do
    {
        Console.WriteLine("Seçim: ");
        secim = Convert.ToInt32(Console.ReadLine());

        if (secim > menu.Length || secim <= 0)
        {
            Console.WriteLine("Lütfen 1-4 arası seçim yapınız!");
        }
        else
            kontrol = false;
    }

    while (kontrol);

    if (secim == 1)
    #region sayiTahmin
    {
        while (seviye <= 5)
        {
            int hak = 5;
            int seviyeLimit = seviye * 10;
            int rndSayi = rnd.Next(1, seviyeLimit + 1);

            Console.WriteLine("\n--- Sayı Tahmin Oyunu ---");
            Console.WriteLine("Seviye: " + seviye);
            Console.WriteLine($"1 ile {seviyeLimit} arasında bir sayı tutuldu. Tahmin etmeye çalış!");

            bool dogruTahmin = false;

            for (int i = 1; i <= hak; i++)
            {
                Console.Write("Tahminin: ");
                int tahmin = Convert.ToInt32(Console.ReadLine());

                if (tahmin == rndSayi)
                {
                    Console.WriteLine("Tebrikler, doğru tahmin!");
                    dogruTahmin = true;

                    if (seviye < 5)
                    {
                        seviye++;
                        Console.WriteLine("Seviye atladınız! Yeni Seviye: " + seviye);
                    }
                    else
                    {
                        Console.WriteLine("Maksimum seviyeye ulaştınız! Oyun tamamlandı.");
                    }

                    break;
                }
                else if (tahmin < rndSayi)
                {
                    Console.WriteLine("Daha yüksek bir sayı girin.");
                }
                else
                {
                    Console.WriteLine("Daha düşük bir sayı girin.");
                }

                Console.WriteLine($"Kalan hakkınız: {hak - i}");
            }

            if (dogruTahmin == false)
            {
                Console.WriteLine("Tahmin hakkınız bitti. Oyun sona erdi.");
                break;
            }

            Console.WriteLine("\nDevam etmek için bir tuşa basın...");
            Console.ReadKey();
            Console.Clear();
        }
    }
    #endregion

    else if (secim == 2)
    #region Barbut
    {
        kontrol = true;
        do
        {
            Console.WriteLine("Jeton almadan oyun oynayamazsınız! Kaç jeton almak istiyorsunuz?");
            jeton = Convert.ToInt32(Console.ReadLine());

            if (jeton <= 0 || jeton > 100)
            {
                Console.WriteLine("Jeton sınırı 1-100 arasındadır!");
            }
            else
            {
                Console.WriteLine("Jeton miktarınız: " + jeton);
                kontrol = false;
            }
        } while (kontrol);

        jeton = jeton - 2;
        Console.WriteLine("Barbut oyunu için 2 jeton kullanıldı. Kalan jeton sayınız: " + jeton);
        Console.WriteLine();
        Console.WriteLine("1. Kullanıcının adı: ");
        string ad1 = Console.ReadLine();
        Console.WriteLine("2. Kullanıcının adı: ");
        string ad2 = Console.ReadLine();
        Console.WriteLine();

        Console.WriteLine(ad1 + " zar atsın");
        Console.ReadLine();
        int zar1 = rnd.Next(1, 7);
        Console.WriteLine(ad1 + " attığı zar: " + zar1);
        Console.WriteLine();

        Console.WriteLine(ad2 + " zar atsın");
        Console.ReadLine();
        int zar2 = rnd.Next(1, 7);
        Console.WriteLine(ad2 + " attığı zar: " + zar2);
        Console.WriteLine();

        if (zar1 > zar2)
        {
            Console.WriteLine("***** " + ad1 + " Kazandı!" + " *****");
        }
        else if (zar1 == zar2)
        {
            Console.WriteLine("Berabere!");
        }
        else
            Console.WriteLine("***** " + ad2 + " Kazandı!" + " *****");
    }



    #endregion Barbut
    else if (secim == 3)
    #region YolcuListesi
    {
        Console.WriteLine("yolcu listesi için işlemi onaylıyor musunuz? (e)");
        string gelenDeger = Console.ReadLine();

        if (gelenDeger == "e")
        {
            for (int i = 0; i < students.Length; i++)
            {
                int rastgele = rnd.Next(0, students.Length);
                string country = countries[rastgele];
                int randomDay = rnd.Next(1, 366);

                DateTime date = DateTime.Now.AddDays(randomDay);

                string passenger = $"Yolcu: {students[i]} Ülke: {country} Tarih: {date}";
                passengers[i] = passenger;
            }

            foreach (string p in passengers)
            {
                Console.WriteLine(p);
            }

        }
    }
    #endregion YolcuListesi

    else if (secim == 4)
    #region KahviSiparis
    {
        Console.WriteLine("Kullanıcı ad: ");
        gelenKullaniciAd = Console.ReadLine();
        Console.WriteLine("Şifre: ");
        gelenSifre = Console.ReadLine();

        if (gelenKullaniciAd == tanimliKullaniciAd && gelenSifre == tanimliSifre)
        {
            do
            {
                for (int i = 0; i < kahveMenu.Length; i++)
                {
                    Console.WriteLine($"{i + 1}-{kahveMenu[i]}-{kahveFiyatlari[i]}");
                }

                try
                {
                    Console.WriteLine("Seçim: ");
                    int kahveSecim = int.Parse(Console.ReadLine());

                    if (kahveSecim < 1 || kahveSecim > kahveMenu.Length)
                    {
                        Console.WriteLine($"Lütfen 1 ile {kahveMenu.Length} aralığında bir değer girin");
                    }
                    else
                    {
                        musteriBilgisi = "";  // Her sipariş için sıfırlama
                        string gelenKahve = kahveMenu[kahveSecim - 1];
                        decimal gelenFiyat = kahveFiyatlari[kahveSecim - 1];

                        Console.WriteLine("Adet: ");
                        adet = int.Parse(Console.ReadLine());
                        toplamTutar = adet * gelenFiyat;

                        Console.WriteLine("Ad: ");
                        musteriBilgisi += Console.ReadLine() + " ";
                        Console.WriteLine("Soyad: ");
                        musteriBilgisi += Console.ReadLine() + " ";
                        Console.WriteLine("Adres: ");
                        musteriBilgisi += Console.ReadLine() + " ";

                        musteriBilgisi += $"Seçili Kahve: {gelenKahve} Birim Fiyat: {gelenFiyat} Adet: {adet} Toplam Tutar: {toplamTutar}";

                        Console.WriteLine(musteriBilgisi);

                        siparisler[z] = musteriBilgisi;
                        z++;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            } while (z < 3);

            Console.WriteLine("***Alınan Siparişler****");
            foreach (string siparis in siparisler)
            {
                Console.WriteLine(siparis);
            }
        }
        else
        {
            Console.WriteLine("Kullanıcı bilgileriniz hatalı!!!");
        }
    }
    #endregion KahviSiparis
}

catch (Exception ex)
{
    Console.WriteLine("Hata: " + ex.Message);
}
#endregion Kod

