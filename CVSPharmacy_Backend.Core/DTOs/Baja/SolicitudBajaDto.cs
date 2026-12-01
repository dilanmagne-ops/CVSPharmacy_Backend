using System;
using System.Collections.Generic;
using System.Text;

namespace CVSPharmacy_Backend.Core.DTOs.Baja
{
    public class SolicitudBajaDto
    {
        public int LoteId { get; set; }
        public int Cantidad { get; set; }
        public string? Observacion { get; set; }
    }
}
