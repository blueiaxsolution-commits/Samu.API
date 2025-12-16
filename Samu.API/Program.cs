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
        Url = "https://od.lk/d/NDhfNzEzMjk5NjVf/WhatsApp%20Video%202025-12-15%20at%2011.40.28.mp4",
        Date = DateTime.UtcNow.AddDays(-30)
    },

    new Video
    {
        Id = Guid.NewGuid().ToString(),
        Title = "Ansiedade Generalizada no Trabalho",
        Description = "Preocupação excessiva, tensão constante e impacto no desempenho profissional.",
        Category = "Ansiedade, Estresse",
        Url = "https://od.lk/d/NDhfNzEzMzI4MTNf/WhatsApp%20Video%202025-12-16%20at%2015.52.57%20%281%29.mp4",
        Date = DateTime.UtcNow.AddDays(-28)
    },

    new Video
    {
        Id = Guid.NewGuid().ToString(),
        Title = "Síndrome de Burnout",
        Description = "Esgotamento emocional, físico e mental causado por estresse ocupacional.",
        Category = "Burnout, Ansiedade, Estresse",
        Url = "https://od.lk/d/NDhfNzEzMzI4MTRf/WhatsApp%20Video%202025-12-16%20at%2015.53.04.mp4",
        Date = DateTime.UtcNow.AddDays(-25)
    },

    new Video
    {
        Id = Guid.NewGuid().ToString(),
        Title = "Estresse Crônico no Trabalho",
        Description = "Sobrecarga contínua que afeta a saúde mental e emocional.",
        Category = "Estresse",
        Url = "https://od.lk/d/NDhfNzEzMzI4MTdf/WhatsApp%20Video%202025-12-16%20at%2015.53.29.mp4",
        Date = DateTime.UtcNow.AddDays(-22)
    },

    new Video
    {
        Id = Guid.NewGuid().ToString(),
        Title = "Depressão Relacionada ao Trabalho",
        Description = "Desânimo, perda de interesse e queda de produtividade.",
        Category = "Depressão, Relacionamentos, Ansiedade",
        Url = "https://od.lk/d/NDhfNzEzMzI4MjBf/WhatsApp%20Video%202025-12-16%20at%2015.56.35.mp4",
        Date = DateTime.UtcNow.AddDays(-20)
    },

    new Video
    {
        Id = Guid.NewGuid().ToString(),
        Title = "Assédio Moral no Trabalho",
        Description = "Impactos psicológicos de relações profissionais abusivas.",
        Category = "Relacionamentos, Ansiedade",
        Url = "https://od.lk/d/NDhfNzEzMzI4MzNf/WhatsApp%20Video%202025-12-16%20at%2016.00.19.mp4",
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
