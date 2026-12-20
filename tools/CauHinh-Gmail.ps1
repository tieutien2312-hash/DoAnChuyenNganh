# Chạy trực tiếp trên máy của người vận hành. Không gửi mật khẩu vào chat hoặc Git.
$ErrorActionPreference='Stop'
$projectPath=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$configPath=Join-Path $projectPath 'appsettings.Local.json'
$sender=(Read-Host 'Gmail gửi OTP').Trim()
$recipient=(Read-Host 'Email thực tế nhận OTP cho tài khoản pheduyet1@gmail.com').Trim()
foreach($address in @($sender,$recipient)) {
    $parsed=[Net.Mail.MailAddress]::new($address)
    if($parsed.Address -ne $address -or $parsed.Host.EndsWith('.test')) { throw 'Cần địa chỉ email thực tế hợp lệ.' }
}
if(-not $sender.EndsWith('@gmail.com',[StringComparison]::OrdinalIgnoreCase)) { throw 'Công cụ này cấu hình SMTP Gmail. Dùng đúng Gmail của bạn.' }
$passwordSecure=Read-Host 'Mật khẩu ứng dụng Google gồm 16 ký tự (không dùng mật khẩu đăng nhập Gmail)' -AsSecureString
$pointer=[Runtime.InteropServices.Marshal]::SecureStringToBSTR($passwordSecure)
try {
    $passwordPlain=[Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer).Replace(' ','')
    if($passwordPlain.Length -ne 16) { throw 'Mật khẩu ứng dụng phải có 16 ký tự.' }
    $config=if(Test-Path -LiteralPath $configPath){Get-Content -LiteralPath $configPath -Raw | ConvertFrom-Json}else{[pscustomobject]@{}}
    $email=[ordered]@{Mode='Smtp';Host='smtp.gmail.com';Port=587;From=$sender;Username=$sender;Password=$passwordPlain;TaiKhoanThu='pheduyet1@gmail.com';NguoiNhanThu=$recipient}
    $config | Add-Member -NotePropertyName Email -NotePropertyValue $email -Force
    $json=$config | ConvertTo-Json -Depth 30
    [IO.File]::WriteAllText($configPath,$json,[Text.UTF8Encoding]::new($false))
    Write-Output 'Đã lưu cấu hình riêng. Khởi động lại web, đăng nhập người phê duyệt và bấm Gửi mã để kiểm tra hộp thư.'
    Write-Output 'Cấu hình nhận thử chỉ dùng trong Development; không thay email hoặc cấu trúc database.'
} finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer)
    $passwordPlain=$null; $json=$null; $email=$null
}
