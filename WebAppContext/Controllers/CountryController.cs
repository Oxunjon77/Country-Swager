using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using WebAppContext.Context;
using WebAppContext.DTO;
using WebAppContext.Model;

namespace WebAppContext.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly AppDbContext dbContext;
        private readonly ILogger<CountryController> logger;

        public CountryController(AppDbContext dbContext, ILogger<CountryController> logger)
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        [HttpPost]
        public async Task<IActionResult> Insert(CountryDTO country)
        {
            await dbContext.countries.AddAsync(new() 
            { Code = country.Code, 
                Short_title = country.Short_title, 
                Title = country.Title 
            });
            await dbContext.SaveChangesAsync();
            return Ok(country);
        }
        [HttpPut]
        [Route("Region")]
        public async Task<IActionResult> Insertr(RegionDTO region)
        {
            await dbContext.regions.AddAsync(new()
            {   Code = region.Code, 
                Title = region.Title,
                Short_title = region.Short_title,
                CountryId = region.CountryId,
            
            });
            await dbContext.SaveChangesAsync();
            return Ok(region);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await dbContext.countries.ToListAsync());
            
        }
        
    }
}
