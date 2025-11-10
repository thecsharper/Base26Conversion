using System.Text;

var tests = new[]
    {
            (1, "A"),
            (26, "Z"),
            (27, "AA"),
            (28, "AB"),
            (701, "ZY"),
            (702, "ZZ"),
            (703, "AAA"),
            (52, "AZ"),
            (1000, "ALL")
        };

foreach (var (n, expected) in tests)
{
    var result = ExcelColumn.ConvertToTitle(n);
    var ok = result == expected;
    
    Console.WriteLine($"{n} → \"{result}\"  {(ok ? "OK" : "FAIL")} (expected \"{expected}\")");
}

public class ExcelColumn
{
    public static string ConvertToTitle(int n)
    {
        var sb = new StringBuilder();

        while (n > 0)
        {
            n--; // make 0-based
            int digit = n % 26;
            sb.Insert(0, (char)('A' + digit));
            n /= 26;
        }

        return sb.ToString();
    }
}