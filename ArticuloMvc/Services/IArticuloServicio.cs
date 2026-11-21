using ArticuloMvc.Dtos;

namespace ArticuloMvc.Services
{
    public interface IArticuloServicio
    {
        Task<List<ArticuloDto>> GetArticulos();
        Task<ArticuloDto?> GetArticulo(int id);

        //no debo devolverle al cliente Articulo- quiero entregarle 
        Task<ArticuloDto> CrearArticulo(ArticuloDto articuloDto);
        Task<ArticuloDto> ActualizarArticulo(ArticuloDto articuloDto);
        Task<bool> EliminarArticulo(int id);
    }
}
