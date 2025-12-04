using System.Runtime.InteropServices;

Console.WriteLine("Введіть номер дня тижня");
var day = Console.ReadLine();
if (day == "1")
{
    Console.WriteLine("Понеділок");
}
else if (day == "2")
{
    Console.WriteLine("Вівторок");
}
else if (day == "3")
{
    Console.WriteLine("Середа");
}
else if (day == "4")
{
    Console.WriteLine("Четверг");
}
else if (day == "5")
{
    Console.WriteLine("П'ятница");
}
else if (day == "6")
{
    Console.WriteLine("Суббота");
}
else if (day == "7")
{
    Console.WriteLine("Неділя");
}
