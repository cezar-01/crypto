using System.Numerics;
using System.Text;
using ProjetoChatRsa.Interfaces;
using ProjetoChatRsa.Modelos;
using ProjetoChatRsa.Servicos;

// =====================================================================
//  PROJETO 4 - CHAT COM RSA (mensagens criptografadas)
//  Disciplina: Criptografia - Prof. Escobar
//
//  Estrutura do projeto:
//    Modelos/    -> ChavePublica, ChavePrivada, Usuario
//    Interfaces/ -> IRsaServico (contrato)
//    Servicos/   -> RsaServico (implementacao) + MatematicaModular
//    Program.cs  -> apenas o chat (esta classe)
// =====================================================================

Console.OutputEncoding = Encoding.UTF8;

IRsaServico rsa = new RsaServico();   // programa contra a INTERFACE

Console.WriteLine("==================================================");
Console.WriteLine("   CHAT CRIPTOGRAFADO COM RSA");
Console.WriteLine("==================================================\n");

Console.WriteLine("Gerando as chaves RSA de Alice e Bob (2048 bits)...");
var alice = new Usuario("Alice", rsa);
var bob = new Usuario("Bob", rsa);
Console.WriteLine("Chaves geradas! Cada um tem sua chave publica e privada.\n");

Console.WriteLine("Como funciona:");
Console.WriteLine(" - Voce digita a mensagem.");
Console.WriteLine(" - Ela e cifrada com a chave PUBLICA de quem recebe.");
Console.WriteLine(" - O que 'viaja pela rede' aparece como numeros cifrados.");
Console.WriteLine(" - So o destinatario decifra com a chave PRIVADA dele.");
Console.WriteLine(" - Digite 'sair' para encerrar.\n");

Usuario remetente = alice, destinatario = bob;

while (true)
{
    Console.Write($"[{remetente.Nome} -> {destinatario.Nome}] mensagem: ");
    string? texto = Console.ReadLine();
    if (texto is null || texto.Trim().ToLower() == "sair") break;

    // 1) Remetente cifra com a chave PUBLICA do destinatario.
    List<BigInteger> cifrado = rsa.CifrarTexto(texto, destinatario.Publica);

    // 2) Mostra o que realmente trafega no canal (numeros).
    string naRede = string.Join(" ", cifrado.Select(b => b.ToString()[..Math.Min(12, b.ToString().Length)] + "..."));
    Console.WriteLine($"   (na rede trafega: {naRede})");

    // 3) Destinatario decifra com a PROPRIA chave privada.
    string lido = rsa.DecifrarTexto(cifrado, destinatario.Privada);
    Console.WriteLine($"   {destinatario.Nome} leu: \"{lido}\"\n");

    // Inverte os papeis para a proxima mensagem (conversa de ida e volta).
    (remetente, destinatario) = (destinatario, remetente);
}

Console.WriteLine("\nChat encerrado.");
