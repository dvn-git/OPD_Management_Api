using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OPD_Management_Api.Data;
using OPD_Management_Api.DTOs;

namespace OPD_Management_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public DoctorsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<DoctorResponseDto>>> GetAll()
        {
            var doctors = await _context.Doctors
                .AsNoTracking()
                .OrderBy(d => d.DoctorName)
                .Select(d => new DoctorResponseDto
                {
                    DoctorId = d.DoctorId,
                    DoctorName = d.DoctorName,
                    Specialization = d.Specialization,
                    Qualification = d.Qualification,
                    MobileNo = d.MobileNo,
                    DoctorFee = d.DoctorFee,
                    Status = d.Status,
                    HasPhoto = d.Photo != null
                })
                .ToListAsync();

            return Ok(doctors);
        }
    }
}

