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
    public class GetCompanyController : Controller
    {
        private readonly TravellerContext _travellerContext;
        private readonly IMapper _mapper;

        public GetCompanyController(TravellerContext travellerContext, AutoMapper.IMapper mapper)
        {
            _travellerContext = travellerContext;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetCompanies()
        {
            List<Company> list = new List<Company>();
            if (_travellerContext.Companies.Count() > 0)
            {
                list = _travellerContext.Companies
                      .Include(c => c.Traveller).
                  OrderBy(p => p.Id).ToList();
                return Ok(_mapper.Map<IEnumerable<CompanyDto>>(list));
            }
   
            else
            {
                return NotFound();
            }
        }


        [HttpGet("{CompanyID}")]
        public ActionResult<Company> GetCompany(int CompanyID)
        {

            var company = _travellerContext.Companies
                 .Include(c => c.Traveller)
                .FirstOrDefault(c => c.Id == CompanyID);

            if (company == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<CompanyDto>(company));
        }
    }
}
