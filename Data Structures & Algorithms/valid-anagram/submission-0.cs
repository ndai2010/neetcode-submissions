public class Solution
{
    public bool IsAnagram(string s, string t)
    {
        var s = s.ToCharArray();
        var t = t.ToCharArray();

        return s.OrderBy(c => c).SequenceEqual(t.OrderBy(c => c));
    }
}
