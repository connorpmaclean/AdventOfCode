internal class Program
{
    private static string I1 = "11-22,95-115,998-1012,1188511880-1188511890,222220-222224,\r\n1698522-1698528,446443-446449,38593856-38593862,565653-565659,\r\n824824821-824824827,2121212118-2121212124";
    private static string Temp = "998-1012,1188511880-1188511890,222220-222224,\r\n1698522-1698528,446443-446449,38593856-38593862,565653-565659,\r\n824824821-824824827,2121212118-2121212124";

    private static string Input = "9226466333-9226692707,55432-96230,4151-6365,686836-836582,519296-634281,355894-471980,971626-1037744,25107-44804,15139904-15163735,155452-255998,2093-4136,829776608-829880425,4444385616-4444502989,2208288-2231858,261-399,66-119,91876508-91956018,2828255673-2828317078,312330-341840,6464-10967,5489467-5621638,1-18,426-834,3434321102-3434378477,4865070-4972019,54475091-54592515,147-257,48664376-48836792,45-61,1183-1877,24-43";

    // 32144204012 too low
    private static void Main(string[] args)
    {
        string[] ranges = Input.Split(",");
        long result = 0;
        foreach (string range in ranges)
        {
            var comps = range.Split('-');
            string lowStr = comps[0];
            string highStr = comps[1];

            long low = long.Parse(lowStr);
            long high = long.Parse(highStr);
            for (int i = lowStr.Length; i <= highStr.Length; i++)
            {
                if (i % 2 != 0)
                {
                    continue;
                }

                long start;
                if (i == lowStr.Length)
                {
                    start = long.Parse(lowStr.Take(i / 2).ToArray());
                }
                else
                {
                    string startStr = "1" + new string(Enumerable.Repeat('0', i / 2 - 1).ToArray());
                    start = long.Parse(startStr);
                }

                long end;
                if (i == highStr.Length)
                {
                    end = long.Parse(highStr.Skip(i / 2).ToArray());
                }
                else
                {
                    end = long.Parse(Enumerable.Repeat('9', i / 2).ToArray());
                }

                for (long j = start; j <= end; j++)
                {
                    var invalid = long.Parse(j.ToString() + j.ToString());
                    if (invalid >= low && invalid <= high)
                    {
                        result += invalid;
                        Console.WriteLine(invalid);
                    }
                }
            }
        }

        Console.WriteLine(result);
    }
}