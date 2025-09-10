 INSERT INTO Users (Username, Password, Role) VALUES
('ali alsheikh', 'admin123', 'Admin'),
('hani', 'hani123', 'Employee');

INSERT INTO Agents (AgentName, AgentPhone) VALUES
('Zaid Ahmed Al-Ariqi', '773456789'),
('Mohammed Abdullah Al-Soufi', '735987654');

INSERT INTO Owners (FullName, Personal_IDNumber, PhoneNumber) VALUES
('Abdulrahman Ali Al-Qadi', '01234567891', '771112233'),
('Saleh Mohammed Al-Kamim', '01345678912', '735445566');

INSERT INTO Tenants (FullName, Personal_IDNumber, Phone) VALUES
('Anwar Abdullah Al-Shami', '01456789123', '739887766'),
('Khalid Hussein Al-Mutawakel', '01567891234', '736554433');

INSERT INTO Properties (Address, Type, Description, TotalRent, Status, OwnerID) VALUES
('Sana''a - Hadda - Al-Khamsin Street', 'Apartment', '3-rooms - small-living-room - kitchen - 2-bathrooms, no-yard', 150000, 'Available', 1),
('Sana''a - Beit Bous', 'Villa', '5-rooms - large-living-room - big-yard - separate-garden', 300000, 'Available', 2),
('Sana''a - Al-Tahrir', 'Independent House', '4-rooms - medium-living-room - internal-yard, no-garden', 200000, 'Available', 2);

INSERT INTO Contracts (PropertyID, TenantID, OwnerID, AgentID, StartDate, EndDate, TotalRent, Notes) VALUES
(1, 1, 1, 1, '2025-01-01', '2025-12-31', 1800000, ''),
(2, 2, 2, 2, '2025-02-01', '2025-08-01', 2100000, ''),
(3, 1, 2, 1, '2025-03-01', '2026-03-01', 2400000, '');





