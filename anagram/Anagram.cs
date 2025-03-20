using Microsoft.VisualStudio.TestTools.UnitTesting;

public static class Anagram
{
    public static bool IsAnagram(string word1, string word2)
    {
        throw new NotImplementedException();
    }
}

[TestClass]
public class AnagramTests
{
    [TestMethod]
    public void Test1()
    {
        string word1 = "abc";
        string word2 = "cba";

        Assert.IsTrue(Anagram.IsAnagram(word1, word2));
    }

    [TestMethod]
    public void Test2()
    {
        string word1 = "anagram";
        string word2 = "nagaram";

        Assert.IsTrue(Anagram.IsAnagram(word1, word2));
    }

    [TestMethod]
    public void Test3()
    {
        string word1 = "anagram";
        string word2 = "anagrm";

        Assert.IsFalse(Anagram.IsAnagram(word1, word2));
        Assert.IsFalse(Anagram.IsAnagram(word2, word1));
    }

    [TestMethod]
    public void Test4()
    {
        string word1 = "";
        string word2 = "";

        Assert.IsTrue(Anagram.IsAnagram(word1, word2));
    }

    [TestMethod]
    public void Test5()
    {
        string word1 = "";
        string word2 = "a";

        Assert.IsFalse(Anagram.IsAnagram(word1, word2));
        Assert.IsFalse(Anagram.IsAnagram(word2, word1));
    }

    [TestMethod]
    public void Test6()
    {
        string word1 = "a";
        string word2 = "aa";

        Assert.IsFalse(Anagram.IsAnagram(word1, word2));
        Assert.IsFalse(Anagram.IsAnagram(word2, word1));
    }
}
