using ArticuloMvc.Dtos;
using ArticuloMvc.Services;
using ArticuloMvc.ViewModel;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace ArticuloMvc.Controllers
{
    public class ArticulosController : Controller
    {
        private readonly IArticuloServicio _articuloServicio;
        private readonly ICategoriaServicio _categoriaServicio;
        private readonly IMapper _mapper;


        public ArticulosController(IArticuloServicio artServicio,ICategoriaServicio catServicio, IMapper mapper)
        {
            _articuloServicio = artServicio;
            _categoriaServicio = catServicio;
            _mapper = mapper;
        }

        public async Task<IActionResult>  Index()
        {
            var articulos = await _articuloServicio.GetArticulos();
            return View(articulos);
        }

        private async Task<IEnumerable<SelectListItem>> GetCategoriasSelectList()
        {
            var categorias = await _categoriaServicio.GetCategorias();
            return categorias.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Nombre
            });
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var viewModel = new ArticuloViewModel
            {
                Categorias = await GetCategoriasSelectList()
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create (ArticuloViewModel articuloViewModel)
        {
            if (ModelState.IsValid)
            {
                var articuloDto = _mapper.Map<ArticuloDto>(articuloViewModel);
                await _articuloServicio.CrearArticulo(articuloDto);
                return RedirectToAction(nameof(Index));
            }

            articuloViewModel.Categorias = await GetCategoriasSelectList();
            return View(articuloViewModel);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var articuloDto = await _articuloServicio.GetArticulo(id);
            if (articuloDto == null)
            {
                return NotFound();
            }

            var articuloViewModel = _mapper.Map<ArticuloViewModel>(articuloDto);

            articuloViewModel.Cantidad = 0; // <-- Acá va

            articuloViewModel.Categorias = await GetCategoriasSelectList();

            return View(articuloViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ArticuloViewModel articuloViewModel)
        {
            if (id != articuloViewModel.Id)
            {
                return BadRequest();
            }
            if (ModelState.IsValid)
            {
                var articuloDto = _mapper.Map<ArticuloDto>(articuloViewModel);
                await _articuloServicio.ActualizarArticulo(articuloDto);
                return RedirectToAction(nameof(Index));
            }
            articuloViewModel.Categorias = await GetCategoriasSelectList();
            return View(articuloViewModel);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var articuloDto = await _articuloServicio.GetArticulo(id);
            if (articuloDto == null)
            {
                return NotFound();
            }
            return View(articuloDto);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _articuloServicio.EliminarArticulo(id);

            return RedirectToAction(nameof(Index));
        }




    }
}
  