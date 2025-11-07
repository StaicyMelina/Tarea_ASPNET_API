
namespace STARBUCKS.DOMAIN;

public class COFFEE: BASE_ENTITY // Hereda el ID de tipo GUID
{
    public required string NAME { get; set; } // es obligatorio que sea requerido
    public string? DESCRIPTION { get; set; } //opcional
    public decimal PRICE { get; set; }
    public int CATEGORYID { get; set; }
    public string? IMAGEN { get; set; } //opcional
}
