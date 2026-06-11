using System.Numerics;
using System.Text;
using ProjetoChatRsa.Interfaces;
using ProjetoChatRsa.Modelos;

namespace ProjetoChatRsa.Servicos;

// Implementacao do RSA com cifragem de texto em blocos (cumpre IRsaServico).
public sealed class RsaServico : IRsaServico
{
    // Cada bloco recebe um marcador 0x01 na frente para nao perder
    // bytes 0x00 do inicio ao converter para BigInteger.
    private const int TamBloco = 180; // bytes uteis por bloco (cabe em 2048 bits)

    public (ChavePublica pub, ChavePrivada priv) GerarChaves(int bits = 2048)
    {
        BigInteger e = 65537;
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

    public List<BigInteger> CifrarTexto(string texto, ChavePublica pub)
    {
        byte[] dados = Encoding.UTF8.GetBytes(texto);
        var blocos = new List<BigInteger>();
        for (int i = 0; i < dados.Length; i += TamBloco)
        {
            int tam = Math.Min(TamBloco, dados.Length - i);
            byte[] pedaco = new byte[tam + 1];
            pedaco[0] = 0x01;                       // marcador
            Array.Copy(dados, i, pedaco, 1, tam);
            BigInteger m = new BigInteger(pedaco, isUnsigned: true, isBigEndian: true);
            blocos.Add(BigInteger.ModPow(m, pub.E, pub.N));   // C = M^e mod n
        }
        return blocos;
    }

    public string DecifrarTexto(List<BigInteger> blocos, ChavePrivada priv)
    {
        var saida = new List<byte>();
        foreach (var c in blocos)
        {
            BigInteger m = BigInteger.ModPow(c, priv.D, priv.N);   // M = C^d mod n
            byte[] pedaco = m.ToByteArray(isUnsigned: true, isBigEndian: true);
            saida.AddRange(pedaco.Skip(1));         // pula o marcador 0x01
        }
        return Encoding.UTF8.GetString(saida.ToArray());
    }
}
