using System.Numerics;
using ProjetoRsa.Interfaces;
using ProjetoRsa.Modelos;

namespace ProjetoRsa.Servicos;

// Implementacao do RSA (cumpre o contrato IRsaServico).
public sealed class RsaServico : IRsaServico
{
    public (ChavePublica pub, ChavePrivada priv) GerarChaves(int bits = 2048)
    {
        BigInteger e = 65537;   // expoente publico padrao
        BigInteger p, q, n, phi;

        do
        {
            p = MatematicaModular.GerarPrimo(bits / 2);
            q = MatematicaModular.GerarPrimo(bits / 2);
            n = p * q;
            phi = (p - 1) * (q - 1);
        }
        while (p == q || BigInteger.GreatestCommonDivisor(e, phi) != 1);

        BigInteger d = MatematicaModular.InversoModular(e, phi);
        return (new ChavePublica(n, e), new ChavePrivada(n, d));
    }

    public BigInteger Cifrar(BigInteger mensagem, ChavePublica pub) =>
        BigInteger.ModPow(mensagem, pub.E, pub.N);

    public BigInteger Decifrar(BigInteger cifrado, ChavePrivada priv) =>
        BigInteger.ModPow(cifrado, priv.D, priv.N);
}
