using CadastroEstudanteApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configurações necessárias para o Swagger funcionar corretamente
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); 

// O seu DbContext configurado perfeitamente
builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlite("Data Source=BancoEstudante.db"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => 
    {
        // Corrigido o nome da API aqui para Cadastro Estudante!
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Cadastro Estudante API v1"); 
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();