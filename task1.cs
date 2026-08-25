int[] arr = { 1, -2, 3, 4, -5};
MakePositive(ref arr);
foreach (int x in arr)
{
    Console.WriteLine(x);
}
void MakePositive(ref int[] array)
{
    for (int i = 0; i < array.Length; i++)
    {
        if (array[i] < 0)
            array[i] = -1 * array[i];
    }
}