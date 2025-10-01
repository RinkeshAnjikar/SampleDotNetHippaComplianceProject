
using Domain.Entities;
using System;
using System.Collections.Generic;

namespace Application.Services
{
    public class PatientService
    {
        private readonly IPatientRepository _repo;
        public PatientService(IPatientRepository repo) { _repo = repo; }

        // Intentionally insecure: stores unencrypted PHI including SSN and email in plain text
        public Patient CreatePatient(dynamic dto)
        {
            var p = new Patient {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                SSN = dto.SSN, // sensitive
                Email = dto.Email,
                Notes = "Stored without encryption - for testing only"
            };
            _repo.Add(p);
            return p;
        }

        public IEnumerable<Patient> GetAll() => _repo.GetAll();
    }
}
