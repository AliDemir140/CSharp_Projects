decimal bakiye = 1000;
int secim = 0;
int domates = 30;
int biber = 25;
int patlican = 50;
int telefon = 2000;
int tablet = 1000;
int bilgisayar = 10000;
int tshirt = 200;
int pantolon = 500;
int gomlek = 350;

try
{

    Console.WriteLine("Değer gir: ");
    string deger = Console.ReadLine().ToUpper();

    if (deger == "DOMATES" || deger == "BİBER" || deger == "PATLICAN")
    {
        Console.WriteLine("Manav reyonumuz zemin kattadır.");
        Console.WriteLine("Hangi ürünü almak istiyorsunuz?");
        Console.WriteLine("1- Domates = 30 TL");
        Console.WriteLine("2- Biber = 25 TL");
        Console.WriteLine("3- Patlıcan= 50 TL");
        secim = Convert.ToInt32(Console.ReadLine());

        if (secim == 1)
        {
            bakiye = bakiye - domates;
            Console.WriteLine("Aldığınız ürün domates " + domates + " TL Yeni bakiyeniz: " + bakiye);
        }
        else if (secim == 2)
        {
            bakiye = bakiye - biber;
            Console.WriteLine("Aldığınız ürün biber " + biber + " TL Yeni bakiyeniz: " + bakiye);
        }
        else if (secim == 3)
        {
            bakiye = bakiye - patlican;
            Console.WriteLine("Aldığınız ürün patlıcan " + patlican + " TL Yeni bakiyeniz: " + bakiye);
        }
        else
            Console.WriteLine("Lütfen 1 ile 3 arası seçim yapın.");
    }

    else if (deger == "TELEFON" || deger == "TABLET" || deger == "BILGISAYAR")
    {
        Console.WriteLine("Teknoloji reyonumuz 2. kattadır.");
        Console.WriteLine("Hangi ürünü almak istiyorsunuz?");
        Console.WriteLine("1- Telefon = 2000 TL");
        Console.WriteLine("2- Tablet = 1000 TL");
        Console.WriteLine("3- Bilgisayar= 10000 TL");
        secim = Convert.ToInt32(Console.ReadLine());

        if (secim == 1)
        {
            bakiye = bakiye - telefon;
            Console.WriteLine("Aldığınız ürün telefon." + telefon + " TL Yeni bakiyeniz: " + bakiye);
        }
        else if (secim == 2)
        {
            bakiye = bakiye - tablet;
            Console.WriteLine("Aldığınız ürün tablet." + tablet + " TL Yeni bakiyeniz: " + bakiye);
        }
        else if (secim == 3)
        {

            if (bakiye < bilgisayar)
            {
                Console.WriteLine("Almak istediğiniz ürün bilgisayar " + bilgisayar + " TL. Sizin bakiyeniz: " + bakiye + " TL Yetersiz bakiye!");
            }

            else
            {
                bakiye = bakiye - bilgisayar;
                Console.WriteLine("Aldığınız ürün bilgisayar." + bilgisayar + " TL Yeni bakiyeniz: " + bakiye);

            }

        }
        else
            Console.WriteLine("Lütfen 1 ile 3 arası seçim yapın.");
    }
    else if (deger == "TSHIRT" || deger == "PANTOLON" || deger == "GOMLEK")
    {
        Console.WriteLine("Giyim reyonumuz 3. kattadır.");
        Console.WriteLine("Hangi ürünü almak istiyorsunuz?");
        Console.WriteLine("1- Tshirt = 200 TL");
        Console.WriteLine("2- Pantolon = 500 TL");
        Console.WriteLine("3- Gömlek= 350 TL");
        secim = Convert.ToInt32(Console.ReadLine());

        if (secim == 1)
        {
            bakiye = bakiye - tshirt;
            Console.WriteLine("Aldığınız ürün tshirt." + tshirt + "TL Yeni bakiyeniz: " + bakiye);
        }
        else if (secim == 2)
        {
            bakiye = bakiye - pantolon;
            Console.WriteLine("Aldığınız ürün pantolon." + pantolon + "TL Yeni bakiyeniz: " + bakiye);
        }
        else if (secim == 3)
        {
            bakiye = bakiye - gomlek;
            Console.WriteLine("Aldığınız ürün gömlek." + gomlek + "TL Yeni bakiyeniz: " + bakiye);
        }
        else
            Console.WriteLine("Lütfen 1 ile 3 arası seçim yapın.");
    }
    else if (deger == "BARBUT" || deger == "101" || deger == "TAVLA")
    {
        Console.WriteLine("Oyun alanı 4.kattadır.");
        Console.WriteLine("Jeton almadan oyun oynayamazsınız! Kaç jeton almak istiyorsunuz?");
        int jeton = Convert.ToInt32(Console.ReadLine());

        if (jeton < 0)
        {
            Console.WriteLine("Lütfen 0'dan büyük rakam veya sayılar giriniz!");
        }
        else if (jeton > 100)
        {
            Console.WriteLine("Maksimum jeton sınırı 100'dür!");
        }
        Console.WriteLine("Jeton miktarınız: "+jeton);
        Console.WriteLine("Hangi oyunu oynamak istiyorsunuz?");
        Console.WriteLine("1- Barbut");
        secim = Convert.ToInt32(Console.ReadLine());
        if (secim == 1)
        {
            jeton = jeton - 2;
            Console.WriteLine("Barbut oyunu için 2 jeton kullanıldı. Kalan jeton sayınız: "+jeton);
            Console.WriteLine();
            Console.WriteLine("1. Kullanıcının adı: ");
            string ad1 = Console.ReadLine();
            Console.WriteLine("2. Kullanıcının adı: ");
            string ad2 = Console.ReadLine();
            Console.WriteLine();

            Console.WriteLine(ad1 + " zar atsın");
            Console.ReadLine();
            Random rnd = new Random();
            int zar1 = rnd.Next(1, 7);
            Console.WriteLine(ad1 + " attığı zar: " + zar1);
            Console.WriteLine();

            Console.WriteLine(ad2 + " zar atsın");
            Console.ReadLine();
            rnd = new Random();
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
    }
    else
        Console.WriteLine("Böyle bir reyonumuz bulunmamaktadır!");
}
catch (Exception ex)
{
    Console.WriteLine(ex);
}

Console.ReadLine();
