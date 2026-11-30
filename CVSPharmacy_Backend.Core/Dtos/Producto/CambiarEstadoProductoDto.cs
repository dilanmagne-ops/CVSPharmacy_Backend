namespace CVSPharmacy_Backend.Core.DTOs.Producto
{
    //PATCH — Activación o desactivación de productos.
    public class CambiarEstadoProductoDto
    {
        public bool? Activo { get; set; }
    }
}
