# Starling Home – React public accommodation website

Responsive React + TypeScript website built with Next.js App Router. The page is server-rendered by Next.js and hydrates the enquiry interactions on the client.

## Included UI

- Starling Home hero and location summary
- Property surroundings and amenities
- Room cards and monthly pricing
- Unified enquiry form combining room type, budget, natural-language requirements and guest contact details
- Optional natural-language requirement parser
- Responsive desktop/mobile navigation
- Enquiry POST integration with ASP.NET Core API

Room photographs embedded in the supplied Stitch export have been extracted into `public/images/`.

## Run locally

Requirements: Node.js 20.9+ and npm.

```bash
npm install
cp .env.example .env.local
npm run dev
```

Open http://localhost:3000.

## Connect ASP.NET Core API

Set `.env.local`:

```env
NEXT_PUBLIC_API_BASE_URL=https://localhost:7042
```

The public enquiry form sends:

```http
POST /api/enquiries
Content-Type: application/json
```

Example body:

```json
{
  "guestName": "Ananya Menon",
  "phone": "+91 98765 43210",
  "roomType": "Single Study",
  "budgetRange": "₹8,500 – ₹12,000",
  "requirements": "Interested in Single Study; monthly budget ₹8,500 – ₹12,000.",
  "source": "ClassicForm"
}
```

Adapt the DTO or endpoint URL in `components/HomeExperience.tsx` to match your .NET API contract. Enable CORS in ASP.NET Core for the deployed Next.js origin.

## AI integration note

The natural-language requirement field currently contains a lightweight client-side demonstration parser so the UI can be tested without an AI key. Replace `parseRequirements()` with a call to your ASP.NET Core AI endpoint (for example `POST /api/ai/parse-enquiry`). Do not put Gemini/OpenAI API keys in the browser.

## Production build

```bash
npm run build
npm start
```

## Important demo data

The supplied Stitch design contains sample property details, phone number, email address, room prices and availability. These are represented as design/demo content. Replace them with verified business information before publishing.
