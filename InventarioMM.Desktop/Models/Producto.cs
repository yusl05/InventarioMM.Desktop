using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;

namespace InventarioMM.Desktop.Models
{
    [Table("productos")]
    public class Producto : BaseModel
    {
        [PrimaryKey("id", false)]
        public long Id { get; set; }

        [Column("codigo")]
        public string Codigo { get; set; }

        [Column("articulo")]
        public string Articulo { get; set; }

        [Column("categoria")]
        public string Categoria { get; set; }

        [Column("stock")]
        public int Stock { get; set; }

        [Column("creado_en")]
        public DateTime? CreadoEn { get; set; } = DateTime.UtcNow;

        [Column("actualizado_en")]
        public DateTime? ActualizadoEn { get; set; } = DateTime.UtcNow;

        [Column("activo")]
        public bool Activo { get; set; } = true;

        [Column("fecha_baja")]
        public DateTime? FechaBaja { get; set; }
    }
}