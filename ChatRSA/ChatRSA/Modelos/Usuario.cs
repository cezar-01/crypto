using ProjetoChatRsa.Interfaces;

namespace ProjetoChatRsa.Modelos;

// Usuario do chat: tem um nome e seu proprio par de chaves RSA.
// As chaves sao geradas por um IRsaServico recebido no construtor.
public sealed class Usuario
{
    public string Nome { get; }
    public ChavePublica Publica { get; }
    public ChavePrivada Privada { get; }

    public Usuario(string nome, IRsaServico rsa)
    {
        Nome = nome;
        var (pub, priv) = rsa.GerarChaves(2048);
        Publica = pub;
        Privada = priv;
    }
}
