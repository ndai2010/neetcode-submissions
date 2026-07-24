public class Solution {
    public bool IsAnagram(string s, string t) {
        var _s = s.ToCharArray();
        var _t = t.ToCharArray();

        return _s.OrderBy(c => c).SequenceEqual(_t.OrderBy(c => c));
    }
}
