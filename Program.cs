Container<string> c1 = new();

c1.Add("A");
c1.Add("B");
c1.Add("C");
c1.Add("D");
c1.Add("E");
c1.Add("F");
c1.Add("G");

var items = c1.Get();

items.Add("H");
var items2 = c1.Get();

foreach (var item in items)
{
    Console.WriteLine(item);
}

Console.WriteLine("Items2:------------------------------------------");
foreach (var item in items2)
{
    Console.WriteLine(item);
}