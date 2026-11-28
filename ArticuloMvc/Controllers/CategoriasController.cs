using Microsoft.AspNetCore.Mvc;
using ArticuloMvc.Services;
using AutoMapper;
using ArticuloMvc.Dtos;
using ArticuloMvc.ViewModel;

namespace ArticuloMvc.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly ICategoriaServicio _servicio;
        private readonly IMapper _mapper;


        //constructor injection de ICategoriaServicio y IMapper
        public CategoriasController(ICategoriaServicio servicio, IMapper mapper)
        {
            _servicio = servicio;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var categorias = await _servicio.GetCategorias();
            return View(categorias);
        }

        public IActionResult Create() //sincrono-no espera nada
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoriaViewModel categoriaViewModel)
        {
            if (ModelState.IsValid)
            {
                var categoriaDto = _mapper.Map<CategoriaDto>(categoriaViewModel);
                await _servicio.CreateCategoria(categoriaDto);
                return RedirectToAction(nameof(Index));
            }
            return View(categoriaViewModel);
        }

        public async Task<IActionResult> Edit(int id)
        {
            //pide la categoria al servicio y la mapea a viewmodel
            //manda al form sino notfound
            var categoriaDto = await _servicio.GetCategoriaById(id);
            if (categoriaDto == null)
            {
                return NotFound();
            }
            var categoriaViewModel = _mapper.Map<CategoriaViewModel>(categoriaDto);
            return View(categoriaViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, CategoriaViewModel categoriaViewModel)
        {
            //mapea viewmodel a dto
            //llama al servicio para actualizar
            //redirije a index despues de actualizar
            if (id != categoriaViewModel.Id)
            {
                return BadRequest();
            }
            if (ModelState.IsValid)
            {
                var categoriaDto = _mapper.Map<CategoriaDto>(categoriaViewModel);
                await _servicio.UpdateCategoria(categoriaDto);
                return RedirectToAction(nameof(Index));
            }
            return View(categoriaViewModel);
        }

        public async Task<IActionResult> Delete(int id)
        {
            //pide la categoria al servicio y la mapea a viewmodel
            //manda al form sino notfound
            var categoriaDto = await _servicio.GetCategoriaById(id);
            if (categoriaDto == null)
            {
                return NotFound();
            }
            var categoriaViewModel = _mapper.Map<CategoriaViewModel>(categoriaDto);
            return View(categoriaViewModel);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool eliminada = await _servicio.DeleteCategoria(id);
            if (!eliminada)
            {
                TempData["Error"] = "No se puede eliminar la categoría porque tiene artículos asociados.";
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
