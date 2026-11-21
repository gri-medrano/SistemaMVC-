using ArticuloMvc.Data;
using ArticuloMvc.Models;
using Microsoft.EntityFrameworkCore;



//los métodos de lectura tienen que traer también la categoría de cada artículo, con Include, para poder mostrar su nombre en el listado.

namespace ArticuloMvc.Repositories
{
    public class ArticuloRepositorio : IArticuloRepositorio
    {
        private readonly ApplicationDbContext _context;//como es priv minuscula

        //controlador 
        public ArticuloRepositorio(ApplicationDbContext context) //estos parametros los pasa el framework 
        {
            _context = context;
        }

        public async Task<Articulo> ActualizarArticulo(Articulo articulo)
        {
            _context.Articulos.Update(articulo);
            await _context.SaveChangesAsync();
            return articulo;
        }

        public async Task<Articulo> CrearArticulo(Articulo articulo)
        {
            await _context.Articulos.AddAsync(articulo);
            await _context.SaveChangesAsync();
            return articulo;
        }

        public async Task<bool> EliminarArticulo(int id)
        {
            Articulo? articulo = await _context.Articulos.FindAsync(id); // ver si existe
            if (articulo == null)
            {
                return false;
            }

            _context.Articulos.Remove(articulo);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Articulo>> GetArticulos()
        {
            return await _context.Articulos
                .AsNoTracking()
                .Include(a => a.Categoria)
                .ToListAsync();
           

        }

        public async Task<Articulo?> GetArticulo(int id)
        {
            return await _context.Articulos
                .AsNoTracking()
                .Include(a => a.Categoria)
                .FirstOrDefaultAsync(a => a.Id == id); //indica a framework que busque el artículo con ese id y devuelva null si no lo encuentra
        }




    }
}