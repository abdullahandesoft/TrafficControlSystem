using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrafficControlSystem.Models;

//Creating this file to handle the database operations here instead of doing in the controller
namespace TrafficControlSystem.Data
{
    public class RegionPoleRepository
    {
        private readonly TrafficControlDbContext _context;
        public RegionPoleRepository(TrafficControlDbContext context)
        {
            _context = context;
        }
        //Get PolesCount By Region 
        public async Task<List<RegionPoleCountDto>> GetPolesCount()
        {
            return await _context.RegionPoleCounts
                .FromSqlRaw("EXEC getPoleCountByRegion")
                .ToListAsync();

            
        }
    }
}
