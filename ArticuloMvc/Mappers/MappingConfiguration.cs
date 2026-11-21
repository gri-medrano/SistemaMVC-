using ArticuloMvc.Dtos;
using ArticuloMvc.Models;
using ArticuloMvc.ViewModel;
using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;

namespace ArticuloMvc.Mappers
{
    public class MappingConfiguration
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                // Categoria <-> CategoriaDto <-> CategoriaViewModel
                config.CreateMap<Categoria, CategoriaDto>().ReverseMap();
                config.CreateMap<CategoriaDto, CategoriaViewModel>().ReverseMap();

                // Articulo -> ArticuloDto
                config.CreateMap<Articulo, ArticuloDto>()
                    .ForMember(dest => dest.IdDto, opt => opt.MapFrom(src => src.Id))
                    .ForMember(dest => dest.DescripcionDto, opt => opt.MapFrom(src => src.Descripcion))
                    .ForMember(dest => dest.CantidadDto, opt => opt.MapFrom(src => src.Cantidad))
                    .ForMember(dest => dest.PrecioDto, opt => opt.MapFrom(src => src.Precio))
                    .ForMember(dest => dest.StockDto, opt => opt.MapFrom(src => src.Stock))
                    .ForMember(dest => dest.CategoriaNombre,
                        opt => opt.MapFrom(src => src.Categoria != null ? src.Categoria.Nombre : ""));

                // ArticuloDto -> Articulo
                config.CreateMap<ArticuloDto, Articulo>()
                    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.IdDto))
                    .ForMember(dest => dest.Descripcion, opt => opt.MapFrom(src => src.DescripcionDto))
                    .ForMember(dest => dest.Cantidad, opt => opt.MapFrom(src => src.CantidadDto))
                    .ForMember(dest => dest.Precio, opt => opt.MapFrom(src => src.PrecioDto))
                    .ForMember(dest => dest.Stock, opt => opt.MapFrom(src => src.StockDto))
                    .ForMember(dest => dest.Categoria, opt => opt.Ignore());

                // ArticuloDto -> ArticuloViewModel
                config.CreateMap<ArticuloDto, ArticuloViewModel>()
                    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.IdDto))
                    .ForMember(dest => dest.Descripcion, opt => opt.MapFrom(src => src.DescripcionDto))
                    .ForMember(dest => dest.Cantidad, opt => opt.MapFrom(src => src.CantidadDto))
                    .ForMember(dest => dest.Precio, opt => opt.MapFrom(src => src.PrecioDto))
                    .ForMember(dest => dest.Stock, opt => opt.MapFrom(src => src.StockDto));
                // Si agregás EstadoStock en ArticuloViewModel, podés sumar acá:
                // .ForMember(dest => dest.EstadoStock, opt => opt.MapFrom(src =>
                //     src.StockDto <= 0 ? "Sin stock" :
                //     src.StockDto <= 5 ? "Stock bajo" : "Disponible"));

                // ArticuloViewModel -> ArticuloDto
                config.CreateMap<ArticuloViewModel, ArticuloDto>()
                    .ForMember(dest => dest.IdDto, opt => opt.MapFrom(src => src.Id))
                    .ForMember(dest => dest.DescripcionDto, opt => opt.MapFrom(src => src.Descripcion))
                    .ForMember(dest => dest.CantidadDto, opt => opt.MapFrom(src => src.Cantidad))
                    .ForMember(dest => dest.PrecioDto, opt => opt.MapFrom(src => src.Precio))
                    .ForMember(dest => dest.StockDto, opt => opt.MapFrom(src => src.Stock));

            }, NullLoggerFactory.Instance);

            return mappingConfig;
        }
    }
}