namespace ProjetoAutenticadorSha256.Interfaces;

// Contrato do autenticador de arquivos.
public interface IAutenticador
{
    // Gera a "impressao digital" (hash hex) de um arquivo.
    string HashDoArquivo(string caminho);

    // Verifica se o arquivo continua autentico, comparando com o hash original.
    bool Validar(string caminho, string hashOriginal);
}
