using System.Numerics;

namespace ProjetoChatRsa.Modelos;

// Chave PRIVADA: secreta. So o dono decifra as mensagens recebidas.
public readonly record struct ChavePrivada(BigInteger N, BigInteger D);
