# Getting Started Guide

## Prerequisites

- .NET 10 SDK installed
- PostgreSQL 12+ installed and running
- Visual Studio 2026 or VS Code with C# extension
- Postman or curl for API testing (optional)

---

## Step 1: Database Setup

### 1.1 Create Database
```bash
# Connect to PostgreSQL
psql -U postgres -h localhost

# Create database
CREATE DATABASE pw_database;

# Connect to new database
\c pw_database
```

### 1.2 Create Schema and Tables

Copy and execute all SQL from `DATABASE_SCHEMA.md`:

```bash
# If using file
psql -U postgres -h localhost pw_database -f DATABASE_SCHEMA.md

# Or paste SQL directly in psql prompt
```

### 1.3 Verify Tables Created
```sql
\dt
```

You should see:
- artworks
- artwork_translations
- exhibitions
- ticket_tiers
- exhibition_slots
- souvenirs

### 1.4 Insert Sample Data

From `DATABASE_SCHEMA.md`, execute the sample data section.

---

## Step 2: Project Configuration

### 2.1 Update Connection String

Edit `PW.WebApi/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=5432;Database=pw_database;User Id=postgres;Password=YOUR_PASSWORD;"
  },
  "FrontendApiKey": "your-secure-api-key-here",
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

Replace:
- `YOUR_PASSWORD` with your PostgreSQL password
- `your-secure-api-key-here` with a secure key

### 2.2 Create appsettings files if missing

```bash
# In PW.WebApi directory
touch appsettings.json
touch appsettings.Development.json
```

---

## Step 3: Build Solution

### Option A: Visual Studio
```
1. Open PW.sln in Visual Studio 2026
2. Build → Build Solution (Ctrl+Shift+B)
3. Wait for build to complete
```

### Option B: Command Line
```bash
cd C:\Users\Gabriele\source\repos\PW\
dotnet clean
dotnet build
```

Expected output:
```
Build succeeded. 0 Warning(s)
```

---

## Step 4: Run Application

### Option A: Visual Studio
```
1. Set PW.WebApi as startup project
2. Press F5 (Start Debugging)
3. Application launches at https://localhost:7036
```

### Option B: Command Line
```bash
cd PW.WebApi
dotnet run
```

Expected output:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7036
```

---

## Step 5: Test Endpoints

### Test 1: Get Artworks List
```bash
curl http://localhost:7036/api/v1/artworks \
  -H "Accept-Language: it" \
  -H "Content-Type: application/json"
```

Expected response:
```json
[
  {
    "id": 1,
    "archiveId": "RD-0001",
    "title": "La prima amante",
    "year": 1933,
    "isOriginal": true,
    "imageUrl": "https://localhost:7036/images/archive/rd-0001.jpg",
    "description": "Una fotografia...",
    "isFallback": false
  }
]
```

### Test 2: Get Artwork Detail
```bash
curl http://localhost:7036/api/v1/artworks/1 \
  -H "Accept-Language: it" \
  -H "Content-Type: application/json"
```

### Test 3: Get Exhibition with Tiers
```bash
curl http://localhost:7036/api/v1/exhibitions/1 \
  -H "Content-Type: application/json"
```

### Test 4: Get Available Slots
```bash
curl "http://localhost:7036/api/v1/exhibitions/1/slots?date=2026-04-15" \
  -H "Content-Type: application/json"
```

### Test 5: Get Souvenir
```bash
curl http://localhost:7036/api/v1/souvenirs/sov_print_001 \
  -H "Content-Type: application/json"
```

### Test 6: Invalid Date (should return 400)
```bash
curl "http://localhost:7036/api/v1/exhibitions/1/slots?date=invalid-date" \
  -H "Content-Type: application/json"
```

Expected response: `400 Bad Request`

---

## Step 6: Test with Postman

### Import Collection
1. Open Postman
2. Create new Collection: "PW API"
3. Create requests:

#### GET Artworks
- Method: GET
- URL: `{{base_url}}/api/v1/artworks`
- Headers:
  - Accept-Language: it
  - Content-Type: application/json

#### GET Artwork Detail
- Method: GET
- URL: `{{base_url}}/api/v1/artworks/1`
- Headers:
  - Accept-Language: it
  - Content-Type: application/json

#### GET Exhibition
- Method: GET
- URL: `{{base_url}}/api/v1/exhibitions/1`

#### GET Slots
- Method: GET
- URL: `{{base_url}}/api/v1/exhibitions/1/slots?date=2026-04-15`

#### GET Souvenir
- Method: GET
- URL: `{{base_url}}/api/v1/souvenirs/sov_print_001`

### Set Environment Variable
Add to Postman Environment:
```
base_url = https://localhost:7036
```

---

## Step 7: Troubleshooting

### Issue: "Connection refused" error
```
Solution:
1. Verify PostgreSQL is running
2. Check connection string in appsettings.json
3. Verify database name is correct
```

### Issue: "Table does not exist" error
```
Solution:
1. Verify all tables created with \dt in psql
2. Re-run DATABASE_SCHEMA.md SQL
3. Check database name in connection string
```

### Issue: "401 Unauthorized" on image endpoint
```
Solution:
1. Add X-API-KEY header with value from appsettings.json
2. Verify FrontendApiKey is set in configuration
```

### Issue: Build fails with "CS0246: namespace not found"
```
Solution:
1. Ensure all using statements are present
2. Clean and rebuild: dotnet clean && dotnet build
3. Check for typos in namespaces
```

### Issue: Date validation returning 400
```
Solution:
1. Use format YYYY-MM-DD (e.g., 2026-04-15)
2. Ensure date is valid (check calendar)
3. Check query parameter syntax: ?date=...
```

---

## Step 8: Development Workflow

### Build and Run
```bash
dotnet build          # Build solution
dotnet run           # Run application
dotnet test          # Run tests (if added)
```

### Watch Mode (Auto-reload)
```bash
dotnet watch run     # Auto-rebuild on changes
```

### Entity Framework (if using EF Core later)
```bash
dotnet ef migrations add "MigrationName"
dotnet ef database update
```

---

## Step 9: API Documentation

### Access Swagger/OpenAPI
```
https://localhost:7036/openapi/v1.json
```

### View Swagger UI
```
https://localhost:7036/swagger/index.html
```

---

## Step 10: Production Deployment

### Build for Release
```bash
dotnet publish -c Release -o ./publish
```

### Docker (if using Docker)
```bash
docker build -t pw-api .
docker run -p 80:80 pw-api
```

### Azure Deployment
```bash
az deployment group create \
  --resource-group myResourceGroup \
  --template-file azuredeploy.json
```

---

## Common Commands

```bash
# Build
dotnet build

# Run
dotnet run

# Clean
dotnet clean

# Test
dotnet test

# Publish
dotnet publish -c Release

# Watch
dotnet watch run

# Restore packages
dotnet restore
```

---

## Verification Checklist

- [ ] PostgreSQL running
- [ ] Database created: `pw_database`
- [ ] Tables created (6 tables)
- [ ] Sample data inserted
- [ ] Connection string updated
- [ ] Project builds successfully
- [ ] Application starts without errors
- [ ] Can call GET /api/v1/artworks
- [ ] Can call GET /api/v1/exhibitions/1
- [ ] Can call GET /api/v1/exhibitions/1/slots?date=2026-04-15
- [ ] Can call GET /api/v1/souvenirs/sov_print_001
- [ ] Language fallback working (Accept-Language header)
- [ ] Image URLs properly formatted

---

## Support Resources

- **API Documentation:** `API_ROUTES.md`
- **Database Schema:** `DATABASE_SCHEMA.md`
- **Quick Reference:** `QUICK_REFERENCE.md`
- **Project Structure:** `FILE_STRUCTURE.md`
- **Implementation Details:** `IMPLEMENTATION_SUMMARY.md`

---

## Next Steps

1. ✅ Setup database
2. ✅ Configure connection string
3. ✅ Build solution
4. ✅ Run application
5. ✅ Test endpoints
6. ✅ Integrate with frontend
7. ✅ Deploy to production

---

## Getting Help

If you encounter issues:

1. **Check logs** - Application logs show detailed errors
2. **Verify connection** - Test with: `psql -U postgres pw_database`
3. **Check port** - Default is 7036, verify not in use
4. **Review docs** - See documentation files for detailed info
5. **Rebuild clean** - `dotnet clean && dotnet build`

---

**You're all set! Happy coding! 🚀**
