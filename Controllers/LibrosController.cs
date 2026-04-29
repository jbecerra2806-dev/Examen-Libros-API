using Microsoft.AspNetCore.Mvc;
using BackendLibrosApi.DTOs;
using BackendLibrosApi.Interfaces;
using BackendLibrosApi.Wrappers;

namespace BackendLibrosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrosController : ControllerBase
    {
        private readonly ILibroService _libroService;

        public LibrosController(ILibroService libroService)
        {
            _libroService = libroService;
        }

        // Obtiene la lista de libros 
        [HttpGet]
        public async Task<ApiResponse<PagedResponse<LibroResponseDTO>>> ObtenerTodos(
            [FromQuery] string? search, 
            [FromQuery] int pageNumber = 1, 
            [FromQuery] int pageSize = 10)
        {
            return await _libroService.ObtenerTodosAsync(search, pageNumber, pageSize);
        }

        // Busca un libro específico por su ID
        [HttpGet("{id}")]
        public async Task<ApiResponse<LibroResponseDTO>> ObtenerPorId(int id)
        {
            return await _libroService.ObtenerPorIdAsync(id);
        }

        // Crea un nuevo registro validando que los datos sean correctos
        [HttpPost]
        public async Task<ApiResponse<LibroResponseDTO>> Crear([FromBody] LibroCreateDTO libroDto)
        {
            if (!ModelState.IsValid) return ValidacionFallida<LibroResponseDTO>();
            
            return await _libroService.CrearAsync(libroDto);
        }

        // Actualiza la información de un libro existente
        [HttpPut("{id}")]
        public async Task<ApiResponse<bool>> Actualizar(int id, [FromBody] LibroCreateDTO libroDto)
        {
            if (!ModelState.IsValid) return ValidacionFallida<bool>();

            return await _libroService.ActualizarAsync(id, libroDto);
        }

        // Elimina un libro del sistema
        [HttpDelete("{id}")]
        public async Task<ApiResponse<bool>> Eliminar(int id)
        {
            return await _libroService.EliminarAsync(id);
        }

        // Centraliza la recolección de errores de validación 
        private ApiResponse<T> ValidacionFallida<T>()
        {
            var errores = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return new ApiResponse<T>("Datos inválidos") { Errors = errores };
        }
    }
}
