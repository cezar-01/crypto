namespace ProjetoSha256.Interfaces;

// Contrato de um algoritmo de hash. Define O QUE um hash faz.
public interface IHash
{
    // Calcula o hash dos bytes e devolve os 32 bytes (256 bits).
    byte[] Calcular(byte[] dados);

    // Calcula o hash e devolve em hexadecimal (64 caracteres).
    string CalcularHex(byte[] dados);

    // Calcula o hash de um texto (UTF-8) em hexadecimal.
    string CalcularHex(string texto);
}
