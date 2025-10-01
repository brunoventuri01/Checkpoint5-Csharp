namespace ImoveisApi.Models;

public class Lead
{
    public int Id { get; set; }
    public string Nome { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Telefone { get; set; } = default!;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public int ImovelId { get; set; }
    public Imovel? Imovel { get; set; }
}