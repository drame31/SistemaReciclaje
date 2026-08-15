namespace SistemaReciclaje.Modelo;

/// <summary>
/// Fila de estadística agrupada por categoría de material.
/// No se persiste, se arma al vuelo cuando se pide el reporte.
/// </summary>
public class ResumenMaterial
{
    public string Categoria { get; set; } = string.Empty;

    public decimal Kilos { get; set; }

    public int Entregas { get; set; }

    public int Puntos { get; set; }

    public decimal Co2Evitado { get; set; }

    public decimal Porcentaje { get; set; }
}
