int n = 345;
int a = n / 100;
int b = n / 10 % 10;
int c = n % 10;
int min(int a, int b, int c)
{
    if (a <= b && a <= c)
        return a;
    if (b <= c && b <= a) 
        return b;
    return c;
}
int max(int a, int b, int c)
{
    if (a >= b && a >= c)
        return a;
    if (b >= c && b >= a)
        return b;
    return c;
}
int mid (int a, int b, int c)
{
    return a + b + c - max(a, b, c) - min(a, b, c);
}
int x = max(a, b, c) * 100 + mid(a, b, c) * 10 + min(a, b, c);
Console.WriteLine(x);