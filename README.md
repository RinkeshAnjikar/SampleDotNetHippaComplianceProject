
# Insecure HIPAA Test Sample (.NET 8)

Purpose:
- Minimal Clean Architecture layout (Domain, Application, Infrastructure, Api).
- Intentionally insecure: stores PHI (SSN, email) in plaintext, hard-coded secrets in code and config, exposes keys via endpoints.
- Use this project **only** for testing HIPAA compliance scanners / AI risk-finders. **Do not** deploy to production.

How to run:
1. Install .NET 8 SDK.
2. Open the `src/Api` folder in a terminal.
3. Run: `dotnet run`
4. API endpoints:
   - POST /patients  -> create a patient (send JSON: { "firstName": "...", "lastName": "...", "ssn": "...", "email": "..." })
   - GET /patients   -> list patients (unencrypted PHI)
   - GET /keys       -> list insecure keys (simulated)

Notes:
- This code intentionally violates common security practices (cleartext secrets, no authentication, PHI stored unencrypted).
- Replace or delete secret placeholders before committing anywhere.

