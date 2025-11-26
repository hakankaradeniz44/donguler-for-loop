
internal class Program
{
    private static void Main(string[] args)
    {
        //ekranda girilen sayıya kadar olan  tek sayıları yazdırma
        Console.WriteLine("Lütfen bir sayı giriniz:");
        int sayac = int.Parse(Console.ReadLine());
        for (int i = 0; i < sayac; i++)
        {
            //komutlar
            if (i % 2 == 1)
                Console.WriteLine(i);

        }
        //1 den 1000 e kadar olan tek ve çift sayıların kendi içlerindeki toplamlarını ekrana yazdırma
        int tekToplam = 0;
        int ciftToplam = 0;
        for (int i = 0; i < 1000; i++)
        {
            if (i % 2 == 1)
                tekToplam += i; //tekToplam = tekToplam + i;
            else
                ciftToplam += i; //ciftToplam = ciftToplam + i;

        }
        Console.WriteLine("Tek Toplam: " + tekToplam);
        Console.WriteLine("Çift Toplam: " + ciftToplam);
    }
}

//break, continue

