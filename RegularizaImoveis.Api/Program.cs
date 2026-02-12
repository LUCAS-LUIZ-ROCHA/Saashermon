using RegularizaImoveis.Domain.Entities;  

var builder = WebApplication.CreateBuilder(args);

// Services essenciais
builder.Services.AddControllers();              // ← Controllers REST (ImoveisController)
builder.Services.AddEndpointsApiExplorer();      // Documentação dos endpoints
builder.Services.AddSwaggerGen();               // Swagger clássico + OpenAPI

// TODO: Application, Domain, EF Core aqui depois

var app = builder.Build();

// Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();        // http://localhost:52xx/swagger
    app.UseSwaggerUI();      // Interface gráfica do Swagger
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();        // ← Mapeia TODOS controllers (ImoveisController)

app.Run();
