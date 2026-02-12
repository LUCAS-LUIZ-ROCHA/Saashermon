namespace RegularizaImoveis.Domain.Entities;

public class Imovel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Matricula { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Status { get; set; } = "Pendente";
}
