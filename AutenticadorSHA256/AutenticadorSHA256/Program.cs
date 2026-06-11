using System.Text;
using ProjetoAutenticadorSha256.Interfaces;
using ProjetoAutenticadorSha256.Servicos;

// =====================================================================
//  PROJETO 3 - AUTENTICADOR DE ARQUIVOS COM SHA-256
//  Disciplina: Criptografia - Prof. Escobar
//
//  Estrutura do projeto:
//    Interfaces/ -> IHash, IAutenticador (contratos)
//    Servicos/   -> Sha256 (algoritmo) + AutenticadorArquivos (usa o IHash)
//    Program.cs  -> apenas o menu/demonstracao
// =====================================================================

Console.OutputEncoding = Encoding.UTF8;

// Monta as dependencias: o autenticador recebe o algoritmo de hash.
IHash hash = new Sha256();
IAutenticador autenticador = new AutenticadorArquivos(hash);

Console.WriteLine("===================================================");
Console.WriteLine("   AUTENTICADOR DE ARQUIVOS - SHA-256");
Console.WriteLine("===================================================");

// Cria um arquivo de exemplo ao lado do programa (para testar na hora).
string exemplo = Path.Combine(AppContext.BaseDirectory, "documento_exemplo.txt");
if (!File.Exists(exemplo))
    File.WriteAllText(exemplo, "Contrato oficial - Bar do Indio Solutions\nVersao 1.0");
Console.WriteLine($"\n(Arquivo de exemplo disponivel em:\n {exemplo})");

while (true)
{
    Console.WriteLine("\n---------------------------------------------------");
    Console.WriteLine("  1) Gerar o hash de um arquivo");
    Console.WriteLine("  2) Validar um arquivo (arquivo + hash original)");
    Console.WriteLine("  3) Demonstracao automatica (gera, valida e adultera)");
    Console.WriteLine("  0) Sair");
    Console.Write("  Opcao: ");
    string? op = Console.ReadLine();

    switch (op?.Trim())
    {
        case "1": GerarHash(autenticador); break;
        case "2": ValidarArquivo(autenticador); break;
        case "3": Demonstracao(autenticador, exemplo); break;
        case "0": case null: return;
        default: Console.WriteLine("  Opcao invalida."); break;
    }
}

static void GerarHash(IAutenticador autenticador)
{
    Console.Write("  Caminho do arquivo: ");
    string caminho = (Console.ReadLine() ?? "").Trim('"', ' ');
    if (!File.Exists(caminho)) { Console.WriteLine("  Arquivo nao encontrado."); return; }

    string hash = autenticador.HashDoArquivo(caminho);
    Console.WriteLine($"\n  Hash SHA-256 do arquivo:\n  {hash}");
    Console.WriteLine("  (Guarde esse hash para validar a autenticidade depois.)");
}

static void ValidarArquivo(IAutenticador autenticador)
{
    Console.Write("  Caminho do arquivo: ");
    string caminho = (Console.ReadLine() ?? "").Trim('"', ' ');
    if (!File.Exists(caminho)) { Console.WriteLine("  Arquivo nao encontrado."); return; }

    Console.Write("  Hash original (64 caracteres): ");
    string hashOriginal = (Console.ReadLine() ?? "").Trim();

    bool ok = autenticador.Validar(caminho, hashOriginal);
    Console.WriteLine(ok
        ? "\n  >>> ARQUIVO AUTENTICO (o hash confere)."
        : "\n  >>> ARQUIVO ADULTERADO ou hash incorreto (NAO confere).");
}

static void Demonstracao(IAutenticador autenticador, string arquivo)
{
    Console.WriteLine($"\n  Usando: {arquivo}");
    string hash = autenticador.HashDoArquivo(arquivo);
    Console.WriteLine($"  Hash gerado : {hash}");
    Console.WriteLine($"  Validacao   : {(autenticador.Validar(arquivo, hash) ? "AUTENTICO" : "ADULTERADO")}");

    Console.WriteLine("\n  Agora vamos alterar 1 byte do arquivo...");
    File.AppendAllText(arquivo, " ");
    Console.WriteLine($"  Revalidando : {(autenticador.Validar(arquivo, hash) ? "AUTENTICO (erro!)" : "ADULTERADO (detectado corretamente)")}");

    // Volta o arquivo ao estado original.
    File.WriteAllText(arquivo, File.ReadAllText(arquivo).TrimEnd());
}
