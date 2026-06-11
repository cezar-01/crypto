using ProjetoAutenticadorSha256.Interfaces;

namespace ProjetoAutenticadorSha256.Servicos;

// Autenticador de arquivos: usa um IHash para gerar/validar a impressao digital.
// Recebe o hash por construtor (injecao de dependencia) -> nao depende de uma
// implementacao especifica, apenas do contrato IHash.
public sealed class AutenticadorArquivos : IAutenticador
{
    private readonly IHash _hash;

    public AutenticadorArquivos(IHash hash)
    {
        _hash = hash;
    }

    public string HashDoArquivo(string caminho) =>
        _hash.CalcularHex(File.ReadAllBytes(caminho));

    public bool Validar(string caminho, string hashOriginal) =>
        string.Equals(HashDoArquivo(caminho), hashOriginal.Trim(),
                      StringComparison.OrdinalIgnoreCase);
}
