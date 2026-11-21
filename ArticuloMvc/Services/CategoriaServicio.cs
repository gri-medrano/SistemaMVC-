using ArticuloMvc.Models;
using ArticuloMvc.Dtos;
using ArticuloMvc.Repositories;
using AutoMapper;

namespace ArticuloMvc.Services
{
    public class CategoriaServicio : ICategoriaServicio
    {
        public CategoriaServicio(ICategoriaRepositorio repositorio, IMapper mapper)
        {
            _repositorio = repositorio;
            _mapper = mapper;
        }

        private readonly ICategoriaRepositorio _repositorio;
        private readonly IMapper _mapper;

        public async Task<CategoriaDto> CreateCategoria(CategoriaDto categoriaDto)
        {

            var guardada = await _repositorio.CreateCategoria(_mapper.Map<Categoria>(categoriaDto));
            return _mapper.Map<CategoriaDto>(guardada);
        }

        public async Task<bool> DeleteCategoria(int id)
        {
            return await _repositorio.DeleteCategoria(id);
        }

        public async Task<CategoriaDto?> GetCategoriaById(int id)
        {
            Categoria? categoria = await _repositorio.GetCategoriaById(id);
            if (categoria == null)
            {
                return null;
            }
            return _mapper.Map<CategoriaDto>(categoria);
        }

        public async Task<List<CategoriaDto>> GetCategorias()
        {
            var categorias = await _repositorio.GetCategorias();
            return _mapper.Map<List<CategoriaDto>>(categorias);
        }


        //async,await al repositorio y devolver el resultado mapeado
        public async Task<CategoriaDto> UpdateCategoria(CategoriaDto categoriaDto)
        {
            var actualizada = await _repositorio.UpdateCategoria(_mapper.Map<Categoria>(categoriaDto));
            return _mapper.Map<CategoriaDto>(actualizada);
        }
    }
}
