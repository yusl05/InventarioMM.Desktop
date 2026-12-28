using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace InventarioMM.Desktop.Models
{
    [Table("perfiles")]
    public class PerfilUsuario : BaseModel
    {
        [PrimaryKey("id", false)]
        public string Id { get; set; } // UUID de Supabase Auth

        [Column("usuario")]
        public string Usuario { get; set; }

        [Column("es_admin")]
        public bool EsAdmin { get; set; }

        [Column("creado_en")]
        public string CreadoEn { get; set; }
    }
}