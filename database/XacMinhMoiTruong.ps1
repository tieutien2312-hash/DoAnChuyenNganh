# Chỉ đọc. Không lấy mật khẩu, hash, cookie hoặc security stamp.
$ErrorActionPreference='Stop'
$report=[ordered]@{ThoiDiem=(Get-Date).ToString('o');CoSoDuLieu=@()}
foreach($dbName in @('ThuMuaVatTuKhachSan','ThuMuaVatTuKhachSan_KiemThu_TienQuy_20261217')){
    $sqlConn=[System.Data.SqlClient.SqlConnection]::new("Server=localhost;Database=$dbName;Integrated Security=True;Encrypt=True;TrustServerCertificate=True")
    $sqlConn.Open()
    try {
        $command=$sqlConn.CreateCommand();$command.CommandText=@'
SELECT @@SERVERNAME AS MayChu,DB_NAME() AS Ten,CONVERT(nvarchar(50),SERVERPROPERTY('ProductVersion')) AS PhienBan,
 (SELECT COUNT(*) FROM dbo.YeuCauMua) AS YeuCau,(SELECT COUNT(*) FROM dbo.DonDatHang) AS Don,
 (SELECT COUNT(*) FROM dbo.HoaDonMuaHang) AS HoaDon,(SELECT COUNT(*) FROM dbo.__EFMigrationsHistory) AS Migration;
SELECT s.name AS LuocDo,COUNT(*) AS SoBang FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id GROUP BY s.name;
SELECT u.Email,u.DangHoatDong,b.TenBoPhan,r.Name AS VaiTro FROM dbo.AspNetUsers u LEFT JOIN dbo.BoPhan b ON b.Id=u.BoPhanId
JOIN dbo.AspNetUserRoles ur ON ur.UserId=u.Id JOIN dbo.AspNetRoles r ON r.Id=ur.RoleId WHERE u.Email LIKE '%@khachsan.test' ORDER BY u.Email;
'@
        # DB chính cũ chưa có cột BoPhanId trong Identity, chỉ truy vấn hai tập đầu.
        if($dbName -eq 'ThuMuaVatTuKhachSan'){$command.CommandText=$command.CommandText.Split('SELECT u.Email')[0]}
        $reader=$command.ExecuteReader();$sets=[System.Collections.Generic.List[object]]::new()
        do{$rows=[System.Collections.Generic.List[object]]::new();while($reader.Read()){$row=[ordered]@{};for($i=0;$i -lt $reader.FieldCount;$i++){$row[$reader.GetName($i)]=if($reader.IsDBNull($i)){$null}else{$reader.GetValue($i)}};$rows.Add($row)};$sets.Add(@($rows.ToArray()))}while($reader.NextResult());$reader.Close()
        $report.CoSoDuLieu+=@{Ten=$dbName;TapKetQua=@($sets.ToArray())}
    } finally {$sqlConn.Dispose()}
}
$dest=Join-Path $PSScriptRoot '..\docs\MinhChungTienQuy\MoiTruongSQL.json'
$report | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $dest -Encoding utf8
Write-Output "Đã lưu kết quả SELECT môi trường vào $dest"
