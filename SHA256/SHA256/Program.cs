using System.Text;
using ProjetoSha256.Interfaces;
using ProjetoSha256.Servicos;

// =====================================================================
//  PROJETO 2 - ALGORITMO SHA-256 (implementacao do zero)
//  Disciplina: Criptografia - Prof. Escobar
//
//  Estrutura do projeto:
//    Interfaces/ -> IHash (contrato)
//    Servicos/   -> Sha256 (implementacao do algoritmo)
//    Program.cs  -> apenas a demonstracao
// =====================================================================

Console.OutputEncoding = Encoding.UTF8;

IHash hash = new Sha256();   // programa contra a INTERFACE

Console.WriteLine("==============================================");
Console.WriteLine("   PROJETO SHA-256 (implementacao propria)");
Console.WriteLine("==============================================\n");

// ---- Conferencia com vetores de teste oficiais ----
Console.WriteLine(">> Conferencia com vetores de teste conhecidos:");
(string entrada, string esperado)[] testes =
{
    ("",    "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855"),
    ("abc", "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad")
};
foreach (var (entrada, esperado) in testes)
{
    string h = hash.CalcularHex(entrada);
    Console.WriteLine($"   SHA256(\"{entrada}\") = {h}");
    Console.WriteLine($"      esperado        = {esperado}   [{(h == esperado ? "OK" : "FALHOU")}]");
}

// ---- Hash de um texto digitado pelo usuario ----
Console.WriteLine();
Console.Write(">> Digite um texto para gerar o hash SHA-256: ");
string texto = Console.ReadLine() ?? "";

Console.WriteLine($"\n   Texto : \"{texto}\"");
Console.WriteLine($"   Hash  : {hash.CalcularHex(texto)}");

// Efeito avalanche: muda 1 caractere e o hash muda completamente.
string textoMod = texto + ".";
Console.WriteLine($"\n   Mudando o texto para \"{textoMod}\" (efeito avalanche):");
Console.WriteLine($"   Hash  : {hash.CalcularHex(textoMod)}");

Console.WriteLine("\nPressione ENTER para sair.");
Console.ReadLine();
