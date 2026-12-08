public class Solution {
    public int LengthOfLastWord(string s) {
        s=s.Trim();
        string[] words=s.Split(' ');
         string lastWord=words[words.Length-1];
         return lastWord.Length;
    }
}