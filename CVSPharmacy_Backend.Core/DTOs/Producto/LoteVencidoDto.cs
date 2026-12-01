using System;
using System.Collections.Generic;
using System.Text;

namespace CVSPharmacy_Backend.Core.DTOs.Producto;

public class LoteVencidoDto
{
    public int LoteId { get; set; }
    public int ProductoId { get; set; }
    public string NumeroLote { get; set; } = string.Empty;
    public DateOnly FechaVencimiento { get; set; }
    public int CantidadDisponible { get; set; }
}
