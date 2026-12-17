# Starling Home ASP.NET Core API

MVP backend: .NET 10, EF Core 10, PostgreSQL/Neon, JWT admin login and optional Gemini enquiry extraction.

## Configure secrets (do not commit them)

Environment templates are provided as `.env.development.example`, `.env.test.example`, `.env.staging.example`, and `.env.production.example`. Copy the matching template to your environment's secret/configuration store and replace every placeholder. ASP.NET Core does not load `.env` files by itself; provide these variables through your shell, container tooling, or hosting platform. The `.env` files are ignored by Git.

Configuration keys use ASP.NET Core's environment-variable format (`__` maps to `:`), for example `ConnectionStrings__Postgres` and `AllowedOrigins__0`.

For local development, use user secrets:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Postgres" "Host=YOUR_NEON_HOST;Database=YOUR_DB;Username=YOUR_USER;Password=YOUR_PASSWORD;SSL Mode=Require"
dotnet user-secrets set "Jwt:Key" "USE_A_RANDOM_SECRET_AT_LEAST_32_CHARACTERS_LONG"
dotnet user-secrets set "Admin:Username" "admin"
dotnet user-secrets set "Admin:Password" "USE_A_STRONG_PASSWORD"
dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY"
```

Configure `AllowedOrigins` with your Next.js origin. For local development it is `http://localhost:3000`.

## Run

```bash
dotnet tool install --global dotnet-ef
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

The API applies migrations at startup and seeds Starling Home plus three sample room types if the accommodation table is empty. Swagger is enabled in Development.

## Endpoints

Public:
- `GET /api/accommodations`
- `GET /api/accommodations/{id}`
- `GET /api/rooms/{roomTypeId}/availability?checkIn=2027-01-01&checkOut=2027-02-01`
- `POST /api/enquiries`
- `GET /api/enquiries/{id}/status`
- `POST /api/ai/parse-enquiry`
- `POST /api/bookings`
- `GET /api/bookings/{id}`

Admin (send `Authorization: Bearer <token>`):
- `POST /api/admin/auth/login`
- `GET /api/admin/enquiries`
- `PUT /api/admin/enquiries/{id}`
- `POST /api/admin/enquiries/{id}/draft-reply` (drafts replies using published room details and knowledge documents)
- `GET /api/admin/bookings`
- `PUT /api/admin/bookings/{id}/confirm`

## React enquiry POST body

```json
{
  "guestName": "Ananya Menon",
  "phone": "+91 98765 43210",
  "email": "ananya@example.com",
  "roomType": "Single Study",
  "budgetRange": "₹8,500 – ₹12,000",
  "requirements": "Single room with a study desk under ₹12,000 from July.",
  "source": "PublicWebsite"
}
```

React can use a same-origin relative path if the reverse proxy routes `/api/*` to this service:

```ts
await fetch("/api/enquiries", {
  method: "POST",
  headers: { "Content-Type": "application/json" },
  body: JSON.stringify(payload)
});
```

## MVP caveats before real commercial use

- Admin credentials are configuration-based for this starter. Replace with ASP.NET Core Identity, password hashing, account lockout and password reset.
- Add rate limiting/CAPTCHA to public enquiry endpoints.
- Add consent/privacy text and retention rules for guest personal data.
- Booking creation uses a Serializable transaction and a capacity check. Add retry handling for PostgreSQL serialization failures and test under concurrent load.
- Pending bookings currently count against capacity indefinitely. Add expiry timestamps and a scheduled expiry worker before enabling public self-service reservations.
- Payment confirmation is manual/admin-only. A browser redirect is never proof of payment.
- `KnowledgeDocuments` is a basic FAQ store; pgvector embeddings/RAG are a later enhancement.
- Sample accommodation data and rent values are demo values. Verify them before publication.
