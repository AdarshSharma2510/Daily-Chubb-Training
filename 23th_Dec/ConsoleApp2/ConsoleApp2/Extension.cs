using System;

public static class StringExtensions
{
    public static int WordCount(this string str)
    {
        if (string.IsNullOrWhiteSpace(str))
            return 0;

        return str.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    public static string ReverseText(this string str)
    {
        if (string.IsNullOrEmpty(str))
            return str;

        char[] chars = str.ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }

    public static bool IsPalindrome(this string str)
    {
        if (string.IsNullOrEmpty(str))
            return false;

        string cleaned = str.RemoveSpaces();
        string reversed = cleaned.ReverseText();
        return string.Equals(cleaned, reversed, StringComparison.OrdinalIgnoreCase);
    }

    public static string RemoveSpaces(this string str)
    {
        if (string.IsNullOrEmpty(str))
            return str;

        return str.Replace(" ", "");
    }
}

public class Program
{
    public static void Main()
    {
        string text = "Welcome to C Sharp";
        string word = "madam";

        Console.WriteLine($"Testing with: \"{text}\"");
        Console.WriteLine($"WordCount: {text.WordCount()}");
        Console.WriteLine($"ReverseText: {text.ReverseText()}");
        Console.WriteLine($"IsPalindrome: {text.IsPalindrome()}");
        Console.WriteLine($"RemoveSpaces: {text.RemoveSpaces()}");

        Console.WriteLine($"\nTesting with: \"{word}\"");
        Console.WriteLine($"WordCount: {word.WordCount()}");
        Console.WriteLine($"ReverseText: {word.ReverseText()}");
        Console.WriteLine($"IsPalindrome: {word.IsPalindrome()}");
        Console.WriteLine($"RemoveSpaces: {word.RemoveSpaces()}");
    }
}