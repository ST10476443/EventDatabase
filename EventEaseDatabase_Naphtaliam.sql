
CREATE DATABASE EventEaseDB;
USE EventEaseDB;

-- Venue Table
CREATE TABLE Venue (
    VenueID INT IDENTITY(1,1) PRIMARY KEY,
    VenueName NVARCHAR(255) NOT NULL,
    Location NVARCHAR(255) NOT NULL,
    Capacity INT NOT NULL CHECK (Capacity > 0),
    ImageUrl NVARCHAR(500) NULL
);

-- Event Table
CREATE TABLE Event (
    EventID INT IDENTITY(1,1) PRIMARY KEY,
    EventName NVARCHAR(255) NOT NULL,
    EventDate DATETIME NOT NULL,
    Description NVARCHAR(1000) NULL,
    VenueID INT NULL, -- Venue may not be assigned initially
    FOREIGN KEY (VenueID) REFERENCES Venue(VenueID) ON DELETE SET NULL
);

-- Booking Table
CREATE TABLE Booking (
    BookingID INT IDENTITY(1,1) PRIMARY KEY,
    EventID INT NOT NULL,
    VenueID INT NOT NULL,
    BookingDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (EventID) REFERENCES Event(EventID) ON DELETE CASCADE,
    FOREIGN KEY (VenueID) REFERENCES Venue(VenueID) ON DELETE CASCADE,
    CONSTRAINT UQ_Venue_Event UNIQUE (VenueID, EventID) -- Prevents double booking of the same venue for the same event
);

-- Ensure no two bookings overlap for the same venue
CREATE UNIQUE INDEX UQ_Venue_Booking ON Booking (VenueID, BookingDate);

-- Insert data into Venue table
INSERT INTO Venue (VenueName, Location, Capacity, ImageUrl)
VALUES 
('Douala Grand Convention Centre', 'Bonanjo, Douala, Cameroon', 600, 'https://picsum.photos/seed/douala-event/600/400'),
('Yaounde Conference Palace', 'Ngoa-Ekelle, Yaounde, Cameroon', 400, 'https://picsum.photos/seed/yaounde-event/600/400'),
('Kribi Beach Resort Venue', 'Kribi Coast, South Region, Cameroon', 250, 'https://picsum.photos/seed/kribi-event/600/400'),
('Limbe Ocean View Hall', 'Limbe, Southwest Region, Cameroon', 200, 'https://picsum.photos/seed/limbe-event/600/400'),
('Bamenda Cultural Events Center', 'Commercial Avenue, Bamenda, Cameroon', 300, 'https://picsum.photos/seed/bamenda-event/600/400');

-- Insert data into Event table
INSERT INTO Event (EventName, EventDate, Description, VenueID)
VALUES 
('Cameroon Digital Innovation Summit', '2026-04-18 09:00:00', 'A national summit focused on AI, fintech, and digital transformation in Cameroon.', 1),
('Central Africa Investment Forum', '2026-05-22 10:00:00', 'Business leaders and investors networking across Central Africa.', 2),
('Kribi Coastal Music Festival', '2026-07-12 17:30:00', 'Beachside festival featuring Makossa, Afrobeats, and live performances.', 3),
('Limbe Eco Tourism Expo', '2026-06-14 11:00:00', 'Promoting wildlife conservation and eco-tourism in Cameroon.', 4),
('Bamenda Heritage & Culture Festival', '2026-08-08 12:00:00', 'Celebration of traditional dance, food, and cultural heritage.', 5);


-- Insert data into Booking table
INSERT INTO Booking (EventID, VenueID, BookingDate)
VALUES 
(1, 1, '2026-03-10 08:30:00'),
(2, 2, '2026-04-15 13:00:00'),
(3, 3, '2026-06-01 15:45:00'),
(4, 4, '2026-05-25 10:20:00'),
(5, 5, '2026-07-05 11:10:00');
SELECT * FROM Venue;
SELECT * FROM Event;
SELECT * FROM Booking;