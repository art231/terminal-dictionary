-- Инициализация базы данных для справочника терминалов
-- Создаем расширение для UUID если нужно
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
-- Создаем расширение PostGIS для геопространственных функций
CREATE EXTENSION IF NOT EXISTS postgis;

-- Создаем таблицу offices
CREATE TABLE IF NOT EXISTS offices (
    id SERIAL PRIMARY KEY,
    code VARCHAR(50),
    city_code INTEGER NOT NULL,
    uuid VARCHAR(100),
    type VARCHAR(50),
    country_code VARCHAR(10) NOT NULL,
    latitude DOUBLE PRECISION NOT NULL,
    longitude DOUBLE PRECISION NOT NULL,
    address_country VARCHAR(100) NOT NULL,
    address_region VARCHAR(100) NOT NULL,
    address_city VARCHAR(100) NOT NULL,
    address_street VARCHAR(200) NOT NULL,
    address_house VARCHAR(20) NOT NULL,
    address_building VARCHAR(20),
    address_block VARCHAR(20),
    address_postal_code VARCHAR(20),
    work_time VARCHAR(500) NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- Создаем таблицу для телефонов
CREATE TABLE IF NOT EXISTS offices_phones (
    id SERIAL PRIMARY KEY,
    office_id INTEGER NOT NULL REFERENCES offices(id) ON DELETE CASCADE,
    phone_number VARCHAR(50) NOT NULL,
    phone_extension VARCHAR(20),
    phone_comment VARCHAR(200)
);

-- Создаем индексы для улучшения производительности
CREATE INDEX IF NOT EXISTS ix_offices_code ON offices(code);
CREATE INDEX IF NOT EXISTS ix_offices_city_code ON offices(city_code);
CREATE UNIQUE INDEX IF NOT EXISTS ix_offices_uuid ON offices(uuid) WHERE uuid IS NOT NULL;
CREATE INDEX IF NOT EXISTS ix_offices_type ON offices(type);
CREATE INDEX IF NOT EXISTS ix_offices_country_code ON offices(country_code);
CREATE INDEX IF NOT EXISTS ix_offices_phones_office_id ON offices_phones(office_id);

-- Создаем индекс для геопоиска (если нужно будет искать по координатам)
CREATE INDEX IF NOT EXISTS ix_offices_coordinates ON offices USING gist (
    ST_SetSRID(ST_MakePoint(longitude, latitude), 4326)
);

-- Функция для обновления updated_at
CREATE OR REPLACE FUNCTION update_updated_at_column()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ language 'plpgsql';

-- Триггер для автоматического обновления updated_at
DROP TRIGGER IF EXISTS update_offices_updated_at ON offices;
CREATE TRIGGER update_offices_updated_at
    BEFORE UPDATE ON offices
    FOR EACH ROW
    EXECUTE FUNCTION update_updated_at_column();
