int a = 3;
int b = 4;
int c = 5;
if (a * a == b * b + c * c || b * b == a * a + c * c || c * c == b * b + a * a)
    Console.WriteLine("duzbucaqli");
else if (a == b && a == c)
    Console.WriteLine("beraberterefli");
else if (a == b || a == c || b == c)
    Console.WriteLine("beraberyanli");
else
    Console.WriteLine("muxtelif terefli");
