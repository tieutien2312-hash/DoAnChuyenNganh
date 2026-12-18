param(
    [string]$CoSoDuLieu='ThuMuaVatTuKhachSan_KiemThu_TienQuy_20261217',
    [switch]$ThuPhucHoi
)
$ErrorActionPreference='Stop'
if($CoSoDuLieu -notmatch '^ThuMuaVatTuKhachSan_KiemThu_[A-Za-z0-9_]+$'){throw 'Chỉ cho phép sao lưu CSDL dev riêng; không thao tác DB chính qua script này.'}
$conn=[System.Data.SqlClient.SqlConnection]::new('Server=localhost;Database=master;Integrated Security=True;Encrypt=True;TrustServerCertificate=True')
$conn.Open()
try {
    $cmd=$conn.CreateCommand();$cmd.CommandTimeout=120
    $cmd.CommandText="SELECT CONVERT(nvarchar(260),SERVERPROPERTY('InstanceDefaultBackupPath'))"
    $folder=[string]$cmd.ExecuteScalar();$file=$folder.TrimEnd('\')+'\TienQuy_'+[guid]::NewGuid().ToString('N')+'.bak'
    $cmd.CommandText="BACKUP DATABASE [$CoSoDuLieu] TO DISK=@file WITH COPY_ONLY,CHECKSUM; RESTORE VERIFYONLY FROM DISK=@file WITH CHECKSUM;"
    $null=$cmd.Parameters.Add('@file',[System.Data.SqlDbType]::NVarChar,260);$cmd.Parameters['@file'].Value=$file;$null=$cmd.ExecuteNonQuery()
    Write-Output "Sao lưu COPY_ONLY và VERIFYONLY đạt: $file"
    if($ThuPhucHoi){
        $target='ThuMuaVatTuKhachSan_Test_KiemThu_PhucHoi_'+[guid]::NewGuid().ToString('N')
        $cmd.Parameters.Clear();$cmd.CommandText="SELECT CONVERT(nvarchar(260),SERVERPROPERTY('InstanceDefaultDataPath')),CONVERT(nvarchar(260),SERVERPROPERTY('InstanceDefaultLogPath'))"
        $rd=$cmd.ExecuteReader();$null=$rd.Read();$dataPath=$rd.GetString(0).TrimEnd('\');$logPath=$rd.GetString(1).TrimEnd('\');$rd.Close()
        $cmd.CommandText='RESTORE FILELISTONLY FROM DISK=@file';$null=$cmd.Parameters.AddWithValue('@file',$file)
        $rd=$cmd.ExecuteReader();$files=[System.Data.DataTable]::new();$files.Load($rd);$rd.Close()
        $moves=[System.Collections.Generic.List[string]]::new();$index=0
        foreach($row in $files.Rows){$index++;$logical=([string]$row.LogicalName).Replace("'","''");$dest=if($row.Type -eq 'L'){"$logPath\${target}_${index}.ldf"}else{"$dataPath\${target}_${index}.mdf"};$dest=$dest.Replace("'","''");$moves.Add("MOVE N'$logical' TO N'$dest'")}
        $cmd.CommandText="IF DB_ID(N'$target') IS NOT NULL THROW 51002,N'Đích phục hồi đã tồn tại',1; RESTORE DATABASE [$target] FROM DISK=@file WITH "+($moves -join ',')+',CHECKSUM,RECOVERY;'
        $null=$cmd.ExecuteNonQuery()
        $cmd.Parameters.Clear();$cmd.CommandText="SELECT COUNT(*) FROM [$target].dbo.YeuCauMua";$count=$cmd.ExecuteScalar()
        Write-Output "Phục hồi sang DB mới đạt: $target; số yêu cầu: $count. Giữ DB thử để đối soát."
    }
} finally {$conn.Dispose()}
