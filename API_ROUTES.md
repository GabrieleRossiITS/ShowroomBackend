# API Routes & Contract

## Base URL
- Production: `/api/v1`
- Development: `http://localhost:PORT/api/v1`

## Authentication
- API Key via Header: `X-API-KEY` (for image endpoint only)
- Language Support: `Accept-Language` header (e.g., `it`, `fr`, `en`)

---

## Artworks Endpoints

### GET `/api/v1/artworks`
**Description:** Get list of artworks for gallery display

**Headers:**
```
Accept-Language: it  (optional, defaults to 'en')
```

**Response (200 OK):**
```json
[
    {
        "id": 1,
        "archiveId": "RD-0001",
        "title": "La première maîtresse",
        "year": 1933,
        "isOriginal": true,
        "imageUrl": "http://localhost:7036/images/archive/rd-0001.jpg",
        "description": "Breve descrizione...",
        "isFallback": false
    }
]
```

**Error Responses:**
- `404 Not Found` - No artworks available

---

### GET `/api/v1/artworks/{id}`
**Description:** Get detailed artwork information with technical & context data

**Parameters:**
- `id` (int, required) - Artwork ID

**Headers:**
```
Accept-Language: it  (optional, defaults to 'en')
```

**Response (200 OK):**
```json
{
    "archiveId": "RD-0001",
    "title": "La première maîtresse",
    "year": 1933,
    "isOriginal": true,
    "imageUrl": "http://localhost:7036/images/archive/rd-0001.jpg",
    "description": "Descrizione completa tradotta...",
    "context": {
        "location": "Scuola elementare, Parigi",
        "historicalPeriod": "Primi Reportage"
    },
    "technicalInfo": {
        "support": "Stampa vintage alla gelatina",
        "camera": "Rolleiflex Standard",
        "dimensions": "24 x 30 cm"
    }
}
```

**Error Responses:**
- `404 Not Found` - Artwork not found

---

## Exhibitions Endpoints

### GET `/api/v1/exhibitions/{id}`
**Description:** Get exhibition details with ticket pricing tiers

**Parameters:**
- `id` (int, required) - Exhibition ID

**Response (200 OK):**
```json
{
    "id": 101,
    "title": "Robert Doisneau: Paris",
    "location": "Galerie de la Photographie, Parigi",
    "mapsUrl": "https://maps.google.com/...",
    "status": "ongoing",
    "startDate": "2026-04-01T00:00:00",
    "endDate": "2026-06-30T00:00:00",
    "description": "Una mostra dedicata...",
    "ticketTiers": [
        {
            "id": "std_01",
            "name": "Entrée Standard",
            "price": 18.00
        },
        {
            "id": "red_01",
            "name": "Tarif Réduit",
            "price": 12.00
        }
    ]
}
```

**Error Responses:**
- `404 Not Found` - Exhibition not found

---

### GET `/api/v1/exhibitions/{id}/slots`
**Description:** Get available time slots for a specific exhibition date

**Parameters:**
- `id` (int, required) - Exhibition ID
- `date` (string, required, query param) - Date in format `YYYY-MM-DD`

**Example Request:**
```
GET /api/v1/exhibitions/101/slots?date=2026-04-15
```

**Response (200 OK):**
```json
{
    "requestedDate": "2026-04-15",
    "slots": [
        {
            "time": "10:00",
            "remainingTickets": 15,
            "isAvailable": true
        },
        {
            "time": "14:00",
            "remainingTickets": 8,
            "isAvailable": true
        },
        {
            "time": "19:00",
            "remainingTickets": 0,
            "isAvailable": false
        }
    ]
}
```

**Error Responses:**
- `404 Not Found` - Exhibition not found
- `400 Bad Request` - Invalid date format

---

## Souvenirs Endpoints

### GET `/api/v1/souvenirs/{id}`
**Description:** Get souvenir product details with specifications

**Parameters:**
- `id` (string, required) - Souvenir ID (e.g., `sov_print_001`)

**Response (200 OK):**
```json
{
    "id": "sov_print_001",
    "name": "Le Baiser de l'Hôtel de Ville (Large Print)",
    "category": "STAMPE",
    "price": 45.00,
    "inventory": {
        "inStock": true,
        "quantityAvailable": 12
    },
    "images": [
        "http://localhost:7036/images/shop/main.jpg",
        "http://localhost:7036/images/shop/detail.jpg"
    ],
    "shortDescription": "Premium print on fine art paper",
    "specifications": {
        "Dimensioni": "50 x 70 cm",
        "Materiale": "Carta Fine Art",
        "Cornice": "Legno naturale"
    },
    "relatedItems": [1, 2, 3, 4, 5]
}
```

**Error Responses:**
- `404 Not Found` - Souvenir not found

---

## Image Serving Endpoint

### GET `/api/images/{filename}`
**Description:** Serve images from local Images directory

**Parameters:**
- `filename` (string, required) - Image filename

**Headers (Required):**
```
X-API-KEY: your-api-key
```

**Response (200 OK):**
- Returns file with appropriate Content-Type

**Error Responses:**
- `401 Unauthorized` - Missing or invalid API key
- `404 Not Found` - Image file not found

---

## Common Response Headers
```
Content-Type: application/json; charset=utf-8
Access-Control-Allow-Origin: http://localhost:3000
```

## Language Fallback Behavior

When `Accept-Language` header is provided:
1. Try to fetch content in requested language
2. If translation doesn't exist, return English content
3. Set `isFallback: true` flag in response

Example languages supported: `it`, `fr`, `en`, `de`, `es`, `pt`, `ja`

## Error Response Format

All errors return JSON:
```json
{
    "error": "Not Found",
    "message": "The requested resource was not found"
}
```

Or with validation errors:
```json
{
    "errors": {
        "date": ["Invalid date format. Use YYYY-MM-DD"]
    }
}
```
