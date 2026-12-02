using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1_Microsoft_club.Domain
{
    public class Doctor
    {

        
        public int Id { get; set; } // primary key by convention

        public string Name { get; set; } = string.Empty;

        public string Specialization { get; set; } = string.Empty;

    }
}
