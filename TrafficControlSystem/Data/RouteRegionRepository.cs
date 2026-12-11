using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrafficControlSystem.Models;

namespace TrafficControlSystem.Data
{
    public class RouteRegionRepository
    {
        private readonly TrafficControlDbContext _context;
        public RouteRegionRepository(TrafficControlDbContext context)
        {
            _context = context;
        }
        //Get Region by Route 
        public async Task<List<RegionByRouteDTO>> GetRegionByRoute()
        {
            return await _context.RegionByRoute
                .FromSqlRaw("EXEC getRouteByRegion")
                .ToListAsync();
            
        }

    }
}
