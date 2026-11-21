using ArticuloMvc.Dtos;
using ArticuloMvc.Models;
using AutoMapper;
using ArticuloMvc.Repositories;

namespace ArticuloMvc.Services
{
    public class ArticuloServicio : IArticuloServicio


    {
        private readonly IArticuloRepositorio _repositorio;
        private readonly IMapper _mapper;

        public ArticuloServicio(IArticuloRepositorio repositorio, IMapper mapper)
        {
            _repositorio = repositorio;
            _mapper = mapper;
        }


        public async Task<ArticuloDto> ActualizarArticulo(ArticuloDto articuloDto)
        {
            if (articuloDto.CantidadDto < 0)
                throw new ArgumentException("La cantidad ingresada no puede ser negativa.");

            var existente = await _repositorio.GetArticulo(articuloDto.IdDto);
            if (existente == null)
                throw new KeyNotFoundException($"No se encontró el artículo con ID {articuloDto.IdDto}.");

            // Suma la cantidad ingresada al stock acumulado que ya tenía el artículo en BD
            int nuevoStock = existente.Stock + articuloDto.CantidadDto;

            Articulo articuloEntity = _mapper.Map<ArticuloDto, Articulo>(articuloDto);
            articuloEntity.Stock = nuevoStock;

            var guardado = await _repositorio.ActualizarArticulo(articuloEntity);
            var resultado = await _repositorio.GetArticulo(guardado.Id);
            return _mapper.Map<ArticuloDto>(resultado);
        }

        public async Task<ArticuloDto> CrearArticulo(ArticuloDto articuloDto)
        {
            if (articuloDto.CantidadDto < 0)
                throw new ArgumentException("La cantidad ingresada no puede ser negativa.");

            // Si no viene un StockDto explícito, toma la cantidad inicial ingresada
            if (articuloDto.StockDto == 0 && articuloDto.CantidadDto > 0)
                articuloDto.StockDto = articuloDto.CantidadDto;

            Articulo articuloEntity = _mapper.Map<ArticuloDto, Articulo>(articuloDto);
            var guardado = await _repositorio.CrearArticulo(articuloEntity);
            var conCategoria = await _repositorio.GetArticulo(guardado.Id);
            return _mapper.Map<ArticuloDto>(conCategoria);
        }

        public Task<bool> EliminarArticulo(int id)
        {
            //le pasa el id al repositorio y devuelve lo que responda
            return _repositorio.EliminarArticulo(id);
        }

        public async Task<ArticuloDto?> GetArticulo(int id)
        {
            // pide la entidad; si es null devuelve null, si no la convierte a DTO
            var articulo = await _repositorio.GetArticulo(id);
            return articulo != null ? _mapper.Map<ArticuloDto>(articulo) : null;
        }

        public async Task<List<ArticuloDto>> GetArticulos()
        {
            // pide la lista de entidades al repositorio y la convierte a List<ArticuloDto>
            var articulos = await _repositorio.GetArticulos();
            return _mapper.Map<List<ArticuloDto>>(articulos);
        }
    }
}