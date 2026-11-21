using System.ComponentModel.DataAnnotations;

namespace ArticuloMvc.Models
{
    public class Articulo
    {
        [Key]
        public int Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public int Stock { get; set; }
        public decimal Precio { get; set; }
        public int CategoriaId { get; set; }//clave foranea

        public Categoria? Categoria { get; set; } //

    }
}