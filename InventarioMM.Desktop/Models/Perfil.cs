using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace InventarioMM.Desktop.Models
{
    [Table("perfiles")]
    public class Perfil : BaseModel
    {
        [PrimaryKey("id", false)]
        public string Id { get; set; }

        [Column("usuario")]
        public string Usuario { get; set; }
    }
}