using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Data;
using NZWalks.API.Models.Domine;
using NZWalks.API.Models.Dtos;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly ApplicationDbContext dbcontext;
        public RegionsController(ApplicationDbContext dbContext) {
            dbcontext =dbContext;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            // Get Data from Database -Domine models
            var regions = dbcontext.Regions.ToList();
            //Map Domine Mode's to DTOs
            var regionsDto = new List<RegionDto>();

            foreach (var region in regions)
            {
                regionsDto.Add(new RegionDto()
                {
                    Id = region.Id,
                    Code = region.Code,
                    Name = region.Name,
                    RegionImageUrl = region.RegionImageUrl,
                });
            }


            //var regions = new List<Region>
            //{
            //    new Region
            //    {
            //        Id= Guid.NewGuid(),
            //        Name="Aukland Region",
            //        Code="AKL",
            //        RegionImageUrl="https://www.pexels.com/video/aerial-view-of-hot-air-balloon-over-cappadocia-38326544/"
            //    },
            //    new Region
            //    {
            //        Id= Guid.NewGuid(),
            //        Name="Wellington Region",
            //        Code="WLG",
            //        RegionImageUrl="https://www.pexels.com/photo/restaurant-table-with-chairs-under-an-umbrella-standing-near-the-sea-15511297/"
            //    }
            //};
            
           // return Ok(regions);
          //Return DTO
           return Ok(regionsDto);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetById([FromRoute]Guid id)
        {
            //var region= dbcontext.Regions.Find(id);
            // var region= dbcontext.Regions.Where(x=>x.Id==id).FirstOrDefault();
            //Get Region Domine model from Database
            var region = dbcontext.Regions.FirstOrDefault(x => x.Id == id);

            if (region == null)
            {
                return NotFound();
            }
            //Map /Convert Region Domine model to Region DTO

            var regionsDto = new RegionDto
            {
                Id = region.Id,
                Code = region.Code,
                Name = region.Name,
                RegionImageUrl = region.RegionImageUrl,
            };

            // Return Dto back to client
            //return Ok(region);
            return Ok(regionsDto);
        }

        //Post to create new region
        [HttpPost]
        public IActionResult Create([FromBody] AddRegionReqDto addRegionReqDto)
        {
            //Map or convert to DTO to Domine model
            var regionDomainModel = new Region
            {
                Code = addRegionReqDto.Code,
                Name = addRegionReqDto.Name,
                RegionImageUrl = addRegionReqDto.RegionImageUrl
            };
            //use Domine model to create region
            dbcontext.Regions.Add(regionDomainModel);
            dbcontext.SaveChanges();

            // Map Domine model back to DTO
            var regionDto = new RegionDto
            {
                Id = regionDomainModel.Id,
                Code = regionDomainModel.Code,
                Name = regionDomainModel.Name,
                RegionImageUrl = regionDomainModel.RegionImageUrl,
            };

            return CreatedAtAction(nameof(GetById), new { id = regionDto.Id }, regionDto);
        }
    }
}
