
namespace STARBUCKS.DOMAIN;

public class CATEGORY //No se hereda de BASE_ENTITY
{
    public int ID { get; set; } // ID numérico directo
    public required string NAME { get; set; }
    public string? DESCRIPTION { get; set; }
}
