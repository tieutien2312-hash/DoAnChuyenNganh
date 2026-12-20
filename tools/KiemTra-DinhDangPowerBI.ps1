#requires -Version 7.4
# Chỉ tải schema công khai của Microsoft. Không gửi bản ghi SQL, mật khẩu hay model dữ liệu.
$ErrorActionPreference='Stop'
$projectPath=Join-Path $PSScriptRoot '..\integrations\PowerBI'
$passed=0
foreach($file in (Get-ChildItem -LiteralPath $projectPath -File -Recurse | Where-Object Extension -in '.json','.pbip','.pbir','.pbism')) {
    $json=Get-Content -LiteralPath $file.FullName -Raw
    $definition=$json | ConvertFrom-Json
    $schemaUri=$definition.'$schema'
    if(-not $schemaUri){continue}
    if(-not $schemaUri.StartsWith('https://developer.microsoft.com/json-schemas/',[StringComparison]::Ordinal)) {
        throw ('Không dùng schema ngoài Microsoft: '+$file.Name)
    }
    $schema=(Invoke-WebRequest -Uri $schemaUri -TimeoutSec 30).Content
    if(-not (Test-Json -Json $json -Schema $schema -FetchExternalReference)) {
        throw ('Sai định dạng Power BI: '+$file.FullName)
    }
    $passed++
}
if($passed -ne 21){throw ('Thiếu file cần kiểm tra; mong đợi 21, thực tế '+$passed)}
Write-Output ('Đạt '+$passed+'/21 file định nghĩa theo schema Microsoft. Cần mở/Refresh bằng Power BI Desktop để kiểm tra tiếp M, DAX và hiển thị.')
