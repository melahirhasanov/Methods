#region Task 1.1
Console.OutputEncoding=System.Text.Encoding.UTF8;
Console.Write("Enter a: ");

double a;
while(! double.TryParse(Console.ReadLine(),out a))
{
    Console.WriteLine("Zəhmət olmazsa ədəd daxil edin!");
    Console.Write("Enter a: ");

};
Console.Write("Enter b: ");
double b;
while (!double.TryParse(Console.ReadLine(), out b)){
Console.WriteLine("Zəhmət olmazsa ədəd daxil edin!");
    Console.Write("Enter b: ");
}




double c= a + b;
Console.WriteLine("iki ədədin cəmi: "+c);
#endregion
#region Task 1.2
Console.Write("Düzbucaqlının uzunluğunu daxil edin: ");
double lentgth;
while (! double.TryParse(Console.ReadLine(), out lentgth))
{
    Console.WriteLine("Yanlış daxiletmə. Uzunluq üçün etibarlı nömrə daxil edin.");
    Console.Write("Düzbucaqlının uzunluğunu daxil edin: ");
}
Console.Write("Düzbucaqlının enini daxil edin: ");
double width;
while (! double.TryParse(Console.ReadLine(), out width))
{
    Console.WriteLine("Yanlış daxiletmə. En üçün etibarlı nömrə daxil edin.");
    Console.Write("Düzbucaqlının uzunluğunu daxil edin: ");
}
 c = lentgth * width;
Console.WriteLine("Düzbucaqlının sahəsi: "+c);

#endregion
#region Task 1.3
Console.WriteLine("zəhmət olmazsa müsbət 3 rəqəmli ədəd daxil edin: ");
int d;
int e=0;
int p=0;


while (!int.TryParse(Console.ReadLine(), out d) && d < 100 || d > 999) { 
    Console.WriteLine("Zəhmət olmazsa müsbət 3 rəqəmli ədəd daxil edin: ");
    Console.Write("Enter d: ");
}


    
        while (d >= 1)
        {
            e=d%10;
            p += e;
            d = d / 10;
        };
        Console.WriteLine("Rəqəmlərin cəmi: " + p);



#endregion
#region Task 1.4
Console.WriteLine("Zəhmət olmazsa n tam ədədini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n)&&n%1!=0)
{
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");
    Console.Write("Enter n: ");
}
if(n%3==0&& n%7==0)
        {
    Console.WriteLine("n ədədi həm 3-ə həm də 7-ə bölünür.");
}
else
{
    Console.WriteLine("n ədədi həm 3-ə həm də 7-ə bölünmür.");
}



#endregion
#region Task 1.5
Console.WriteLine("Zəhmət olmazsa n tam ədədini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0) { 
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");
 }
Console.WriteLine("Zəhmət olmazsa m tam ədədini daxil edin: ");
int m;
while (!int.TryParse(Console.ReadLine(), out m) && m % 1 != 0)
{
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");
}
if(n%2==0 && m % 2 == 0)
{
    Console.WriteLine("Hər iki ədəd cütdür.");
}
else
{
    Console.WriteLine("Hər iki ədəd cüt deyil.");

}
#endregion
#region Task 1.6
Console.WriteLine("Zəhmət olmazsa n tam ədədini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0)
{
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");
}
Console.WriteLine("Zəhmət olmazsa m tam ədədini daxil edin: ");
int m;
while (!int.TryParse(Console.ReadLine(), out m) && m % 1 != 0)
{
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");
}
int u=0;
while (n < m)
{
    if ((n + 1) % 2 != 0)
    {
        u++;
        n = n + 2;
    }
    else
    {
        n++;
    }
}
Console.WriteLine("n və m arasında tək ədədlərin sayı: " + u);
#endregion
#region Task 1.7
Console.WriteLine("Zəhmət olmazsa n tam ədədini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0)
{
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");
}
if(n% 2 == 0&&n%5==0)
{
    Console.WriteLine("n ədədi həm 2-yə, həm 5-ə tam bölünür");
}
else
{
    Console.WriteLine("n ədədi həm 2-yə həm 5-ə tam bölünmür.");
}
#endregion
#region Task 1.8
Console.WriteLine("Zəhmət olmazsa n tam ədədini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0)
{
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");
}
Console.WriteLine("Zəhmət olmazsa m tam ədədini daxil edin: ");
int m;
while (!int.TryParse(Console.ReadLine(), out m) && m % 1 != 0)
{
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");
}
int s=0;
if (n%2!=0 && m % 2 != 0)
{
    s = n * m;
    Console.WriteLine("Hər iki ədəd təkdir. Onların hasil: " + s);
}
else
{
    Console.WriteLine("Hər iki ədəd Cüt deyil.");
}
#endregion
#region Task 1.9
Console.WriteLine("Zəhmət olmazsa n tam ədədini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0)
{
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");
}
Console.WriteLine("Zəhmət olmazsa m tam ədədini daxil edin: ");
int m;
while (!int.TryParse(Console.ReadLine(), out m) &&m % 1 != 0)
{
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");
}
int u = 0;
while (n < m)
{
    if ((n + 1) % 2 == 0)
    {
        u++;
        n = n + 2;
    }
    else
    {
        n++;
    }

}
Console.WriteLine("n və m arasında Cüt ədədlərin sayı: " + u);

#endregion
#region Task 2.1
Console.WriteLine("Zəhmət olmazsa n tam ədədini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0)
{
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");
} Console.WriteLine("Zəhmət olmazsa m tam ədədini daxil edin: ");
while (!int.TryParse(Console.ReadLine(), out m) || m % 1 != 0)
{
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");
}
int s = 0;
if (n <= m)
{
    s = m - n;
    Console.WriteLine("müştəriyə qaytarılacaq məblağ"+s);

}
else{
    s = n - m;
    Console.WriteLine("müştərinin əlavə ödənməsi gərəkən məbləğ" + s);
};
#endregion
#region Task 2.2
Console.WriteLine("Zəhmət olmazsa yaş daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0)
{
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");
}
if (n < 12)
{ Console.WriteLine("Ödənişiniz 5 Azndir"); }
else
{
    Console.WriteLine("Ödənişiniz 8 Azndir");
}

#endregion
#region Task 2.3
Console.WriteLine("Zəhmət olmazsa 0-100 arası ədəd daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0 && (n < 0 || n > 100))
{
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");
}
if (n >= 51)
{
    Console.WriteLine("Keçdi");
}
else { Console.WriteLine("Kəsildi"); }
#endregion
#region Task 2.4
Console.WriteLine("Zəhmət olmazsa Sifarişin məbləğini daxil edin: ");
int n;
int b = 0;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0)
{
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");

}
if (n >= 50)
{
    Console.WriteLine("Çatdırılma pulsuzdur, odenis: "+n+" Azn");
}
else
{
    b = n + 5;
    Console.WriteLine("Odenisiniz " + b + " Azn");
}

#endregion
#region Task 2.5
Console.WriteLine("Zəhmət olmazsa Sifarişin məbləğini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n)&& n % 1 != 0)
{
    Console.WriteLine("Zəhmət olmazsa tam ədəd daxil edin: ");
}
if (n < 0)
{
    Console.WriteLine("Ədəd mənfidir");
}
else if (n == 0)
{
    Console.WriteLine("Ədəd 0-dır");
}
else{ Console.WriteLine("Ədəd müsbətdir"); }
#endregion
#region Task 2.6
Console.WriteLine("Musbet n tam ededini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0 && n <= 0)
{
    Console.WriteLine("Zəhmət olmazsa musbet tam ədəd daxil edin: ");
}
int b = 1;
while (b <= n)
{
    Console.WriteLine(b);
    b++;

}
#endregion
#region Task 2.7
Console.WriteLine("Musbet n tam ededini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0 && n<=0)
{
    Console.WriteLine("Zəhmət olmazsa musbet tam ədəd daxil edin: ");
}
int p = 0;
int b = 0;
while (b <= n)
{
    p += b;
    b++;

}
Console.WriteLine("1-dən n-ə qədər olan ədədlərin cəmi: " + p);

#endregion
#region Task 2.8
Console.WriteLine(" n tam ededini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0 )
{
    Console.WriteLine("Zəhmət olmazsa  tam ədəd daxil edin: ");
}
int b = 10;
int c;
for (int i = 1; i <= b; i++)
{ c = i * n;
Console.WriteLine(c); }

#endregion
#region Task 2.9
int sum = 0;
int sehife;
for (int i = 1; i <= 7; i++) {
    Console.Write("Gunu daxil edin: ");
    int day = int.Parse(Console.ReadLine());

    switch (day)
    {
        case 1:
            Console.Write("Oxunan sehife sayini daxil edin: ");
            break;
        case 2:
            Console.Write("Oxunan sehife sayini daxil edin: ");
            break;

        case 3:
            Console.Write("Oxunan sehife sayini daxil edin: ");
            break;

        case 4:
            Console.Write("Oxunan Sehife sayini daxil edin: ");
            break;

        case 5:
            Console.Write("Oxunan sehife sayini daxil edin: ");
            break;

        case 6:
            Console.Write("Oxunan Sehife sayini daxil edin: ");
            break;

        case 7:
            Console.Write("Oxunan Sehife sayini daxil edin: ");
            break;
        default:
            Console.Write("yanlis gun daxil edildi");
            continue;
    }
    sehife=int.Parse(Console.ReadLine());
    sum += sehife;



}
Console.WriteLine(sum);
#endregion
#region Task 2.10
Console.WriteLine("Musbet n tam ededini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0 && n <= 0)
{
    Console.WriteLine("Zəhmət olmazsa musbet tam ədəd daxil edin: ");
}
for (int i = n; i > 0; i--)
{
    Console.WriteLine(i);
}

#endregion

#region Task 2.11
Console.WriteLine("Zəhmət olmazsa telebe sayini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0)
{
    Console.WriteLine("Zəhmət olmazsa  tam ədəd daxil edin: ");
}
int p = 0;
int f = 0;
for (int i = 1; i <= n; i++)
{
    Console.Write("Zehmet olmazsa telebenin balini daxil edin: ");
    int g;
    while (!int.TryParse(Console.ReadLine(), out g) && g % 1 != 0 && g<0 || g>100)
    {
        Console.WriteLine("Zəhmət olmazsa 0-100 aralığında  tam ədəd daxil edin: ");
    }
    if (g >= 51)
    {
        p += 1;
    }
    else { f += 1; }
}
Console.WriteLine("Kecen telebe sayi: " + p);
Console.WriteLine("Kesilen telebe sayi: " + f);

#endregion
#region Task 2,12
Console.Write("Musbet n tam ededini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0 && n <= 0)
{
    Console.Write("Zəhmət olmazsa musbet tam ədəd daxil edin: ");
}
    int p = 0;
    for (int i = 1; i <= n; i++)
    {
        Console.Write("Zehmet olmazsa ededi daxil edin: ");
        int g;
    while (int.TryParse(Console.ReadLine(), out g) && g % 1 == 0 && n > 0)
    {
        p += g;
    }

}
Console.Write(p);
#endregion
#region Task 3.1
Console.Write("Musbet n tam ededini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0 && n <= 0)
{
    Console.Write("Zəhmət olmazsa musbet tam ədəd daxil edin: ");
}
int rev = 0;
while (n > 0) {
    rev = rev * 10 + n % 10;
    n /= 10;
}
Console.Write(rev);
#endregion
#region Task 3.2

Console.Write("Musbet n tam ededini daxil edin: ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) && n % 1 != 0 && n <= 0)
{
    Console.Write("Zəhmət olmazsa musbet tam ədəd daxil edin: ");
}
int a = 0;
int b = 1;

for (int i = 0; i <n; i++)
{
    Console.WriteLine(a + "");
    c = a + b;
    a = b;
    b = c;


}
#endregion
