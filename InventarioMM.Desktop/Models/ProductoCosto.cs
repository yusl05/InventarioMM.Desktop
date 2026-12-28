using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;

namespace InventarioMM.Desktop.Models
{
    [Table("productos_costos")]
    public class ProductoCosto : BaseModel
    {
        [PrimaryKey("producto_id", true)]
        public long ProductoId { get; set; }

        [Column("precio_base")]
        public decimal PrecioBase { get; set; }

        [Column("costo_actual")]
        public decimal CostoActual { get; set; }

        [Column("actualizado_en")]
        public DateTime? ActualizadoEn { get; set; }
    }
}