using Microsoft.OpenApi.Models;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MediasAPI.Data;
using MediasAPI.Mappings;
using MediasAPI.Models;
using MediasAPI.Services.Impl;
using MediasAPI.Services.Interfaces;
using MediasAPI.Authentication;


var builder = WebApplication.CreateBuilder(args);
// Configuração JWT
builder.Services.AddJwtAuthentication(builder.Configuration);

// Configuração do banco de dados MySQL
builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseMySql(
		builder.Configuration.GetConnectionString("DefaultConnection"),
		new MySqlServerVersion(new Version(8, 0, 36))
	)
);

// Registro de serviços para injeção de dependência
builder.Services.AddScoped<IUserService, UserServiceImpl>();
builder.Services.AddScoped<ICourseService, CourseServiceImpl>();
builder.Services.AddScoped<IProjectionService, ProjectionServiceImpl>();
builder.Services.AddScoped<IAssessmentService, AssessmentServiceImpl>();
builder.Services.AddScoped<ICalculateRequiredGrade, CalculateRequiredGradeImpl>();
builder.Services.AddScoped<ISimulationResult, SimulationImpl>();
builder.Services.AddScoped<IRegularExpressionProcessor, RegularExpressionProcessorImpl>();
builder.Services.AddScoped<IIdentifiersDefinition, IdentifiersDefinitionImpl>();
builder.Services.AddScoped<IConvertToPolishNotation, ConvertToPolishNotationReverseImpl>();
builder.Services.AddScoped<ICalculateFinalGrade, CalculateFinalGradeImpl>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Controllers e Swagger
builder.Services.AddControllers(options =>
{
	 options.Filters.Add<GlobalExceptionFilter>(); 
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\""
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });

    var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(System.IO.Path.Combine(AppContext.BaseDirectory, xmlFilename));
});


var app = builder.Build();

// Aplica automaticamente as migrações pendentes do EF Core ao iniciar a aplicação.
// Isso é útil em desenvolvimento para garantir que o banco de dados esteja sempre atualizado com o schema.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var dbContext = services.GetRequiredService<AppDbContext>();
    if (dbContext.Database.GetPendingMigrations().Any())
    {
        dbContext.Database.Migrate();
    }
}


// Pipeline HTTP
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();


// API RESTful -> .Net 7.0 (C#) || Java (Spring Boot) || Python (Django/Flask) || Node.Js (Express.Js/Nest.Js)

// framework > gerenciador de pacotes -> npm (node package manager)
// npm init -y -> cria o package.json configurando o projeto, estrutura do projeto -> 
// -> models -> DTOS -> Mappers - > controllers -> interfaces -> services (regras de negócio) -> repositories (conexão com o BD)
// -> migrations (criação das tabelas no BD) -> autenticação (JWT) -> middlewares (filtros de exceção, logs, etc) 
// -> autorização -> testes unitarios (Jest) -> documentação (Swagger)-> docker (containerização da aplicação).

// Refatorar 

// Currriculo, Linkedin, GitHub, Portifólio, Documentação.
      // Curriculo -> Desenvolvedor backend Jr (focado na vaga)
	  // Linkedin -> Projetos, artigos, postagens, interações.
	  // GitHub -> Projetos, organização, documentação, README.md
	  // Portifólio -> Projetos, artigos, postagens, interações.
	  // Documentação -> Swagger, Postman (coleção de requisições da API).