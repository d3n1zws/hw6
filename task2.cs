string s = "salamm";
Console.WriteLine(SymbolInTheMiddle(s));
string SymbolInTheMiddle(string s)
{
    string ss = "" + s[s.Length / 2];
    if (s.Length % 2 == 0)
        ss = s[s.Length / 2 - 1] + ss;
    return ss;
}