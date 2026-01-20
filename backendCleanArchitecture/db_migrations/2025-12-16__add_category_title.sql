-- Migration: add Title column to Catalog.Categories
-- Run against your database: execute this file using SQL Server Management Studio or sqlcmd

ALTER TABLE Catalog.Categories
ADD Title VARCHAR(200) NULL;

-- Optional: populate Title from existing ParentCategoryName or DepartmentName if desired
-- UPDATE c
-- SET Title = d.Name
-- FROM Catalog.Categories c
-- JOIN Catalog.Departments d ON d.DepartmentId = c.DepartmentId
