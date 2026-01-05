
public class Solution
{
    public int MyAtoi(string s)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            return 0;
        }
        s = s.Trim();
        bool is_neg = s[0] == '-';
        bool is_pos = s[0] == '+';

        if (is_neg || is_pos)
        {
            s = s[1..];
        }
        int len = s.Length;
        if (len == 0)
            return 0;

        StringBuilder sb = new(len);
        for (int i = 0; i < len; i++)
        {
            char c = s[i];
            if (!char.IsDigit(c))
            {
                break;
            }

            sb.Append(c);
        }
        string sbToString = sb.ToString();

        if (sbToString.Length == 0)
            return 0;

        BigInteger ds = BigInteger.Parse(sbToString);
        ds = is_neg ? ds * -1 : ds;

        return ds < int.MinValue ? int.MinValue
            : ds > int.MaxValue ? int.MaxValue
            : (int)ds;
    }
}
