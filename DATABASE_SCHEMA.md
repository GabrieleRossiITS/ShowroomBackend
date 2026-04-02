# Database Schema

This document describes the PostgreSQL schema needed to support the implemented API.

## Tables

### artworks
Main artworks/archive table

```sql
CREATE TABLE public.artworks (
    id SERIAL PRIMARY KEY,
    archive_id VARCHAR(50) UNIQUE NOT NULL,
    title_en VARCHAR(255) NOT NULL,
    year INT NOT NULL,
    is_original BOOLEAN DEFAULT true,
    image_url VARCHAR(500),
    description_en TEXT,
    location VARCHAR(255),
    historical_period VARCHAR(255),
    support VARCHAR(255),
    camera VARCHAR(255),
    dimensions VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

### artwork_translations
Multilingual content for artworks (i18n)

```sql
CREATE TABLE public.artwork_translations (
    id SERIAL PRIMARY KEY,
    artwork_id INT NOT NULL REFERENCES public.artworks(id) ON DELETE CASCADE,
    language_code VARCHAR(5) NOT NULL,  -- e.g., 'it', 'fr', 'en', 'de', 'es'
    title VARCHAR(255),
    description TEXT,
    location VARCHAR(255),
    historical_period VARCHAR(255),
    support VARCHAR(255),
    camera VARCHAR(255),
    dimensions VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE(artwork_id, language_code)
);

CREATE INDEX idx_artwork_translations_artwork_id ON public.artwork_translations(artwork_id);
CREATE INDEX idx_artwork_translations_language ON public.artwork_translations(language_code);
```

### exhibitions
Exhibition information

```sql
CREATE TABLE public.exhibitions (
    id SERIAL PRIMARY KEY,
    title VARCHAR(255) NOT NULL,
    location VARCHAR(255),
    maps_url VARCHAR(500),
    status VARCHAR(50),  -- 'upcoming', 'ongoing', 'past'
    start_date DATE NOT NULL,
    end_date DATE NOT NULL,
    description TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

### ticket_tiers
Ticket pricing tiers for exhibitions

```sql
CREATE TABLE public.ticket_tiers (
    id VARCHAR(50) PRIMARY KEY,
    exhibition_id INT NOT NULL REFERENCES public.exhibitions(id) ON DELETE CASCADE,
    name VARCHAR(255) NOT NULL,
    price DECIMAL(10, 2) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_ticket_tiers_exhibition_id ON public.ticket_tiers(exhibition_id);
```

### exhibition_slots
Time slots and availability for exhibitions

```sql
CREATE TABLE public.exhibition_slots (
    id SERIAL PRIMARY KEY,
    exhibition_id INT NOT NULL REFERENCES public.exhibitions(id) ON DELETE CASCADE,
    slot_date DATE NOT NULL,
    time_slot TIME NOT NULL,  -- e.g., '10:00:00', '14:00:00'
    remaining_tickets INT NOT NULL,
    is_available BOOLEAN DEFAULT true,
    capacity INT NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE(exhibition_id, slot_date, time_slot)
);

CREATE INDEX idx_exhibition_slots_exhibition_date ON public.exhibition_slots(exhibition_id, slot_date);
```

### souvenirs
E-commerce souvenir products

```sql
CREATE TABLE public.souvenirs (
    id VARCHAR(50) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    category VARCHAR(100),  -- e.g., 'STAMPE', 'LIBRI', 'GADGET'
    price DECIMAL(10, 2) NOT NULL,
    inventory_in_stock BOOLEAN DEFAULT true,
    inventory_quantity INT DEFAULT 0,
    images JSONB,  -- Array of image URLs: ["path1", "path2"]
    short_description TEXT,
    specifications JSONB,  -- Flexible schema: {"Dimensioni": "50x70cm", "Materiale": "Carta"}
    related_items JSONB,  -- Array of related souvenir IDs: [1, 2, 3]
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_souvenirs_category ON public.souvenirs(category);
```

## Sample Data

### artworks
```sql
INSERT INTO public.artworks 
(archive_id, title_en, year, is_original, image_url, description_en, location, historical_period, support, camera, dimensions)
VALUES 
('RD-0001', 'La première maîtresse', 1933, true, '/images/archive/rd-0001.jpg', 
 'A black and white photograph capturing...', 'Scuola elementare, Parigi', 'Primi Reportage',
 'Stampa vintage alla gelatina', 'Rolleiflex Standard', '24 x 30 cm');
```

### artwork_translations
```sql
INSERT INTO public.artwork_translations 
(artwork_id, language_code, title, description)
VALUES 
(1, 'it', 'La prima amante', 'Una fotografia in bianco e nero che cattura...'),
(1, 'fr', 'La première maîtresse', 'Une photographie en noir et blanc qui capture...'),
(1, 'de', 'Die erste Geliebte', 'Ein Schwarzweißfoto, das erfasst...');
```

### exhibitions
```sql
INSERT INTO public.exhibitions 
(title, location, maps_url, status, start_date, end_date, description)
VALUES 
('Robert Doisneau: Paris', 'Galerie de la Photographie, Parigi', 
 'https://maps.google.com/...', 'ongoing', '2026-04-01', '2026-06-30',
 'Una mostra dedicata agli scatti parigini...');
```

### ticket_tiers
```sql
INSERT INTO public.ticket_tiers 
(id, exhibition_id, name, price)
VALUES 
('std_01', 1, 'Entrée Standard', 18.00),
('red_01', 1, 'Tarif Réduit', 12.00),
('child_01', 1, 'Bambini', 8.00);
```

### exhibition_slots
```sql
INSERT INTO public.exhibition_slots 
(exhibition_id, slot_date, time_slot, remaining_tickets, is_available, capacity)
VALUES 
(1, '2026-04-15', '10:00:00', 15, true, 20),
(1, '2026-04-15', '14:00:00', 8, true, 20),
(1, '2026-04-15', '19:00:00', 0, false, 20);
```

### souvenirs
```sql
INSERT INTO public.souvenirs 
(id, name, category, price, inventory_in_stock, inventory_quantity, images, short_description, specifications, related_items)
VALUES 
('sov_print_001', 'Le Baiser de l''Hôtel de Ville (Large Print)', 'STAMPE', 45.00, true, 12,
 '["images/shop/main.jpg", "images/shop/detail.jpg"]',
 'Premium print on fine art paper',
 '{"Dimensioni": "50 x 70 cm", "Materiale": "Carta Fine Art", "Cornice": "Legno naturale"}',
 '[1, 2, 3, 4, 5]');
```

## Notes

- All timestamps use `TIMESTAMP DEFAULT CURRENT_TIMESTAMP`
- Foreign keys use `ON DELETE CASCADE` for data integrity
- JSONB columns for flexible/variable data (souvenirs specs, images, etc.)
- Indexes created on frequently queried columns
- `archive_id` is unique to prevent duplicates
- Language codes follow ISO 639-1 standard (2 chars) or full locale (5 chars like `en-US`)

## Environment Setup

Add to PostgreSQL connection string:
```
Server=localhost;Port=5432;Database=pw_database;User Id=postgres;Password=your_password;
```

Update in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=5432;Database=pw_database;User Id=postgres;Password=your_password;"
  }
}
```
