CREATE DATABASE ITAssetManagementDB;
GO
 
USE ITAssetManagementDB;
GO
 
CREATE TABLE Assets
(
    AssetID INT PRIMARY KEY,
    AssetName NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    Brand NVARCHAR(50),
    Model NVARCHAR(50),
    PurchaseDate DATE NOT NULL,
    Price DECIMAL(12,2) NOT NULL,
    Status NVARCHAR(30) NOT NULL
);
GO
 
 
SELECT * FROM Assets;
 
 
INSERT INTO Assets
(AssetID, AssetName, Category, Brand, Model,
PurchaseDate, Price, Status)
VALUES
(1001, 'Laptop', 'Laptop', 'Dell',
'Latitude 5420', '2026-01-10', 85000, 'Available'),
 
(1002, 'Monitor', 'Monitor', 'HP',
'V24i', '2026-02-15', 18500, 'Assigned'),
 
(1003, 'Printer', 'Printer', 'Canon',
'PIXMA G3020', '2026-03-05', 22000, 'Under Maintenance');
GO
 
 
 
USE ITAssetManagementDB;
GO
 
UPDATE Assets
SET AssetName = 'Dell Latitude 5420 - 01',
    Category = 'Laptop'
WHERE AssetID = 1001;
 
UPDATE Assets
SET AssetName = 'HP V24i Monitor - 01',
    Category = 'Monitor'
WHERE AssetID = 1002;
 
UPDATE Assets
SET AssetName = 'Canon PIXMA G3020 - 01',
    Category = 'Printer'
WHERE AssetID = 1003;
 
SELECT * FROM Assets;
GO