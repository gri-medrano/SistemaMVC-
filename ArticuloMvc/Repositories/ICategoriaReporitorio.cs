using ArticuloMvc.Models;

namespace ArticuloMvc.Repositories
{
    public interface ICategoriaRepositorio
    {
        Task<List<Categoria>> GetCategorias();
        Task<Categoria?> GetCategoriaById(int id);
        Task<Categoria> CreateCategoria(Categoria categoria);
        Task<Categoria> UpdateCategoria(Categoria categoria);
        Task<bool> DeleteCategoria(int id);
    }
}