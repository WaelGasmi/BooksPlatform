using System.ComponentModel.DataAnnotations;

namespace MediaLib.Shared.Validation;

/// <summary>Valide un ISBN-10 ou ISBN-13, avec ou sans tirets/espaces.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class IsbnAttribute : ValidationAttribute
{
    public IsbnAttribute() : base("L'ISBN doit être un ISBN-10 ou ISBN-13 valide.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is null) return true;
        if (value is not string texte) return false;

        var isbn = new string(texte.Where(c => !char.IsWhiteSpace(c) && c != '-').ToArray()).ToUpperInvariant();
        return isbn.Length switch
        {
            10 => EstIsbn10Valide(isbn),
            13 => EstIsbn13Valide(isbn),
            _ => false
        };
    }

    private static bool EstIsbn10Valide(string isbn)
    {
        var somme = 0;
        for (var i = 0; i < 10; i++)
        {
            var c = isbn[i];
            int valeur;
            if (i == 9 && c == 'X') valeur = 10;
            else if (char.IsDigit(c)) valeur = c - '0';
            else return false;

            somme += (10 - i) * valeur;
        }

        return somme % 11 == 0;
    }

    private static bool EstIsbn13Valide(string isbn)
    {
        if (!isbn.All(char.IsDigit)) return false;

        var somme = 0;
        for (var i = 0; i < 13; i++)
        {
            var chiffre = isbn[i] - '0';
            somme += i % 2 == 0 ? chiffre : chiffre * 3;
        }

        return somme % 10 == 0;
    }
}
