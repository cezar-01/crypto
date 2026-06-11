using System.Numerics;

namespace ProjetoChatRsa.Modelos;

// Chave PUBLICA: usada para cifrar mensagens enviadas ao dono dela.
public readonly record struct ChavePublica(BigInteger N, BigInteger E);
