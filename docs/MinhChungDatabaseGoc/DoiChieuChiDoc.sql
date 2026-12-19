-- CHI DOC: database goc, khong sua cau truc hay du lieu
SELECT DB_NAME() AS DatabaseGoc,
 (SELECT COUNT(*) FROM sys.tables) AS SoBang,
 (SELECT COUNT(*) FROM dbo.__EFMigrationsHistory) AS SoMigration,
 (SELECT COUNT(*) FROM dbo.YeuCauMua) AS YeuCau,
 (SELECT COUNT(*) FROM dbo.DonDatHang) AS DonDatHang,
 (SELECT COUNT(*) FROM dbo.HoaDonMuaHang) AS HoaDon;

SELECT name AS DatabaseThuMuaConLai
FROM master.sys.databases WHERE name LIKE N'ThuMua%';

SELECT s.name AS LuocDo,COUNT(*) AS SoBang
FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id
GROUP BY s.name ORDER BY s.name;
