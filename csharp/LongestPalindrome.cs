
public class Solution1 {
    public string LongestPalindrome(string s) {
        int size = s.Length;

        if (size == 0) return "";

        int max = 1;
        int start = 0;

        for (int i=0; i < size; i++)
        {
            for (int j=i; j < size; j++)
            {
                int m = j - i + 1;
                if (IsPal(s, i, j) && m > max)
                {
                    start = i;
                    max = m;
                }
            }
        }

        int end = start + max;
        return s[start..end];
    }

    private bool IsPal(string word, int low, int high)
    {
        while(low < high)
        {
            if (word[low] != word[high])
                return false;
            low += 1;
            high -= 1;
        }

        return true;
    }
}