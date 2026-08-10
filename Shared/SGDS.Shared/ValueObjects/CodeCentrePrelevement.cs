
namespace SGDS.Shared.ValueObjects;

using System;
using System.Collections.Generic;
using System.Linq;

public sealed record CodeCentrePrelevement
{
    public string Valeur { get; init; } = string.Empty;

    // Constructeur sans paramètre requis par EF Core & System.Text.Json (Blazor/API)
    private CodeCentrePrelevement() { }

    private CodeCentrePrelevement(string valeur)
    {
        Valeur = valeur;
    }

    public static CodeCentrePrelevement Creer(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Le code du centre de transfusion ne peut pas être vide.");

        return new CodeCentrePrelevement(code.Trim().ToUpper());
    }

    public override string ToString() => Valeur;
}