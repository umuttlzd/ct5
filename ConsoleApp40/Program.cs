
/*1
 * List<int> reqemler = new List<int>();
reqemler.Add(4);
reqemler.Add(-2);
reqemler.Add(7);
reqemler.Add(0);
Console.Write("Verilmis Listin en boyuk heddi: ");
Console.WriteLine(reqemler.Max());
Console.Write("Verilmis Listin en kicik heddi: ");
Console.WriteLine(reqemler.Min());*/

/*2
 * List<int> reversed = new List<int>();
reversed.Add(7);
reversed.Add(1);
reversed.Add(2);
reversed.Reverse();
foreach(int i in reversed)
{
    Console.WriteLine(i);
}
*/

/*3
 * 3List<int> cutebolunen = new List<int>();
cutebolunen.Add(8);
cutebolunen.Add(1);
cutebolunen.Add(2);
cutebolunen.Add(3);
cutebolunen.Add(4);
cutebolunen.Add(5);
cutebolunen.Add(6);
    Console.WriteLine("Listin ozu:");
foreach (int i in cutebolunen)
{
    Console.WriteLine(i);
}
        Console.WriteLine("Cut ededler:");
foreach (int i in cutebolunen)
{
    if (i % 2 == 0)
    {
        Console.WriteLine(i);
    }
}*/

/*4
 * bool isWorkday=default;
int secim = Convert.ToInt32(Console.ReadLine());

switch (secim)
{
    case 1:
        isWorkday = true;
        Console.WriteLine(Weekday.Monday + "-Is gunudur");
        break;
    case 2:
        isWorkday = true;
        Console.WriteLine(Weekday.Tuesday + "-Is gunudur");
        break;
        case 3:
        isWorkday = true;
        Console.WriteLine(Weekday.Wednesday + "-Is gunudur");
        break;
        case 4:
        isWorkday = true;
        Console.WriteLine(Weekday.Thursday+"-Is gunudur");
        break;
        case 5:
        isWorkday = true;
        Console.WriteLine(Weekday.Friday + "-Is gunudur");
        break;
        case 6:
        isWorkday = false;
        Console.WriteLine(Weekday.Saturday + "-Is gunu deyil");
        break;
        case 7:
        isWorkday = false;
        Console.WriteLine(Weekday.Thursday + "-Is gunu deyil");
        break;

}*/

/*5
 * using ConsoleApp40;
MyStruct myStruct=new MyStruct();
int x = 3;
int y = 4;
Console.WriteLine(myStruct.Length(x, y));*/

/*6
 * using ConsoleApp40;

ConsoleGreeter consoleGreeter = new ConsoleGreeter();
Console.WriteLine(consoleGreeter.Greet("Umut"));*/

/*7
 * List<string> strings = new List<string>();
strings.Add("R");
strings.Add(null);
strings.Add("fsnrbienbr");
foreach (string i in strings)
{
    if(i == null)
    {
        Console.WriteLine($"Listde null tipli deyisen var");
    }
}*/

/*8
 * List<int> reqemler = new List<int> { 1,2,3,4,3,2};
HashSet<int> result = new HashSet<int>();
reqemler.ToHashSet();
foreach (int i in result)
{
    Console.WriteLine(i);
}
*/

/*9
 * 
List<int> ints = new List<int> { 1, 3, 1, 1, 5 };
Console.Write("Lazimi ededi daxil edin:");
int value=Convert.ToInt32(Console.ReadLine());
if (ints.Contains(value)) 
{
    Console.WriteLine("Daxil olunan index");
    for(int i = 0; i < ints.Count; i++)
    {
        if (ints[i] == value)
        {
            Console.WriteLine(i+",");
        }
    }
}
else
{
    Console.WriteLine("Bele sey yoxdu");
}*/

/*10
string input = "saLam DUNYa";
string result = CapitalizeWords(input);
Console.WriteLine(result); 

    static string CapitalizeWords(string text)
{
    text = text.ToLower();
    string[] words = text.Split(' ');

    for (int i = 0; i < words.Length; i++)
    {
        if (words[i].Length > 0)
            words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1);
    }

    return string.Join(" ", words);
}*/

/*11
 * enum OrderStatus { Created, Paid, Shipped, Delivered, Cancelled }
enum OrderAction { Pay, Ship, Deliver, Cancel }

class Program
{
    static void Main()
    {
        if (Advance(OrderStatus.Created, OrderAction.Pay, out var next))
            Console.WriteLine(next);  
        else
            Console.WriteLine("false");

        if (Advance(OrderStatus.Created, OrderAction.Ship, out next))
            Console.WriteLine(next);
        else
            Console.WriteLine("false"); 
    }

    static bool Advance(OrderStatus current, OrderAction action, out OrderStatus next)
    {
        next = current;

        switch (current)
        {
            case OrderStatus.Created:
                if (action == OrderAction.Pay) { next = OrderStatus.Paid; return true; }
                if (action == OrderAction.Cancel) { next = OrderStatus.Cancelled; return true; }
                break;

            case OrderStatus.Paid:
                if (action == OrderAction.Ship) { next = OrderStatus.Shipped; return true; }
                if (action == OrderAction.Cancel) { next = OrderStatus.Cancelled; return true; }
                break;

            case OrderStatus.Shipped:
                if (action == OrderAction.Deliver) { next = OrderStatus.Delivered; return true; }
                break;
        }

        return false; 
    }
}*/

/*12
 * var p1 = new Point2D(1, 1);
var p2 = p1.Move(2, 3);

Console.Write("Ilk movqe:");
Console.WriteLine(p1); 
Console.Write("Sonraki movqe");
Console.WriteLine(p2); 
*/

/*13
 * var shapes = new List<IShape>
        {
            new Circle(2),
            new Circle(3),
            new Rectangle(4, 5)
        };
double totalArea = 0, totalPerimeter = 0;

foreach (var shape in shapes)
{
    totalArea += shape.Area();
    totalPerimeter += shape.Perimeter();
}

Console.WriteLine($"Umumi sahe: {totalArea}");
Console.WriteLine($"Umumi perimetr: {totalPerimeter}");*/

/*15
 *List<Product> products = new List<Product>
        {
            new Product { Name = "Laptop", Price = 1200 },
            new Product { Name = "Phone", Price = 800 },
            new Product { Name = "Tablet", Price = 600 }
        };

Product mostExpensive = null;

foreach (var product in products)
{
    if (mostExpensive == null || product.Price > mostExpensive.Price)
    {
        mostExpensive = product;
    }
}

if (mostExpensive != null)
{
    Console.WriteLine("En bahalı mehsul: " + mostExpensive.Name);
}

*/

/*18
 * List<Student> students = new List<Student>
        {
            new Student { Name = "Ali", Grades = new List<int> { 70, 80, 90 } },
            new Student { Name = "Ayşe", Grades = new List<int> { 50, 60, 55 } },
            new Student { Name = "Mehmet", Grades = new List<int> { 65, 75, 85 } }
        };

foreach (var student in students)
{
   
    double average = 0;
    if (student.Grades.Count > 0)
    {
        double sum = 0;
        foreach (var grade in student.Grades)
        {
            sum += grade;
        }
        average = sum / student.Grades.Count;
    }

    if (average > 60)
    {
        Console.WriteLine($"{student.Name} - Ortalama: {average}");
    }
}*/

/*En axrinci
int cem=0;
int avr = 0;

List<int> haqqHesab = new List<int> {1,3,4,5,6,7,8,11};
foreach (var h in haqqHesab)
{
    cem += h;
    avr=cem / haqqHesab.Count;
}
int max = haqqHesab.Max();
int min = haqqHesab.Min();
 Console.WriteLine($"Ortalama:{avr}");
Console.WriteLine($"Listin max elementi:{max}");
Console.WriteLine($"Listin min elementi:{min}");
*/





