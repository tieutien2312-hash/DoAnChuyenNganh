param([string]$MayChu='localhost',[string]$Database='ThuMuaVatTuKhachSan')
$ErrorActionPreference='Stop'
$queryPath=Join-Path $PSScriptRoot '..\integrations\PowerBI\KiemTraTruyVan.json'
$queries=Get-Content -LiteralPath $queryPath -Raw | ConvertFrom-Json
foreach($property in $queries.PSObject.Properties) {
    if(-not $property.Value.StartsWith('SELECT ',[StringComparison]::OrdinalIgnoreCase)){throw 'Chỉ chạy các truy vấn SELECT trong dự án.'}
    Write-Output ('Kiểm tra số dòng '+$property.Name)
    & sqlcmd -S $MayChu -E -d $Database -l 5 -b -W -Q ('SET NOCOUNT ON; SELECT COUNT_BIG(*) AS SoDong FROM ('+$property.Value+') AS DuLieuPowerBI;')
    if($LASTEXITCODE -ne 0){throw ('Truy vấn không đạt: '+$property.Name)}
}
$comparison='SET NOCOUNT ON; SELECT (SELECT COALESCE(SUM(SoTien),0) FROM ('+$queries.DongTien+') AS f WHERE Loai=N''ChiPhi'') AS ChiPhiHoaDon, (SELECT COALESCE(SUM(ThanhTien),0) FROM ('+$queries.ChiPhi+') AS c) AS ChiPhiChiTiet, (SELECT COALESCE(SUM(ConNo),0) FROM ('+$queries.CongNo+') AS n) AS ConNo;'
& sqlcmd -S $MayChu -E -d $Database -l 5 -b -W -Q $comparison
if($LASTEXITCODE -ne 0){throw 'Đối soát Power BI không thành công'}
Write-Output 'So sánh hai cột chi phí, dư nợ và cùng phạm vi báo cáo trên web. Không có lệnh tạo hoặc sửa database.'
