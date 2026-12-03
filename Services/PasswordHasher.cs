using System.Security.Cryptography;

namespace BarberiaApp.Services;

/// <summary>Cifra contraseñas con PBKDF2 + sal aleatoria. Nunca se guarda la contraseña real.</summary>
public static class PasswordHasher
{
    private const int Iteraciones = 100_000;

    public static string Hash(string clave)
    {
        var sal = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(clave, sal, Iteraciones, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(sal) + "." + Convert.ToBase64String(hash);
    }

    public static bool Verificar(string clave, string guardado)
    {
        var partes = guardado.Split('.');
        if (partes.Length != 2) return false;
        try
        {
            var sal = Convert.FromBase64String(partes[0]);
            var esperado = Convert.FromBase64String(partes[1]);
            var calculado = Rfc2898DeriveBytes.Pbkdf2(clave, sal, Iteraciones, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(calculado, esperado);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
