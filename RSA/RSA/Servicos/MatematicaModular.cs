using System.Numerics;
using System.Security.Cryptography;

namespace ProjetoRsa.Servicos;

// Funcoes matematicas usadas pelo RSA:
// inverso modular, geracao de primos grandes e teste de primalidade.
public static class MatematicaModular
{
    // Inverso modular (Euclides estendido): acha d tal que d*e = 1 (mod m).
    public static BigInteger InversoModular(BigInteger a, BigInteger m)
    {
        BigInteger m0 = m, x0 = 0, x1 = 1;
        if (m == 1) return 0;
        while (a > 1)
        {
            BigInteger q = a / m;
            (a, m) = (m, a % m);
            (x0, x1) = (x1 - q * x0, x0);
        }
        return x1 < 0 ? x1 + m0 : x1;
    }

    // Gera um numero primo aleatorio com a quantidade de bits informada.
    public static BigInteger GerarPrimo(int bits)
    {
        while (true)
        {
            BigInteger candidato = GerarImparAleatorio(bits);
            if (EhPrimo(candidato, 40)) return candidato;
        }
    }

    private static BigInteger GerarImparAleatorio(int bits)
    {
        byte[] buffer = RandomNumberGenerator.GetBytes(bits / 8);
        buffer[^1] &= 0x7F;   // garante positivo
        buffer[^1] |= 0x40;   // garante o tamanho em bits
        buffer[0] |= 0x01;    // garante impar
        return new BigInteger(buffer, isUnsigned: true);
    }

    // Teste de primalidade de Miller-Rabin (probabilistico).
    public static bool EhPrimo(BigInteger n, int rodadas)
    {
        if (n < 2) return false;
        foreach (int pequeno in new[] { 2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37 })
        {
            if (n == pequeno) return true;
            if (n % pequeno == 0) return false;
        }

        BigInteger d = n - 1;
        int r = 0;
        while (d % 2 == 0) { d /= 2; r++; }

        for (int i = 0; i < rodadas; i++)
        {
            BigInteger a = Aleatorio(2, n - 2);
            BigInteger x = BigInteger.ModPow(a, d, n);
            if (x == 1 || x == n - 1) continue;

            bool passou = false;
            for (int j = 0; j < r - 1; j++)
            {
                x = BigInteger.ModPow(x, 2, n);
                if (x == n - 1) { passou = true; break; }
            }
            if (!passou) return false;
        }
        return true;
    }

    private static BigInteger Aleatorio(BigInteger min, BigInteger max)
    {
        BigInteger intervalo = max - min;
        int bytes = intervalo.GetByteCount() + 1;
        BigInteger r;
        do
        {
            byte[] buffer = RandomNumberGenerator.GetBytes(bytes);
            buffer[^1] &= 0x7F;
            r = new BigInteger(buffer, isUnsigned: true) % (intervalo + 1);
        } while (r < 0);
        return min + r;
    }
}
