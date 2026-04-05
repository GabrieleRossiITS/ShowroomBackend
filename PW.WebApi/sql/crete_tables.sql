CREATE TABLE public.users
(
    id            SERIAL PRIMARY KEY,
    first_name    VARCHAR(255) NOT NULL,
    last_name     VARCHAR(255) NOT NULL,
    email         VARCHAR(255) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    created_at    TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at    TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP
);


CREATE TABLE public.artworks
(
    id         SERIAL PRIMARY KEY,
    archive_id VARCHAR(50) UNIQUE NOT NULL,
    year       INT                NOT NULL,
    image_url  VARCHAR(500),
    location   VARCHAR(255),
    dimensions VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE public.artwork_translations
(
    id                SERIAL PRIMARY KEY,
    artwork_id        INT          NOT NULL REFERENCES public.artworks (id) ON DELETE CASCADE,
    language_code     VARCHAR(5)   NOT NULL,
    title             VARCHAR(255) NOT NULL,
    description       TEXT,
    historical_period VARCHAR(255),
    support           VARCHAR(255),
    camera            VARCHAR(255),
    created_at        TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at        TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (artwork_id, language_code)
);

-- 3. MOSTRE / ESIBIZIONI
CREATE TABLE public.exhibitions
(
    id         SERIAL PRIMARY KEY,
    location   VARCHAR(255),
    maps_url   VARCHAR(500),
    status     VARCHAR(50) NOT NULL, -- 'upcoming', 'ongoing', 'past' (Fisso, non si traduce nel DB)
    start_date DATE        NOT NULL,
    end_date   DATE        NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE public.exhibition_translations
(
    id            SERIAL PRIMARY KEY,
    exhibition_id INT          NOT NULL REFERENCES public.exhibitions (id) ON DELETE CASCADE,
    language_code VARCHAR(5)   NOT NULL,
    title         VARCHAR(255) NOT NULL,
    description   TEXT,
    created_at    TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at    TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (exhibition_id, language_code)
);


CREATE TABLE public.categories
(
    id         SERIAL PRIMARY KEY,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE public.category_translations
(
    id            SERIAL PRIMARY KEY,
    category_id   INT          NOT NULL REFERENCES public.categories (id) ON DELETE CASCADE,
    language_code VARCHAR(5)   NOT NULL,
    name          VARCHAR(100) NOT NULL,
    created_at    TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at    TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (category_id, language_code)
);


CREATE TABLE public.souvenirs
(
    id                 SERIAL PRIMARY KEY,
    category_id        INT            REFERENCES public.categories (id) ON DELETE SET NULL,
    price              DECIMAL(10, 2) NOT NULL,
    in_stock           BOOLEAN   DEFAULT true,
    quantity_available INT       DEFAULT 0,
    image_url          VARCHAR(500),
    created_at         TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at         TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE public.souvenir_translations
(
    id                SERIAL PRIMARY KEY,
    souvenir_id       INT          NOT NULL REFERENCES public.souvenirs (id) ON DELETE CASCADE,
    language_code     VARCHAR(5)   NOT NULL,
    name              VARCHAR(255) NOT NULL,
    short_description TEXT,
    full_description  TEXT,
    specifications    JSONB,
    created_at        TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at        TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (souvenir_id, language_code)
);


CREATE TABLE public.ticket_tiers
(
    id         SERIAL PRIMARY KEY,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE public.ticket_tier_translations
(
    id             SERIAL PRIMARY KEY,
    ticket_tier_id INT          NOT NULL REFERENCES public.ticket_tiers (id) ON DELETE CASCADE,
    language_code  VARCHAR(5)   NOT NULL,
    name           VARCHAR(255) NOT NULL,
    description    TEXT,
    created_at     TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at     TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (ticket_tier_id, language_code)
);


CREATE TABLE public.tickets
(
    id                SERIAL PRIMARY KEY,
    tier_id           INT            NOT NULL REFERENCES public.ticket_tiers (id),
    price             DECIMAL(10, 2) NOT NULL,
    remaining_tickets INT       DEFAULT 0,
    is_available      BOOLEAN   DEFAULT false,
    date_time         TIMESTAMP      NOT NULL,
    created_at        TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at        TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);


CREATE TABLE public.ticket_translations
(
    id            SERIAL PRIMARY KEY,
    ticket_id     INT        NOT NULL REFERENCES public.tickets (id) ON DELETE CASCADE,
    language_code VARCHAR(5) NOT NULL,
    name          VARCHAR(255),
    created_at    TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at    TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (ticket_id, language_code)
);