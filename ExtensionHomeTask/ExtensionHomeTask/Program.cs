using ExtensionHomeTask;

int a = 15;
string s = "hello123";

Console.WriteLine(a.IsOdd());
Console.WriteLine(a.IsEven());
Console.WriteLine(s.HasDigit());
Console.WriteLine(s.CheckPassword());
Console.WriteLine(s.Capitalize());
string text = "Hello World";

Console.WriteLine(text.CustomSubstring());          // Hello World
Console.WriteLine(text.CustomSubstring(6));         // World
Console.WriteLine(text.CustomSubstring(0, 5));      // Hello
Console.WriteLine(text.CustomSubstring(3, 2));      // lo
Console.WriteLine(s.CustomContains("hello"));
