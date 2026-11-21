using ArticuloMvc.Models;

namespace ArticuloMvc.Repositories
{
    public interface IArticuloRepositorio
    {
        Task<List<Articulo>> GetArticulos();
        Task<Articulo?> GetArticulo(int id);
        Task<Articulo> CrearArticulo(Articulo articulo);
        Task<Articulo> ActualizarArticulo(Articulo articulo);
        Task<bool> EliminarArticulo(int id);
    }
}