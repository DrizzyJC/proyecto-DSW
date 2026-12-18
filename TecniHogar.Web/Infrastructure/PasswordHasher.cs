using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace TecniHogar.Web.Infrastructure;

public static class PasswordHasher
{
    private const int Iteraciones = 210_000;
    private const int TamanoHash = 64;
    private const int TamanoSal = 32;
    private static readonly Regex Politica = new(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,100}$", RegexOptions.Compiled);

    public const string MensajePolitica = "La contraseña debe tener al menos 8 caracteres, con mayúscula, minúscula y número.";
    public const string ExpresionPolitica = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,100}$";

    public static (byte[] Hash, byte[] Sal) Generar(string clave)
    {
        var sal = RandomNumberGenerator.GetBytes(TamanoSal);
        return (Derivar(clave, sal), sal);
    }

    public static bool Verificar(string clave, byte[] hash, byte[] sal) =>
        CryptographicOperations.FixedTimeEquals(Derivar(clave, sal), hash);

    public static bool CumplePolitica(string? clave) => !string.IsNullOrEmpty(clave) && Politica.IsMatch(clave);

    public static string GenerarTemporal()
    {
        const string mayusculas = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string minusculas = "abcdefghijkmnpqrstuvwxyz";
        const string digitos = "23456789";
        var todos = mayusculas + minusculas + digitos;
        var caracteres = new List<char>
        {
            mayusculas[RandomNumberGenerator.GetInt32(mayusculas.Length)],
            minusculas[RandomNumberGenerator.GetInt32(minusculas.Length)],
            digitos[RandomNumberGenerator.GetInt32(digitos.Length)]
        };
        while (caracteres.Count < 10) caracteres.Add(todos[RandomNumberGenerator.GetInt32(todos.Length)]);
        return new string(caracteres.OrderBy(_ => RandomNumberGenerator.GetInt32(int.MaxValue)).ToArray());
    }

    private static byte[] Derivar(string clave, byte[] sal) =>
        Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(clave), sal, Iteraciones, HashAlgorithmName.SHA512, TamanoHash);
}
