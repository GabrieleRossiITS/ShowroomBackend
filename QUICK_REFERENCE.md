# Quick Reference Guide

## What Was Implemented

✅ **Complete REST API following the backend format specification**

### Files Created/Modified:

#### Models (PW.Models)
- ✅ `Exhibition.cs` - Updated with TicketTier support
- ✅ `Artwork.cs` - Refactored for API spec (added ArtworkDetail, TechnicalInfo, Context)
- ✅ `Souvenir.cs` - NEW, with JSONB support
- `Coordinates.cs` - Kept but not used (coordinates removed from Exhibition)

#### Endpoints (PW.WebApi/Endpoints)
- ✅ `ArtworksEndpoints.cs` - GET /api/v1/artworks, GET /api/v1/artworks/{id}
- ✅ `ExhibitionsEndpoints.cs` - GET /api/v1/exhibitions/{id}, GET /api/v1/exhibitions/{id}/slots
- ✅ `SouvenirsEndpoints.cs` - NEW, GET /api/v1/souvenirs/{id}

#### Services (PW.WebApi/Services)
- ✅ `IArtworksServices.cs` - Updated interface
- ✅ `ArtworksServices.cs` - Implemented with multilingual support
- ✅ `IExhibitionsServices.cs` - Updated interface  
- ✅ `ExhibitionsServices.cs` - Implemented with ticket tiers & slots
- ✅ `ISouvenirsServices.cs` - NEW interface
- ✅ `SouvenirsServices.cs` - NEW implementation with JSON parsing

#### Configuration
- ✅ `Program.cs` - Registered new services and endpoints

#### Documentation
- ✅ `IMPLEMENTATION_SUMMARY.md` - Overview of implementation
- ✅ `API_ROUTES.md` - Complete API contract
- ✅ `DATABASE_SCHEMA.md` - PostgreSQL schema

---

## Key Features

### 1. Multilingual Support (i18n)
```csharp
// Automatic language handling via Accept-Language header
var lang = context.Request.Headers["Accept-Language"].FirstOrDefault() ?? "en";
var items = await service.GetArtworksAsync(lang);
```

### 2. JSONB Support for Flexible Data
```csharp
// Souvenirs specifications stored as JSONB
Dictionary<string, object> specs = JsonSerializer.Deserialize<Dictionary<string, object>>(...)
```

### 3. Proper Error Handling
```csharp
// Typed results with proper HTTP status codes
return item is null ? TypedResults.NotFound() : TypedResults.Ok(item);
```

### 4. Query Parameter Validation
```csharp
// Date validation for slots endpoint
if (!DateTime.TryParse(date, out var requestedDate))
    return TypedResults.BadRequest();
```

### 5. URL Path Injection
```csharp
// Automatic base URL injection for image paths
var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
item.ImageUrl = $"{baseUrl}{item.ImageUrl}";
```

---

## Testing Checklist

### Before Testing
- [ ] Create PostgreSQL database
- [ ] Run schema creation scripts from `DATABASE_SCHEMA.md`
- [ ] Insert sample data
- [ ] Update connection string in `appsettings.json`

### API Testing
```bash
# List artworks
curl http://localhost:7036/api/v1/artworks \
  -H "Accept-Language: it"

# Get artwork detail
curl http://localhost:7036/api/v1/artworks/1 \
  -H "Accept-Language: it"

# Get exhibition
curl http://localhost:7036/api/v1/exhibitions/101

# Get available slots
curl "http://localhost:7036/api/v1/exhibitions/101/slots?date=2026-04-15"

# Get souvenir
curl http://localhost:7036/api/v1/souvenirs/sov_print_001
```

---

## Architecture Pattern

**Layer Architecture:**
```
Routes (Endpoints) 
    ↓
Services (Business Logic)
    ↓
Database (Dapper + PostgreSQL)
```

**Language Flow:**
```
Accept-Language Header
    ↓
Service Method with Language Parameter
    ↓
SQL Query with LEFT JOIN on translations
    ↓
Fallback to English if translation missing
    ↓
Set isFallback flag in response
```

---

## Connection String Configuration

In `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=5432;Database=pw_database;User Id=postgres;Password=your_password;"
  },
  "FrontendApiKey": "your-api-key-for-images"
}
```

---

## Supported Languages

The system supports multilingual content. Add more languages by:
1. Adding new rows to `artwork_translations` table
2. Using the appropriate `language_code` (e.g., 'it', 'fr', 'en', 'de', 'es', 'pt', 'ja')
3. Client sends `Accept-Language: xx` header

If translation missing → defaults to English with `isFallback: true`

---

## Next Steps for Production

1. **Database Setup**
   - Create PostgreSQL database
   - Execute `DATABASE_SCHEMA.md` scripts
   - Load sample data

2. **Configuration**
   - Update `appsettings.json` with real connection strings
   - Set `FrontendApiKey` for image security
   - Configure CORS origins

3. **Testing**
   - Unit tests for services
   - Integration tests for endpoints
   - Load testing for slot availability

4. **Deployment**
   - Docker containerization (existing Dockerfile?)
   - API versioning strategy
   - Rate limiting for public endpoints

5. **Monitoring**
   - Add logging (Serilog, etc.)
   - Performance monitoring
   - Error tracking

---

## File Dependencies

```
Program.cs
  ├── Services/
  │   ├── IArtworksServices + ArtworksServices
  │   ├── IExhibitionsServices + ExhibitionsServices
  │   └── ISouvenirsServices + SouvenirsServices
  │
  └── Endpoints/
      ├── ArtworksEndpoints
      ├── ExhibitionsEndpoints
      └── SouvenirsEndpoints

Models/
  ├── Artwork + ArtworkDetail + ArtworkContext + TechnicalInfo
  ├── Exhibition + TicketTier + TimeSlot + SlotResponse
  └── Souvenir + SouvenirInventory
```

---

## Security Notes

✅ **SQL Injection Prevention:** All queries use Dapper parameterized queries
```csharp
new { Language = language, Id = id }  // NOT string concatenation
```

✅ **CORS Protection:** Only allows frontend origin
```csharp
.WithOrigins("http://localhost:3000")
```

✅ **API Key Protection:** Image endpoint requires X-API-KEY header

✅ **Input Validation:** Date format validation for slots endpoint

---

## Build Status

✅ **Solution builds successfully**

All compilation errors resolved. Ready for:
- Database schema creation
- Local testing with real data
- Integration with frontend
