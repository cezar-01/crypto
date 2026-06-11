namespace ProjetoAutenticadorSha256.Interfaces;

// Contrato de um algoritmo de hash usado pelo autenticador.
public interface IHash
{
    byte[] Calcular(byte[] dados);
    string CalcularHex(byte[] dados);
    string CalcularHex(string texto);
}
