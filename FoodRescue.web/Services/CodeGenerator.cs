using System.Security.Cryptography;

namespace FoodRescue.web.Services;

public static class CodeGenerator
{
    // No I, O, 0 or 1, so a code read aloud or typed at the counter is never ambiguous.
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static string New(int length = 6)
    {
        var chars = new char[length];
        for (var i = 0; i < length; i++)
        {
            chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        }
        return new string(chars);
    }
}