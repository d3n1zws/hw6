int n = 1239567;
int x = 10;
bool flag = true;
while (n > 0)
{
    if (n % 10 < x)
        x = n % 10;
    else
    {
        flag = false;
        break;
    }
    n /= 10;
}
if (flag)
    Console.WriteLine("artan siradadir");
else
    Console.WriteLine("artan sirada deyil");