using System.Numerics;
using ProjetoChatRsa.Modelos;

namespace ProjetoChatRsa.Interfaces;

// Contrato do servico RSA usado pelo chat.
public interface IRsaServico
{
    // Gera um par de chaves (publica e privada).
    (ChavePublica pub, ChavePrivada priv) GerarChaves(int bits = 2048);

    // Cifra um texto inteiro (em blocos) com a chave publica do destinatario.
    List<BigInteger> CifrarTexto(string texto, ChavePublica pub);

    // Decifra os blocos com a chave privada e devolve o texto original.
    string DecifrarTexto(List<BigInteger> blocos, ChavePrivada priv);
}
