using AutoMapper;
using BackendLibrosApi.DTOs;
using BackendLibrosApi.Interfaces;
using BackendLibrosApi.Models;
using BackendLibrosApi.Repositories;
using BackendLibrosApi.Wrappers;
using Microsoft.EntityFrameworkCore;

namespace BackendLibrosApi.Services
{
    /**
     * Lógica de negocio.
     * Aquí procesamos los datos antes de guardarlos o devolverlos.
     */
    public class LibroService : ILibroService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public LibroService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // Lógica de filtrado y paginación del lado del servidor 
        public async Task<ApiResponse<PagedResponse<LibroResponseDTO>>> ObtenerTodosAsync(string search, int pageNumber, int pageSize)
        {
            var query = _unitOfWork.Repository<Libro>().GetQueryable();
            
            // Filtramos por múltiples campos si hay un término de búsqueda
            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                query = query.Where(l => l.Nombre.ToLower().Contains(search) || 
                                         l.Autor.ToLower().Contains(search) ||
                                         l.Editorial.ToLower().Contains(search));
            }

            var totalRecords = await query.CountAsync();
            var libros = await query
                .Skip((pageNumber - 1) * pageSize) // Saltamos las páginas anteriores
                .Take(pageSize)                   // Tomamos solo lo que cabe en la página
                .ToListAsync();

            var data = _mapper.Map<IEnumerable<LibroResponseDTO>>(libros);
            var pagedData = new PagedResponse<LibroResponseDTO>(data, pageNumber, pageSize, totalRecords);
            
            return new ApiResponse<PagedResponse<LibroResponseDTO>>(pagedData, "Listado cargado");
        }

        public async Task<ApiResponse<LibroResponseDTO>> ObtenerPorIdAsync(int id)
        {
            var libro = await _unitOfWork.Repository<Libro>().GetByIdAsync(id);
            if (libro == null) return new ApiResponse<LibroResponseDTO>("No se encontró el libro");
                
            return new ApiResponse<LibroResponseDTO>(_mapper.Map<LibroResponseDTO>(libro), "Libro encontrado");
        }

        public async Task<ApiResponse<LibroResponseDTO>> CrearAsync(LibroCreateDTO libroDto)
        {
            var libro = _mapper.Map<Libro>(libroDto);
            await _unitOfWork.Repository<Libro>().AddAsync(libro);
            await _unitOfWork.CompleteAsync(); // Guardado atómico - uso gestor de trasacciones
            
            return new ApiResponse<LibroResponseDTO>(_mapper.Map<LibroResponseDTO>(libro), "Libro registrado con éxito");
        }

        public async Task<ApiResponse<bool>> ActualizarAsync(int id, LibroCreateDTO libroDto)
        {
            var repositorio = _unitOfWork.Repository<Libro>();
            var libroExistente = await repositorio.GetByIdAsync(id);
            if (libroExistente == null) return new ApiResponse<bool>("El libro no existe");

            _mapper.Map(libroDto, libroExistente); // Actualizamos solo los campos necesarios
            repositorio.Update(libroExistente);
            await _unitOfWork.CompleteAsync();
            
            return new ApiResponse<bool>(true, "Actualización exitosa");
        }

        public async Task<ApiResponse<bool>> EliminarAsync(int id)
        {
            var repositorio = _unitOfWork.Repository<Libro>();
            var libro = await repositorio.GetByIdAsync(id);
            if (libro == null) return new ApiResponse<bool>("No se pudo eliminar: el libro no existe");

            repositorio.Remove(libro);
            await _unitOfWork.CompleteAsync();
            
            return new ApiResponse<bool>(true, "Libro eliminado");
        }
    }
}
