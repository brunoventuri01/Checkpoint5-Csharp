namespace ImoveisApi.Models;

public class Imovel
{
    public int Id { get; set; }
    public string Titulo { get; set; } = default!;
    public string Endereco { get; set; } = default!;
    public decimal Preco { get; set; }
    public int Quartos { get; set; }
    public int Banheiros { get; set; }
    public int Vagas { get; set; }
    public int AreaPrivativaM2 { get; set; }

    public List<Lead> Leads { get; set; } = new();
}
