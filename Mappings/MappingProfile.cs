using AutoMapper;
using BackendLibrosApi.DTOs;
using BackendLibrosApi.Models;

namespace BackendLibrosApi.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Mapeo Entidad a Response DTO
            CreateMap<Libro, LibroResponseDTO>();

            // Mapeo Create DTO a Entidad
            CreateMap<LibroCreateDTO, Libro>();
        }
    }
}
