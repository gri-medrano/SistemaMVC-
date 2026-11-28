using ArticuloMvc.Data;
using ArticuloMvc.Models;
using Microsoft.EntityFrameworkCore;


namespace ArticuloMvc.Repositories
{
    public class CategoriaRepositorio : ICategoriaRepositorio
    {
        private readonly ApplicationDbContext _context;

        public CategoriaRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Categoria> CreateCategoria(Categoria categoria)
        {
            await _context.Categorias.AddAsync(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }

        public async Task<bool> DeleteCategoria(int id)
        {
            Categoria? categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null)
            {
                return false;
            }
            bool tieneArticulos = await _context.Articulos.AnyAsync(a => a.CategoriaId == id);
            if (tieneArticulos)
            {
                return false;
            }
            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Categoria?> GetCategoriaById(int id)
        {
            Categoria? categoria = await _context.Categorias.FindAsync(id);
            return categoria;
        }

        public async Task<List<Categoria>> GetCategorias()
        {
            List<Categoria> categorias = await _context.Categorias.ToListAsync();
            return categorias;
        }

        public async Task<Categoria> UpdateCategoria(Categoria categoria)
        {
            _context.Categorias.Update(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }
    }
}
