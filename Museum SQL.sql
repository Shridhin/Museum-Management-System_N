CREATE DATABASE MuseumDB;
USE MuseumDB;
SET SQL_SAFE_UPDATES = 0;

CREATE TABLE Users (
    UserId INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(100) NOT NULL,
    Password VARCHAR(100) NOT NULL,
    Role VARCHAR(20) NOT NULL
);

CREATE TABLE Artists (
    ArtistId INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100),
    Country VARCHAR(100),
    Biography TEXT
);
ALTER TABLE Artists
MODIFY Biography VARCHAR(500) NOT NULL;

UPDATE Artists
SET Biography = ''
WHERE Biography IS NULL;


CREATE TABLE Galleries (
    GalleryId INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100),
    Location VARCHAR(100),
    Description TEXT
);
UPDATE Galleries
SET Location = ''
WHERE Location IS NULL;

CREATE TABLE Artworks (
    ArtworkId INT AUTO_INCREMENT PRIMARY KEY,
    Title VARCHAR(150),
    Year INT,
    ImageUrl VARCHAR(255),
    Description TEXT,
    ArtistId INT,
    GalleryId INT,

    FOREIGN KEY (ArtistId) REFERENCES Artists(ArtistId),
    FOREIGN KEY (GalleryId) REFERENCES Galleries(GalleryId)
);

UPDATE Artworks
SET Description = ''
WHERE Description IS NULL;

INSERT INTO Users (Username, Password, Role)
VALUES ('admin', 'admin123', 'Admin');

INSERT INTO Users (Username, Password, Role)
VALUES ('user1', 'user123', 'User');

ALTER TABLE Galleries ADD ImagePath VARCHAR(255);
ALTER TABLE Artworks ADD ImagePath VARCHAR(255);

UPDATE Galleries
SET Name = ''
WHERE Name IS NULL;

UPDATE Galleries
SET Location = ''
WHERE Location IS NULL;

UPDATE Galleries
SET Description = ''
WHERE Description IS NULL;

UPDATE Galleries
SET ImagePath = ''
WHERE ImagePath IS NULL;

ALTER TABLE Artworks ADD ImagePath VARCHAR(255);

show columns from Artworks;
ALTER TABLE Artworks DROP COLUMN ImageUrl;

UPDATE Artworks
SET ImagePath = ''
WHERE ImagePath IS NULL;

SELECT * FROM Artists;

SELECT * FROM Artworks;

SELECT * FROM Galleries;

ALTER TABLE Artworks
DROP FOREIGN KEY artworks_ibfk_1;

ALTER TABLE Artworks
ADD CONSTRAINT fk_artist
FOREIGN KEY (ArtistId)
REFERENCES Artists(ArtistId)
ON DELETE CASCADE;

SELECT a.ImagePath
FROM Artworks a



