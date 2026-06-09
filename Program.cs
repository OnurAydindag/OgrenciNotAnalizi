Console.WriteLine("╔══════════════════════════════╗");
Console.WriteLine("║   ÖĞRENCİ NOT ANALİZİ        ║");
Console.WriteLine("╚══════════════════════════════╝");

string ogrenciAdi;

Console.Write("Öğrenci Adını Giriniz: ");
ogrenciAdi = Console.ReadLine();

Console.WriteLine("Girilen Öğrenci: " + ogrenciAdi);

int not1;
int not2;
int not3;

Console.Write("1. Notu Giriniz: ");

while (!int.TryParse(Console.ReadLine(), out not1) || not1 < 0 || not1 > 100)
{
    Console.Write("Not 0-100 arasında olmalıdır. Tekrar giriniz: ");
}
Console.Write("2. Notu Giriniz: ");

while (!int.TryParse(Console.ReadLine(), out not2) || not2 < 0 || not2 > 100)
{
    Console.Write("Not 0-100 arasında olmalıdır. Tekrar giriniz: ");
}
Console.Write("3. Notu Giriniz: ");

while (!int.TryParse(Console.ReadLine(), out not3) || not3 < 0 || not3 > 100)
{
    Console.Write("Not 0-100 arasında olmalıdır. Tekrar giriniz: ");
}

Console.WriteLine("Girilen 1. Not: " + not1);
Console.WriteLine("Girilen 2. Not: " + not2);
Console.WriteLine("Girilen 3. Not: " + not3);

int toplamNot;
toplamNot = not1 + not2 + not3;
double ortalama;
ortalama = toplamNot / 3.0;
string sonuc;
string harfNotu;
Console.WriteLine("Not Ortalaması: " + ortalama);

if (ortalama >= 50)
{
    sonuc = "Geçti";
}
else
{
    sonuc = "Kaldı";
}

if (ortalama >= 90)
{
    harfNotu = "AA";
}
else if (ortalama >= 80)
{
    harfNotu = "BA";
}
else if (ortalama >= 70)
{
    harfNotu = "BB";
}
else if (ortalama >= 60)
{
    harfNotu = "CB";
}
else if (ortalama >= 50)
{
    harfNotu = "CC";
}
else
{
    harfNotu = "FF";
}

Console.WriteLine();

Console.WriteLine("╔══════════════════════════════╗");
Console.WriteLine("║        SONUÇ EKRANI          ║");
Console.WriteLine("╠══════════════════════════════╣");
Console.WriteLine("Öğrenci : " + ogrenciAdi);
Console.WriteLine("1. Not  : " + not1);
Console.WriteLine("2. Not  : " + not2);
Console.WriteLine("3. Not  : " + not3);
Console.WriteLine("Ortalama: " + ortalama);
Console.WriteLine("Sonuç   : " + sonuc);
Console.WriteLine("Harf    : " + harfNotu);
Console.WriteLine("╚══════════════════════════════╝");






