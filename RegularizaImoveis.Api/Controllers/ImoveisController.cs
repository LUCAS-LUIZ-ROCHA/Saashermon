using Microsoft.AspNetCore.Mvc;
using RegularizaImoveis.Domain.Entities;

namespace RegularizaImoveis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImoveisController : ControllerBase
{
    private static readonly List<Imovel> _imoveis = new()
    {
        new() { Id = Guid.NewGuid(), Matricula = "12345", Endereco = "Rua Exemplo 123, SP", Status = "Pendente" },
        new() { Id = Guid.NewGuid(), Matricula = "67890", Endereco = "Av Paulista 1000, SP", Status = "EmAndamento" },
        new() { Id = Guid.NewGuid(), Matricula = "11111", Endereco = "Rua das Flores 456", Status = "Pendente" }
    };

    [HttpGet]
    public IActionResult GetImoveis()
    {
        return Ok(_imoveis);
    }

    [HttpPost]
    public IActionResult CriarImovel([FromBody] CreateImovelDto dto)
    {
        var imovel = new Imovel 
        { 
            Matricula = dto.Matricula, 
            Endereco = dto.Endereco, 
            Status = "Pendente" 
        };
        _imoveis.Add(imovel);
        return CreatedAtAction(nameof(GetImovel), new { id = imovel.Id }, imovel);
    }

    [HttpGet("{id}")]
    public IActionResult GetImovel(Guid id)
    {
        var imovel = _imoveis.FirstOrDefault(i => i.Id == id);
        return imovel != null ? Ok(imovel) : NotFound();
    }

    [HttpPut("{id}")]
    public IActionResult AtualizarImovel(Guid id, [FromBody] UpdateImovelDto dto)
    {
        var imovel = _imoveis.FirstOrDefault(i => i.Id == id);
        if (imovel == null) return NotFound();

        imovel.Endereco = dto.Endereco;
        imovel.Status = dto.Status;
        return Ok(imovel);
    }
}

public class CreateImovelDto
{
    [Required(ErrorMessage = "Matrícula é obrigatória")]
    [StringLength(16, MinimumLength = 16, ErrorMessage = "Matrícula deve ter exatamente 16 caracteres")]
    [RegularExpression(@"^[0-9]{16}$", ErrorMessage = "Matrícula deve conter apenas 16 dígitos")]
    public string Matricula { get; set; } = string.Empty;

    [Required(ErrorMessage = "Endereço é obrigatório")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Endereço deve ter entre 5 e 200 caracteres")]
    public string Endereco { get; set; } = string.Empty;
}

public class UpdateImovelDto
{
    [StringLength(200, MinimumLength = 5)]
    public string Endereco { get; set; } = string.Empty;

    [StringLength(20)] // Pendente, EmAndamento, Concluido
    public string Status { get; set; } = string.Empty;
}