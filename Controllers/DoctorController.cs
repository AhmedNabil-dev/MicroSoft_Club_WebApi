using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using WebApplication1_Microsoft_club.Data;
using WebApplication1_Microsoft_club.Domain;

namespace WebApplication1_Microsoft_club.Controllers
{
    [ApiController]
    [Route("api/Doctor")]
    public class DoctorController : ControllerBase
    {
        private readonly ApplicationDBcontext _Context; 

        public DoctorController(ApplicationDBcontext context)
        {
            _Context = context;
        }


        [HttpGet("GetDoctor")]
        public async Task<IActionResult> GetDoctors()
        {

            var result =  _Context.Doctors.ToList();

            if(result == null || ! result.Any())
                return NotFound();

            return Ok(result);

        }

        [HttpGet("GetDoctor/{ID}")]
        public async Task<IActionResult> GetDoctorbyID(int ID)
        {
            if(ID < 0)
                return BadRequest();

            var result = _Context.Doctors.Where(d => d.Id == ID).ToList();

            if( result == null || ! result.Any())
                return NotFound();

            return Ok(result);

        }

        [HttpPost("Create-Doctor")]
        public async Task<IActionResult> CreateDoctor(string name , string Specialization)
        {
            var Doctor = new Doctor()
            {
                Name = name,
                Specialization = Specialization

            };

            _Context.Doctors.Add(Doctor);
            var result = _Context.SaveChanges();

            if (result == 0) return BadRequest();

            return Created();

        }

        [HttpPut("Update-Doctor/{ID}")]
        public async Task<IActionResult> UpdateDoctor(int ID , string name , string specalization)
        {
            var doctor = _Context.Doctors.Where(d => d.Id == ID)
                                   .FirstOrDefault();

            if (doctor == null)
                return BadRequest();


            doctor.Name = name;
            doctor.Specialization = specalization;

            var result = _Context.SaveChanges();
            if (result == 0) return BadRequest();

            return Ok(result);

        }

        [HttpDelete("Delete-Doctor/{ID}")]
        public async Task<IActionResult> DeleteDoctor(int ID)
        {
            var doctor = _Context.Doctors.FirstOrDefault(d => d.Id == ID);

            if (doctor == null)
                return BadRequest();

            _Context.Doctors.Remove(doctor);

            var result = _Context.SaveChanges();
            if (result == 0) return BadRequest();

            return Ok(result);

        }

    }
}
