using Kol.DTOs;

namespace Kol.Services
{
    public interface IVisitsService
    {
        Task<VisitDTO> GetVisitByIdAsync(int id);
        Task CreateAsync(VisitCreateDTO dto);
    }
}
