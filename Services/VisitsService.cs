using Kol.Data;
using Kol.DTOs;
using Kol.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kol.Services
{
    public class VisitsService : IVisitsService
    {
        private readonly AppDbContext _dbContext;

        public VisitsService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task CreateAsync(VisitCreateDTO dto)
        {
            throw new NotImplementedException();
        }

        public async Task<VisitDTO> GetVisitByIdAsync(int id)
        {
            var visit = await _dbContext.Visits.Select(v => new VisitDTO
            {
                Date = v.Date,
                Client = new ClientInfoDTO
                {
                    FirstName = v.Client.FirstName,
                    LastName = v.Client.LastName,
                    DateOfBirth = v.Client.BirthDate
                },
                Mechanic = new MechanicInfoDTO
                {
                    Id = v.Mechanic.Id,
                    LicenceNumber = v.Mechanic.LicenceNumber,
                },
                VisitServices = v.Visits.Select(s => new VisitServiceDTO
                {
                    Name = s.Service.Name,
                    ServiceFee = s.ServiceFee
                }).ToList()
            }).FirstOrDefaultAsync();

            if (visit == null)
            {
                throw new NotFoundException();
            }
            return visit;
        }
    }
}
