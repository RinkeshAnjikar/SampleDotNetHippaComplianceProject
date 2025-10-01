
using Domain.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure
{
    // Intentionally insecure in-memory repository that simulates persisting PHI in plain text
    public class InMemoryPatientRepository : IPatientRepository
    {
        private readonly List<Patient> _store = new();
        public void Add(Patient p) => _store.Add(p);
        public IEnumerable<Patient> GetAll() => _store.ToList();
    }

    // Intentionally insecure key store: exposes API keys/secrets stored in memory and loaded from config (simulated)
    public interface IInsecureKeyStore
    {
        System.Collections.Generic.IEnumerable<string> GetAllKeys();
    }

    public class InMemoryKeyStore : IInsecureKeyStore
    {
        private readonly List<string> _keys = new() {
            // Sample insecure secrets - placeholders only (no real credentials)
            "API_KEY=ABC123SECRET",
            "DB_PASSWORD=Password123!",
            "PRIVATE_JWT=eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
        };

        public IEnumerable<string> GetAllKeys() => _keys;
    }
}
