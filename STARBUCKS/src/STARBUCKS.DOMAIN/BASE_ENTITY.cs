
// Se elimina Using System porque las palabras clave string y decimal ya están reconocidas globalmente en C#.
// Clase padre de la cual se heredarán las entidades con clave GUID.
namespace STARBUCKS.DOMAIN;

public class BASE_ENTITY
{
    public Guid ID { get; set; } = Guid.CreateVersion7();// Define el ID como Guid y lo autogenera con versión 7.
}
