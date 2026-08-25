int n = 112111;
int x = n % 10;
n /= 10;
bool flag = true;
while (n > 0)
{
    if (n % 10 != x)
    {
        flag = false;
        break;
    }
    n /= 10;
}
if (flag)
    Console.WriteLine("butun reqemler eynidir");
else 
    Console.WriteLine("ferqli reqemler var");