using System.Numerics;

namespace ProjetoRsa.Modelos;

// Chave PRIVADA do RSA: secreta. Serve para decifrar e assinar.
//   N = modulo (p*q)     D = expoente privado
public readonly record struct ChavePrivada(BigInteger N, BigInteger D);
