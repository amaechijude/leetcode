
Solution sol = new ();

Console.WriteLine(sol.LengthOfLongestSubstring("abbfcddds"));


public class Solution {
    public int LengthOfLongestSubstring(string s) {
        
    if (s.Length == 0)
    {
        return 0;
    }

    List<char> seen = new(s.Length);
    int max = 1;
    foreach (char c in s)
    {
        if (seen.Contains(c))
        {
            int t = seen.Count;
            max = t > max ? t : max;

            // get index
            int index = seen.IndexOf(c);
            // slice
            int len = seen.Count - index - 1;
            seen = seen.Slice(index + 1, len);
            seen.Add(c);
        }
        else
        {
            seen.Add(c);
            int t = seen.Count;
            max = t > max ? t : max;
        }
    }
    return max;
    }
}