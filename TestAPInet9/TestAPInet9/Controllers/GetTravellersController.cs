using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TestAPInet9.DbContexts;
using TestAPInet9.Entity;
using TestAPInet9.Models;

namespace TestAPInet9.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GetTravellersController : Controller
    {
        private readonly TravellerContext _travellerContext;
        private readonly IMapper _mapper;

        public GetTravellersController(TravellerContext travellerContext, AutoMapper.IMapper mapper)
        {
            _travellerContext = travellerContext;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetTravellers()
        {  
            List<Traveller> list = new List<Traveller>(); 

            if (_travellerContext.Travellers.Count() > 0)
            {
                list = _travellerContext.Travellers.
                  OrderBy(p => p.Id).ToList();

                return Ok(_mapper.Map<IEnumerable<TravellerDto>>(list)); 
            }
            else
            {
                return NotFound();
            }
            
        }

        [HttpGet("{TravellerID}")]
        public ActionResult<TravellerDto> GetTraveller(int TravellerID)
        {

            var traveller = _travellerContext.Travellers.FirstOrDefault(c => c.Id == TravellerID);

            if (traveller == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<TravellerDto>(traveller));
        }  
    }
}
