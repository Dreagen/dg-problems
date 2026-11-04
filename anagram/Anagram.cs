using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Anagram;

public static class Anagram
{
    /**
     * Words only contain lower case letters
     */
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
        const string word1 = "agz";
        const string word2 = "zga";

        Assert.IsTrue(Anagram.IsAnagram(word1, word2));
    }

    [TestMethod]
    public void Test2()
    {
        const string word1 = "anagram";
        const string word2 = "nagaram";

        Assert.IsTrue(Anagram.IsAnagram(word1, word2));
    }

    [TestMethod]
    public void Test3()
    {
        const string word1 = "anagram";
        const string word2 = "anagrm";

        Assert.IsFalse(Anagram.IsAnagram(word1, word2));
        Assert.IsFalse(Anagram.IsAnagram(word2, word1));
    }

    [TestMethod]
    public void Test4()
    {
        const string word1 = "";
        const string word2 = "";

        Assert.IsTrue(Anagram.IsAnagram(word1, word2));
    }

    [TestMethod]
    public void Test5()
    {
        const string word1 = "";
        const string word2 = "a";

        Assert.IsFalse(Anagram.IsAnagram(word1, word2));
        Assert.IsFalse(Anagram.IsAnagram(word2, word1));
    }

    [TestMethod]
    public void Test6()
    {
        const string word1 = "a";
        const string word2 = "aa";

        Assert.IsFalse(Anagram.IsAnagram(word1, word2));
        Assert.IsFalse(Anagram.IsAnagram(word2, word1));
    }

    [TestMethod]
    public void Test7()
    {
        const string word1 = "aab";
        const string word2 = "abb";

        Assert.IsFalse(Anagram.IsAnagram(word1, word2));
        Assert.IsFalse(Anagram.IsAnagram(word2, word1));
    }
}
