
using TaroTime.Application.DTOs;

namespace TaroTime.Application.Interfaces.Services

{
    public interface IProductService
    {
        Task<IReadOnlyList<GetProductItemDto>> GetAllAsync(int page, int take);
        Task<GetProductDto> GetByIdAsync(int id);
    }
}
