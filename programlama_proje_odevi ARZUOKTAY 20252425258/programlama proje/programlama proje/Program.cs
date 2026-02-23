class program
{
    static void Main(string[] args)
    {

        //1.madde:kullanıcıdan kac gunluk veri girisi alınacak//
        int gunSayisi;

        Console.Write("Kaç günlük satış verisi gireceksiniz: ");
        gunSayisi = Convert.ToInt32(Console.ReadLine());

        while (gunSayisi <= 0)
        {
            Console.WriteLine("Hatalı giriş! Gün sayısı 0 veya negatif olamaz.");
            Console.Write("Lütfen tekrar giriniz: ");
            gunSayisi = Convert.ToInt32(Console.ReadLine());
        }
        //2.madde:gun sayisi kadar elaman double dizi//
        double[] gunlukSatislar = new double[gunSayisi];

        //3-4.madde:gunluk satis tutarini kullanicidan alarak diziye aktarma//
        for (int i = 0; i < gunSayisi; i++)
        {
            double satis;

            do
            {
                Console.Write($"{i + 1}. gün satış tutarını giriniz: ");
                satis = Convert.ToDouble(Console.ReadLine());

                if (satis < 0)
                {
                    Console.WriteLine("Negatif satış girilemez, tekrar deneyiniz.");
                }

            } while (satis < 0);

            gunlukSatislar[i] = satis;
        }

        //5.madde:gunluk satislarin toplamini hesaplayan metot//
        static double ToplamSatisHesapla(double[] gunlukSatislar)
        {
            double toplam = 0;

            for (int i = 0; i < gunlukSatislar.Length; i++)
            {
                toplam += gunlukSatislar[i];
            }

            return toplam;
        }
        double toplamSatis = ToplamSatisHesapla(gunlukSatislar);
        Console.WriteLine("Toplam satış: " + toplamSatis);

        //6.madde:gunluk satislarin ortalamasini hesaplayan metot//
        static double OrtalamaSatisHesapla(double[] gunlukSatislar)
        {
            double toplam = 0;

            for (int i = 0; i < gunlukSatislar.Length; i++)
            {
                toplam += gunlukSatislar[i];
            }

            double ortalama = toplam / gunlukSatislar.Length;
            return ortalama;
        }
        double ortalamaSatis = OrtalamaSatisHesapla(gunlukSatislar);
        Console.WriteLine("Ortalama satış: " + ortalamaSatis);

        //7.madde:en yuksek satis tutarini hesaplayan metot//
        static double EnYuksekSatis(double[] gunlukSatislar)
        {
            double enYuksek = gunlukSatislar[0];

            for (int i = 1; i < gunlukSatislar.Length; i++)
            {
                if (gunlukSatislar[i] > enYuksek)
                {
                    enYuksek = gunlukSatislar[i];
                }
            }

            return enYuksek;
        }
        double enYuksekSatis = EnYuksekSatis(gunlukSatislar);
        Console.WriteLine("En yüksek satış: " + enYuksekSatis);

        //8.madde:en dusuk satis tutarini heaplayan metot//
        static double EnDusukSatis(double[] gunlukSatislar)
        {
            double enDusuk = gunlukSatislar[0];

            for (int i = 1; i < gunlukSatislar.Length; i++)
            {
                if (gunlukSatislar[i] < enDusuk)
                {
                    enDusuk = gunlukSatislar[i];
                }
            }

            return enDusuk;
        }
        double enDusukSatis = EnDusukSatis(gunlukSatislar);
        Console.WriteLine("En düşük satış: " + enDusukSatis);

        //9.madde:en yuksek satisin yapildigi gunu(1den baslayarak bulan)metot//
        static int EnYuksekSatisGunu(double[] gunlukSatislar)
        {
            double enYuksek = gunlukSatislar[0];
            int gun = 1;

            for (int i = 1; i < gunlukSatislar.Length; i++)
            {
                if (gunlukSatislar[i] > enYuksek)
                {
                    enYuksek = gunlukSatislar[i];
                    gun = i + 1;
                }
            }

            return gun;
        }
        int enYuksekSatisGunu = EnYuksekSatisGunu(gunlukSatislar);
        Console.WriteLine("En yüksek satışın yapıldığı gün: " + enYuksekSatisGunu);

        //10.madde://
        Console.WriteLine("\n--- SATIŞ ANALİZİ SONUÇLARI ---");

        Console.WriteLine("Toplam satış: " + toplamSatis);
        Console.WriteLine("Ortalama satış: " + ortalamaSatis);
        Console.WriteLine("En yüksek satış: " + enYuksekSatis);
        Console.WriteLine("En düşük satış: " + enDusukSatis);
        Console.WriteLine("En yüksek satışın yapıldığı gün: " + enYuksekSatisGunu);

        Console.ReadLine();


    }
}

