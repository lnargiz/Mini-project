using ShopApp.Core.Extensions;

namespace ShopApp.Core.Comparers;

// Azərbaycan əlifbası ilə A–Z sıralama. Kompüterin dil ayarlarından asılı deyil.
public sealed class AzerbaijaniComparer : IComparer<string>
{
    public static readonly AzerbaijaniComparer Instance = new();

    // w əlifbada yoxdur, v-dən sonra qoyulub
    private const string Alphabet = "abcçdeəfgğhxıijkqlmnoöprsştuüvwyz";

    private AzerbaijaniComparer()
    {
    }

    public int Compare(string? x, string? y)
    {
        if (ReferenceEquals(x, y))
        {
            return 0;
        }

        if (x is null)
        {
            return -1;
        }

        if (y is null)
        {
            return 1;
        }

        var a = x.ToAzLower();
        var b = y.ToAzLower();
        var length = Math.Min(a.Length, b.Length);

        for (var i = 0; i < length; i++)
        {
            var diff = GetRank(a[i]).CompareTo(GetRank(b[i]));

            if (diff != 0)
            {
                return diff;
            }
        }

        var lengthDiff = a.Length.CompareTo(b.Length);
        return lengthDiff != 0 ? lengthDiff : string.CompareOrdinal(x, y);
    }

    // Rəqəm, boşluq və simvollar hərflərdən əvvəl, əlifbadan kənar hərflər sonda gəlir
    private static int GetRank(char ch)
    {
        var index = Alphabet.IndexOf(ch);

        if (index >= 0)
        {
            return 100_000 + index;
        }

        if (char.IsLetter(ch))
        {
            return 200_000 + ch;
        }

        return ch;
    }
}