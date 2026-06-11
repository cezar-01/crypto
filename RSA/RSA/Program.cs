using System.Numerics;
using System.Text;
using ProjetoRsa.Interfaces;
using ProjetoRsa.Modelos;
using ProjetoRsa.Servicos;

// =====================================================================
//  PROJETO 1 - ALGORITMO RSA (criptografia assimetrica)
//  Disciplina: Criptografia - Prof. Escobar
//
//  Estrutura do projeto:
//    Modelos/    -> ChavePublica, ChavePrivada (dados)
//    Interfaces/ -> IRsaServico (contrato)
//    Servicos/   -> RsaServico (implementacao) + MatematicaModular
//    Program.cs  -> apenas a demonstracao (esta classe)
// =====================================================================

Console.OutputEncoding = Encoding.UTF8;

IRsaServico rsa = new RsaServico();   // programa contra a INTERFACE, nao a classe

Console.WriteLine("==============================================");
Console.WriteLine("   PROJETO RSA - Criptografia Assimetrica");
Console.WriteLine("==============================================\n");

// ---- 1) Exemplo EXATO da aula ----
Console.WriteLine(">> Exemplo da aula (p = 11, q = 17):");
BigInteger p = 11, q = 17;
BigInteger n = p * q;                 // 187
BigInteger phi = (p - 1) * (q - 1);   // 160
BigInteger e = 7;
BigInteger d = MatematicaModular.InversoModular(e, phi);   // 23
Console.WriteLine($"   n   = p*q          = {n}");
Console.WriteLine($"   phi = (p-1)*(q-1)  = {phi}");
Console.WriteLine($"   e (publico)        = {e}");
Console.WriteLine($"   d (privado)        = {d}");

BigInteger M = 88;
BigInteger C = BigInteger.ModPow(M, e, n);
BigInteger volta = BigInteger.ModPow(C, d, n);
Console.WriteLine($"   M = {M}  ->  C = M^e mod n = {C}  ->  C^d mod n = {volta}\n");

// ---- 2) Geracao real de chaves (via servico) ----
Console.WriteLine(">> Gerando par de chaves RSA de 2048 bits (aguarde)...");
var (pub, priv) = rsa.GerarChaves(2048);
Console.WriteLine($"   Chave publica  (n tem {pub.N.GetBitLength()} bits, e = {pub.E})");
Console.WriteLine($"   Chave privada  (d secreto, guardado em memoria)\n");

// ---- 3) Cifrar/decifrar mensagem do usuario ----
Console.Write(">> Digite uma mensagem para cifrar com RSA: ");
string texto = Console.ReadLine() ?? "Mensagem secreta";
if (texto.Length == 0) texto = "Mensagem secreta";

byte[] bytes = Encoding.UTF8.GetBytes(texto);
BigInteger msg = new BigInteger(bytes, isUnsigned: true, isBigEndian: true);

if (msg >= pub.N)
{
    Console.WriteLine("   (Mensagem grande demais para uma chave deste tamanho - use um texto menor.)");
}
else
{
    BigInteger cifrado = rsa.Cifrar(msg, pub);
    BigInteger decifrado = rsa.Decifrar(cifrado, priv);
    byte[] saida = decifrado.ToByteArray(isUnsigned: true, isBigEndian: true);

    Console.WriteLine($"\n   Texto original : {texto}");
    Console.WriteLine($"   Cifrado (num)  : {cifrado.ToString()[..Math.Min(60, cifrado.ToString().Length)]}...");
    Console.WriteLine($"   Decifrado      : {Encoding.UTF8.GetString(saida)}");
    Console.WriteLine($"   Conferiu?      : {(Encoding.UTF8.GetString(saida) == texto ? "SIM" : "NAO")}");
}

Console.WriteLine("\nPressione ENTER para sair.");
Console.ReadLine();
