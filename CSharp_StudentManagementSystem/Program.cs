string[] tablo = { "Öğrenci Ekle", "Öğrenci Listele", "Öğrenci Sil", "Çıkış" };
int[] tabloSira = { 1, 2, 3, 4 };

int diziBoyutu = HataMesajıVer();

string[] ogrenciler = new string[diziBoyutu];
int[] ogrenciSira = new int[diziBoyutu];

int ogrenciSayisi = 0;

try
{
    do
    {
        MenuYaz(tablo, tabloSira);

        Console.WriteLine("Hangi işlemi yapmak istiyorsunuz? ");
        int secim = Convert.ToInt32(Console.ReadLine());

        if (secim <= 0 || secim > tabloSira.Length)
        {
            Console.WriteLine("Lütfen 1 ile 4 arası sayı giriniz!");
        }
        else if (secim == 1)
        {
            OgrenciEkle();
        }
        else if (secim == 2)
        {
            OgrenciListele();
        }
        else if (secim == 3)
        {
            OgrenciSil();
        }
        else if (secim == 4)
        {
            CikisYap();
            break;
        }
    }
    while (true);

}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}



void MenuYaz(string[] t, int[] tSira)
{
    for (int i = 0; i < t.Length; i++)
    {
        Console.WriteLine($"{tSira[i]}-{t[i]}");
    }
}

void OgrenciEkle()
{
    Console.Clear();
    if (ogrenciSayisi >= ogrenciler.Length)
    {
        Console.WriteLine("Dizi dolu, öğrenci eklenemiyor!");
        return;
    }
    else
    {
        Console.WriteLine("Öğrenci adı girin: ");
        string isim = Console.ReadLine();

        ogrenciler[ogrenciSayisi] = isim;
        ogrenciSayisi++;
        ogrenciSira[ogrenciSayisi - 1] = ogrenciSayisi;

        Console.WriteLine($"\n{isim} adlı öğrenci başarıyla eklendi!\n");

        Console.WriteLine("İşlemlere devam etmek için herhangi bir tuşa basın.");
        Console.ReadKey();
        Console.Clear();
    }
}

void OgrenciListele()
{
    Console.Clear();
    Console.WriteLine("\n--- Öğrenci Listesi ---");
    for (int i = 0; i < ogrenciSayisi; i++)
    {
        Console.WriteLine($"{ogrenciSira[i]} - {ogrenciler[i]}");
    }
    Console.WriteLine();
    Console.WriteLine("İşlemlere devam etmek için herhangi bir tuşa basın.");
    Console.ReadKey();
    Console.Clear();
}

void OgrenciSil()
{
    Console.Clear();
    Console.WriteLine("\n--- Öğrenci Listesi ---");

    for (int i = 0; i < ogrenciSayisi; i++)
    {
        Console.WriteLine($"{ogrenciSira[i]} - {ogrenciler[i]}");
    }

    Console.Write("Silinecek öğrencinin numarasını girin: ");
    int silinecekNo = Convert.ToInt32(Console.ReadLine());

    int silIndex = -1;

    for (int i = 0; i < ogrenciSayisi; i++)
    {
        if (ogrenciSira[i] == silinecekNo)
        {
            silIndex = i;
            break;
        }
    }

    if (silIndex == -1)
    {
        Console.WriteLine("Böyle bir öğrenci numarası yok!");
        return;
    }

    for (int i = silIndex; i < ogrenciSayisi - 1; i++)
    {
        ogrenciler[i] = ogrenciler[i + 1];
        ogrenciSira[i] = ogrenciSira[i + 1];
    }

    ogrenciler[ogrenciSayisi - 1] = null;
    ogrenciSira[ogrenciSayisi - 1] = 0;
    ogrenciSayisi--;

    Console.WriteLine("Öğrenci başarıyla silindi.");

    for (int i = 0; i < ogrenciSayisi; i++)
    {
        ogrenciSira[i] = i + 1;
    }
    Console.WriteLine("İşlemlere devam etmek için herhangi bir tuşa basın.");
    Console.ReadKey();
    Console.Clear();
}

void CikisYap()
{
    Console.Clear();
    Console.WriteLine("Uygulamdan çıkış yapılıyor... Çıkışı tamamlamak için herhangi bir tuşa basınız");
    Console.ReadKey();
}

int HataMesajıVer()
{
    int dBoyutu = 0;
    while (true)
    {
        Console.WriteLine("İşlemlerden önce kaç öğrencilik dizi istiyorsun? ");

        try
        {
            dBoyutu = Convert.ToInt32(Console.ReadLine());

            if (dBoyutu > 0)
            {
                break;
            }
            else
            {
                Console.WriteLine("Lütfen pozitif bir sayı giriniz!");
            }
        }
        catch
        {
            Console.WriteLine("Geçerli bir sayı girmediniz!");
        }
    }
    return dBoyutu;
}