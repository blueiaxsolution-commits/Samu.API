using Microsoft.AspNetCore.Builder;
using Samu.API.Model;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseStaticFiles();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Samu.API");
    });
}

var videos = new List<Video>
{
    new Video
    {
        Id = Guid.NewGuid().ToString(),
        Title = "Síndrome do Pânico no Trabalho",
        Description = "Crises de pânico, sintomas físicos e psicológicos no ambiente profissional.",
        Category = "Ansiedade",
        Url = "https://od.lk/d/NDhfNzEzNDUxMzlf/01791572_buena4-2048x1024.mp4",
        Date = DateTime.UtcNow.AddDays(-30)
    },

    new Video
    {
        Id = Guid.NewGuid().ToString(),
        Title = "Ansiedade Generalizada no Trabalho",
        Description = "Preocupação excessiva, tensão constante e impacto no desempenho profissional.",
        Category = "Ansiedade, Estresse",
        Url = "https://od.lk/d/NDhfNzEzNDUxMzZf/01793293_8_VR_306-2048x1024.mp4",
        Date = DateTime.UtcNow.AddDays(-28)
    },

    new Video
    {
        Id = Guid.NewGuid().ToString(),
        Title = "Síndrome de Burnout",
        Description = "Esgotamento emocional, físico e mental causado por estresse ocupacional.",
        Category = "Burnout, Ansiedade, Estresse",
        Url = "https://od.lk/d/NDhfNzEzNDUxNDBf/01849920_ATM00301-Bavaria-Scenic-Meadow-In-Bavarian-Alps-RM-4096x2048-29-MD1-2048x1024.mp4",
        Date = DateTime.UtcNow.AddDays(-25)
    },

    new Video
    {
        Id = Guid.NewGuid().ToString(),
        Title = "Estresse Crônico no Trabalho",
        Description = "Sobrecarga contínua que afeta a saúde mental e emocional.",
        Category = "Estresse",
        Url = "https://od.lk/d/NDhfNzEzNDUxNDFf/01849947_ATM00449-Australia-Behind-The-Waterfall-Curtain-2103-4096x2048--MD1-2048x1024.mp4",
        Date = DateTime.UtcNow.AddDays(-22)
    },

    new Video
    {
        Id = Guid.NewGuid().ToString(),
        Title = "Depressão Relacionada ao Trabalho",
        Description = "Desânimo, perda de interesse e queda de produtividade.",
        Category = "Depressão, Relacionamentos, Ansiedade",
        Url = "https://od.lk/d/NDhfNzEzNDUxMzhf/02074983_4kVRBR49-1920x960.mp4",
        Date = DateTime.UtcNow.AddDays(-20)
    },

    new Video
    {
        Id = Guid.NewGuid().ToString(),
        Title = "Assédio Moral no Trabalho",
        Description = "Impactos psicológicos de relações profissionais abusivas.",
        Category = "Relacionamentos, Ansiedade",
        Url = "https://drive.google.com/uc?export=download&id=1rLE_ttMYu_L378bCeTIywp1bWVENIVK0",
        Date = DateTime.UtcNow.AddDays(-15)
    }
};

app.MapGet("/api/videos", () =>
{
    return Results.Ok(videos);
});

app.MapGet("/api/videos/{id}", (string id) =>
{
    var video = videos.FirstOrDefault(c => c.Id == id);
    return video is not null ? Results.Ok(video) : Results.NotFound();
});

app.MapGet("/api/videos/category/{category}", (string category) =>
{
    var filtered = videos.Where(c => c.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
    return Results.Ok(filtered);
});

app.Run();
