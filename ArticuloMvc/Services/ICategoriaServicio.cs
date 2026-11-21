using ArticuloMvc.Dtos;
namespace ArticuloMvc.Services
{
    public interface ICategoriaServicio
    {
        Task<List<CategoriaDto>> GetCategorias();
        Task<CategoriaDto?> GetCategoriaById(int id);
        Task<CategoriaDto> CreateCategoria(CategoriaDto categoriaDto);
        Task<CategoriaDto> UpdateCategoria(CategoriaDto categoriaDto);
        Task<bool> DeleteCategoria(int id);

    }
}
