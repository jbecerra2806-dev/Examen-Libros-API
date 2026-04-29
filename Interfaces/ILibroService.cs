using BackendLibrosApi.DTOs;
using BackendLibrosApi.Wrappers;

namespace BackendLibrosApi.Interfaces
{
    public interface ILibroService
    {
        Task<ApiResponse<PagedResponse<LibroResponseDTO>>> ObtenerTodosAsync(string search, int pageNumber, int pageSize);
        Task<ApiResponse<LibroResponseDTO>> ObtenerPorIdAsync(int id);
        Task<ApiResponse<LibroResponseDTO>> CrearAsync(LibroCreateDTO libroDto);
        Task<ApiResponse<bool>> ActualizarAsync(int id, LibroCreateDTO libroDto);
        Task<ApiResponse<bool>> EliminarAsync(int id);
    }
}
