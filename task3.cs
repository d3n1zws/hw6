int n = 234567;
Console.WriteLine(SumOfPrimes(n));
bool IsPrime(int n)
{
    for (int i = 2; i * i <= n; i++)
    {
        if (n % i == 0)
            return false;
    }
    return true;
}
int SumOfPrimes(int n)
{
    int sum = 0;
    while (n > 0)
    {
        if (IsPrime(n % 10))
            sum += n % 10;
        n /= 10;
    }
    return sum;
}