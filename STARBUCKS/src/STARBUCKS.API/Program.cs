var builder = WebApplication.CreateBuilder(args); //crea una instancia de la ejecucion del proyecto

builder.Services.AddControllers(); //indica que trabajara con controllers que se ubicaran dentro del directorio

var app = builder.Build(); //crea un objeto de tipo builder que sirve para insertar servicios al web API

app.MapControllers();

app.Run();
