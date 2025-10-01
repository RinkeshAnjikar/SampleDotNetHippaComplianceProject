
using System;

namespace Domain.Entities
{
    public class Patient
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? SSN { get; set; } // Highly sensitive - intentionally present
        public string? Email { get; set; }
        public string? Notes { get; set; }
    }

    public interface IPatientRepository
    {
        void Add(Patient p);
        System.Collections.Generic.IEnumerable<Patient> GetAll();
    }
}
