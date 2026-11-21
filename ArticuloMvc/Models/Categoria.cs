using System.ComponentModel.DataAnnotations;

namespace ArticuloMvc.Models
{
    public class Categoria
    {
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;

        public List<Articulo> Articulos { get; set; } = new List<Articulo>();
    }
}
