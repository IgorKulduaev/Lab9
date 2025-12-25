//Console.Write("Введите числитель первой дроби:");
//int n1 = int.Parse(Console.ReadLine()!);
//Console.Write("Введите знаменатель первой дроби:");
//int d1 = int.Parse(Console.ReadLine()!);
//Console.Write("Введите числитель второй дроби:");
//int n2 = int.Parse(Console.ReadLine()!);
//Console.Write("Введите знаменатель второй дроби:");
//int d2 = int.Parse(Console.ReadLine()!);
////Drob drob1 = new Drob(n1, d1);
////drob1.Print();
////Drob drob2 = new Drob(n2, d2);
////drob2.Print();
////Drob drob3 = drob1.Add(drob2);
////drob3.Print();
////Drob drob4 = drob1.Sub(drob2);
////drob4.Print();
////Drob drob5 = drob1.Mult(drob2);
////drob5.Print();
////Drob drob6 = drob1.Div(drob2);
////drob6.Print();
//Console.WriteLine($"Количество объектов класса дробь:{Drob.count}");
//class Drob
//{
//    private int numerator;
//    private int denominator;
//    public static int count = 0;
//    public Drob(int _numerator, int _denominator)
//    {
//        this.numerator = _numerator;
//        this.denominator = _denominator;
//        count++;
//    }
//    public int Numerator
//    {
//        get { return numerator; }
//        set { numerator = value; }
//    }
//    public int Denominator
//    {
//        get { return denominator; }
//        set { if (value != 0) denominator = value; }

//    public Drob Add(Drob drob)
//    {
//        int num = this.numerator * drob.denominator + this.denominator * drob.numerator;
//        int den = this.denominator * drob.denominator;
//        return new Drob(num, den);
//    }
//    public Drob Sub(Drob drob)
//    {
//        int num = this.numerator * drob.denominator - this.denominator * drob.numerator;
//        int den = this.denominator * drob.denominator;
//        return new Drob(num, den);
//    }
//    public Drob Mult(Drob drob)
//    {
//        int num = this.numerator * drob.numerator;
//        int den = this.denominator * drob.denominator;
//        return new Drob(num, den);
//    }
//    public Drob Div(Drob drob)
//    {
//        int num = this.numerator * drob.denominator;
//        int den = this.denominator * drob.numerator;
//        return new Drob(num, den);
//    }
//    public void Print()
//    {
//        Console.WriteLine(numerator + "/" + denominator);
//    }
//}


Console.Write("Введите часы:");
int hours = int.Parse(Console.ReadLine()!);
Console.Write("Введите минуты:");
int minutes = int.Parse(Console.ReadLine()!);
Console.Write("Введите секунды:");
int seconds = int.Parse(Console.ReadLine()!);
Time vreme = new Time(hours, minutes, seconds);
vreme.Print();  
vreme.tenMinutes();
vreme.totalMinutes();
public class Time
    {
    private int hours;
    private int minutes;
    private int seconds;
    public Time(int hours, int minutes, int seconds)
    {
        this.hours = hours;
        this.minutes = minutes;
        this.seconds = seconds;
    }
    public int Hours
    {
        get { return hours; }
        set { if (value >= 0 && value <= 24) hours = value; }
    }
    public int Minutes
    {
        get { return minutes; }
        set { if (value >= 0 && value <= 60) minutes = value; }

    }
    public int Seconds
    {
        get { return seconds; }
        set { if (value >= 0 && value <= 60) seconds = value; }

    }

    public int totalMinutes()
    {
        return hours * 60 + minutes;
    }

    public (int hours1, int minutes1) tenMinutes()
    {
        long totalMinutes = (long)hours * 60 + minutes - 10;

        hours = (int)(totalMinutes / 60) % 24;
        minutes = (int)(totalMinutes % 60);

        return (hours, minutes);

    }
        
    public void Print()
    {
        Console.WriteLine($"Время: {hours}:{minutes}:{seconds}");
        Console.WriteLine($"Количество полных минут: {totalMinutes()}");
        var result = tenMinutes();
        Console.WriteLine($"Уменьшение времени на 10 минут: {result.hours1}:{result.minutes1}:{seconds}");


    }
}
