using System.Numerics;
using ProjetoRsa.Modelos;

namespace ProjetoRsa.Interfaces;

// Contrato (interface) de um servico de criptografia RSA.
// Define O QUE o servico faz, sem dizer COMO. A implementacao fica em Servicos/.
public interface IRsaServico
{
    // Gera um par de chaves (publica e privada) com o tamanho em bits informado.
    (ChavePublica pub, ChavePrivada priv) GerarChaves(int bits = 2048);

    // Cifra um numero com a chave publica:  C = M^e mod n
    BigInteger Cifrar(BigInteger mensagem, ChavePublica pub);

    // Decifra um numero com a chave privada: M = C^d mod n
    BigInteger Decifrar(BigInteger cifrado, ChavePrivada priv);
}
