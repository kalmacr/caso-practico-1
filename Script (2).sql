CREATE DATABASE EarthquakeDb;
GO

USE EarthquakeDb;
GO

CREATE TABLE Earthquakes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ExternalId NVARCHAR(100) NOT NULL UNIQUE, -- id del feature en USGS
    Title NVARCHAR(250) NOT NULL,
    Place NVARCHAR(250) NOT NULL,
    Country NVARCHAR(120) NOT NULL,         -- País derivado/asociado para búsqueda
    Magnitude DECIMAL(4,2) NOT NULL,
    EventTimeUtc DATETIME2 NOT NULL,
    Longitude DECIMAL(9,6) NOT NULL,
    Latitude DECIMAL(9,6) NOT NULL,
    DepthKm DECIMAL(8,2) NOT NULL,
    DetailUrl NVARCHAR(500) NULL,
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
GO

CREATE INDEX IX_Earthquakes_Country ON Earthquakes(Country);
CREATE INDEX IX_Earthquakes_ExternalId ON Earthquakes(ExternalId);
GO