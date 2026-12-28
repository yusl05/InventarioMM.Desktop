using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace InventarioMM.Desktop.Models
{
    [Table("auditoria")]
    public class Auditoria : BaseModel
    {
        [PrimaryKey("id", false)]
        public long Id { get; set; }

        [Column("usuario_id")]
        public string UsuarioId { get; set; } // UUID

        [Column("accion")]
        public string Accion { get; set; }

        [Column("tabla")]
        public string Tabla { get; set; }

        [Column("codigo")]
        public string Codigo { get; set; }

        [Column("articulo")]
        public string Articulo { get; set; }

        [Column("detalles")]
        public object Detalles { get; set; } // JSONB se maneja mejor como object o Dictionary

        [Column("fecha")]
        public string Fecha { get; set; }
    }
}