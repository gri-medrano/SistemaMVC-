using System.ComponentModel.DataAnnotations;

namespace ArticuloMvc.ViewModel
{
    public class CategoriaViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;
    }
}
