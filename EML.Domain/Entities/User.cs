using EML.Domain.Enums;

namespace EscalaMinisterio.Domain.Entities;

public class Usuario
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public string Email { get; private set; }
    public string SenhaHash { get; private set; }
    public string Telefone { get; private set; }
    public UserProfile Perfil { get; private set; }
    public MemberRole Funcao { get; private set; }
    public List<string>? Instrumentos { get; private set; }
    public VocalRange? Tonalidade { get; private set; }
    public bool RecebeNotificacaoPlaylist { get; private set; }

    protected Usuario() { }

    public Usuario(
        string nome,
        string email,
        string senhaHash,
        string telefone,
        UserProfile perfil,
        MemberRole funcao,
        List<string>? instrumentos,
        VocalRange? tonalidade,
        bool recebeNotificacaoPlaylist)
    {
        Validar(nome, email, telefone, funcao, instrumentos, tonalidade);

        Id = Guid.NewGuid();
        Nome = nome;
        Email = email;
        SenhaHash = senhaHash;
        Telefone = telefone;
        Perfil = perfil;
        Funcao = funcao;
        Instrumentos = instrumentos;
        Tonalidade = tonalidade;
        RecebeNotificacaoPlaylist = recebeNotificacaoPlaylist;
    }

    private void Validar(
        string nome,
        string email,
        string telefone,
        MemberRole funcao,
        List<string>? instrumentos,
        VocalRange? tonalidade)
    {
        if (string.IsNullOrWhiteSpace(nome) || nome.Length < 3)
            throw new Exception("Nome inválido");

        if (!email.Contains("@"))
            throw new Exception("Email inválido");

        if (telefone.Length < 10 || telefone.Length > 11 || !telefone.All(char.IsDigit))
            throw new Exception("Telefone inválido");

        if (funcao == MemberRole.Musico && (instrumentos == null || !instrumentos.Any()))
            throw new Exception("Músico deve ter instrumento");

        if (funcao == MemberRole.Vocal && tonalidade == null)
            throw new Exception("Vocal deve ter tonalidade");
    }
}