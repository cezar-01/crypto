using System.Numerics;

namespace ProjetoRsa.Modelos;

// Chave PUBLICA do RSA: pode ser divulgada. Serve para cifrar e verificar.
//   N = modulo (p*q)     E = expoente publico
public readonly record struct ChavePublica(BigInteger N, BigInteger E);
