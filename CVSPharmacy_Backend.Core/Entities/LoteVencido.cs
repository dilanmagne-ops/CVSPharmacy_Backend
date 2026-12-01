using System;
using System.Collections.Generic;
using System.Text;

namespace CVSPharmacy_Backend.Core.Entities
{
    public class LoteVencido
    {
        public int id { get; set; }
        public int ProductoId { get; set; }
        public string NumeroLote { get; set; } = string.Empty;
        public DateTime FechaVencimiento { get; set; }
        public int CantidadDisponible { get; set; }

    }
}
