USE SARMS;
GO

DELETE FROM AUDITLOG;
DELETE FROM TRANSFERS;
DELETE FROM REQUESTS;
DELETE FROM ASSETS;
DELETE FROM STAFF;
DELETE FROM SITES;
GO

SET IDENTITY_INSERT SITES ON;

INSERT INTO SITES (SiteID, SiteName, Region, Capacity, SecurityLevel) VALUES
(1, 'Site Alpha', 'Northern Range', 40, 5),
(2, 'Site Bravo', 'Eastern Coast', 30, 4),
(3, 'Site Charlie', 'Western Plains', 25, 4),
(4, 'Site Delta', 'Central Valley', 20, 3),
(5, 'Site Echo', 'Southern Ridge', 15, 3);

SET IDENTITY_INSERT SITES OFF;
GO

SET IDENTITY_INSERT STAFF ON;

INSERT INTO STAFF (StaffID, UserID, PasswordHash, FullName, Clearance, SecurityQuestion, SecurityAnswerHash, SiteID) VALUES
(1, 'ADM-001', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Admin123!'), 2), 'Elena Rossi', 'ADMINISTRATOR', 'What city were you born in?', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Milan'), 2), NULL),
(2, 'DIR-001', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Director123!'), 2), 'Marcus Hale', 'SITE DIRECTOR', 'What was the name of your first pet?', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Shadow'), 2), 1),
(3, 'DIR-002', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Director123!'), 2), 'Priya Natarajan', 'SITE DIRECTOR', 'What is your favorite book?', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Dune'), 2), 2),
(4, 'DIR-003', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Director123!'), 2), 'Daniel Okafor', 'SITE DIRECTOR', 'What was your childhood nickname?', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Danny'), 2), 3),
(5, 'STF-001', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Staff123!'), 2), 'Sarah Lindqvist', 'REGULAR', 'What is your favorite color?', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Blue'), 2), 1),
(6, 'STF-002', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Staff123!'), 2), 'Tom Becker', 'REGULAR', 'What was the model of your first car?', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Civic'), 2), 1),
(7, 'STF-003', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Staff123!'), 2), 'Amira Haddad', 'REGULAR', 'What is your favorite food?', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Falafel'), 2), 2),
(8, 'STF-004', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Staff123!'), 2), 'Lucas Fortin', 'REGULAR', 'What is the name of your hometown?', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Quebec'), 2), 3),
(9, 'STF-005', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Staff123!'), 2), 'Chloe Martin', 'REGULAR', 'What was the name of your elementary school?', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Maplewood'), 2), 4);

SET IDENTITY_INSERT STAFF OFF;
GO

SET IDENTITY_INSERT ASSETS ON;

INSERT INTO ASSETS (AssetID, SerialNumber, AssetName, Category, Status, CurrentSiteID) VALUES
(1,  'SN-A-0001', 'Strategic Unit 01', 'ICBM', 'Active', 1),
(2,  'SN-A-0002', 'Strategic Unit 02', 'ICBM', 'Active', 1),
(3,  'SN-A-0003', 'Strategic Unit 03', 'ICBM', 'Under Maintenance', 1),
(4,  'SN-B-0001', 'Strategic Unit 04', 'SLBM', 'Active', 2),
(5,  'SN-B-0002', 'Strategic Unit 05', 'SLBM', 'In Storage', 2),
(6,  'SN-B-0003', 'Strategic Unit 06', 'SLBM', 'In Transit', 2),
(7,  'SN-C-0001', 'Strategic Unit 07', 'Cruise Missile', 'Active', 3),
(8,  'SN-C-0002', 'Strategic Unit 08', 'Cruise Missile', 'In Storage', 3),
(9,  'SN-D-0001', 'Strategic Unit 09', 'Gravity Bomb', 'In Storage', 4),
(10, 'SN-D-0002', 'Strategic Unit 10', 'Gravity Bomb', 'Decommissioned', 4),
(11, 'SN-E-0001', 'Strategic Unit 11', 'Gravity Bomb', 'In Storage', 5),
(12, 'SN-E-0002', 'Strategic Unit 12', 'Cruise Missile', 'Active', 5);

SET IDENTITY_INSERT ASSETS OFF;
GO

SET IDENTITY_INSERT TRANSFERS ON;

INSERT INTO TRANSFERS (TransferID, AssetID, FromSiteID, ToSiteID, RequesterID, ApproverID, TransferStatus, RequestDate, ApprovalDate, TransferDate) VALUES
(1, 9, 1, 4, 2, 1, 'Completed', '2026-10-01 09:00', '2026-10-02 14:30', '2026-10-06 08:00'),
(2, 6, 2, 3, 3, 1, 'Approved', '2026-11-20 10:15', '2026-11-21 11:00', NULL),
(3, 3, 1, 2, 2, NULL, 'Pending', '2026-12-01 16:45', NULL, NULL),
(4, 8, 3, 5, 4, 1, 'Rejected',  '2026-11-10 13:20', '2026-11-12 09:10', NULL);

SET IDENTITY_INSERT TRANSFERS OFF;
GO

SET IDENTITY_INSERT REQUESTS ON;

INSERT INTO REQUESTS (RequestID, StaffID, RequestText, Status, DateSubmitted, DateReviewed) VALUES
(1, 5, 'Requesting a schedule change to the night shift starting next month.', 'Approved', '2026-11-05 08:30', '2026-11-06 10:00'),
(2, 6, 'Access badge for the east gate is not working.', 'Pending',  '2026-12-02 07:50', NULL),
(3, 7, 'Requesting two days of leave on December 23 and 24.', 'Pending',  '2026-12-01 12:10', NULL),
(4, 2, 'Requesting two additional guards for Site Alpha during maintenance.', 'Pending',  '2026-12-01 17:00', NULL),
(5, 3, 'Requesting budget approval for new perimeter cameras at Site Bravo.', 'Rejected', '2026-11-15 09:40', '2026-11-18 15:25'),
(6, 8, 'The break room heater at Site Charlie needs repair.', 'Approved', '2026-11-25 11:05', '2026-11-26 08:45');

SET IDENTITY_INSERT REQUESTS OFF;
GO

SET IDENTITY_INSERT AUDITLOG ON;

INSERT INTO AUDITLOG (LogID, StaffID, ActionTaken, TableAffected, ActionTimestamp) VALUES
(1, 1, 'Approved transfer #1', 'TRANSFERS', '2026-10-02 14:30'),
(2, 1, 'Approved transfer #2', 'TRANSFERS', '2026-11-21 11:00'),
(3, 1, 'Rejected transfer #4', 'TRANSFERS', '2026-11-12 09:10'),
(4, 2, 'Requested transfer #3', 'TRANSFERS', '2026-12-01 16:45'),
(5, 2, 'Approved request #1', 'REQUESTS',  '2026-11-06 10:00'),
(6, 1, 'Rejected request #5', 'REQUESTS',  '2026-11-18 15:25'),
(7, 4, 'Updated asset SN-C-0002 status', 'ASSETS', '2026-11-12 10:00');

SET IDENTITY_INSERT AUDITLOG OFF;
GO

SELECT 'SITES' AS [Table], COUNT(*) AS [Rows] FROM SITES
UNION ALL SELECT 'STAFF', COUNT(*) FROM STAFF
UNION ALL SELECT 'ASSETS', COUNT(*) FROM ASSETS
UNION ALL SELECT 'TRANSFERS', COUNT(*) FROM TRANSFERS
UNION ALL SELECT 'REQUESTS', COUNT(*) FROM REQUESTS
UNION ALL SELECT 'AUDITLOG', COUNT(*) FROM AUDITLOG;
GO

SELECT * FROM STAFF;