using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace InventarioMM.Desktop.Models
{
    [Table("solicitudes")]
    public class Solicitud : BaseModel
    {
        [PrimaryKey("id", false)]
        public long Id { get; set; }

        [Column("codigo")]
        public string Codigo { get; set; }

        [Column("articulo")]
        public string Articulo { get; set; }

        [Column("cantidad")]
        public int Cantidad { get; set; }

        [Column("cliente")]
        public string Cliente { get; set; }

        [Column("contacto")]
        public string Contacto { get; set; }

        [Column("vendedor_id")]
        public string VendedorId { get; set; } // UUID en Supabase se mapea como string en C#

        [Column("fecha")]
        public string Fecha { get; set; }

        [Column("estado")]
        public string Estado { get; set; } // pendiente, aprobada, rechazada

        [Column("observaciones")]
        public string Observaciones { get; set; }
    }
}