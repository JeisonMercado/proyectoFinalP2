param([string]$Servidor='.')
$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
    $dir='GymReserve.UI\bin\Release'
    if(!(Test-Path "$dir\GymReserve.UI.exe")){throw 'Compile Release primero.'}
    New-Item -ItemType Directory -Force obj | Out-Null
    $refs=foreach($lib in 'Entities.dll','DAL.dll','BL.dll','UI.exe'){"/reference:$dir\GymReserve.$lib"}
    & "$env:WINDIR/Microsoft.NET/Framework/v4.0.30319/csc.exe" /nologo /target:exe "/out:$dir\GymReserve.Test.exe" /reference:System.Windows.Forms.DataVisualization.dll @refs Pruebas\Integracion.cs
    if($LASTEXITCODE -ne 0){throw 'Error al compilar la prueba'}
    $db='GymReserveQA_'+[guid]::NewGuid().ToString('N')
    (Get-Content GymReserve.sql -Raw -Encoding UTF8).Replace('GymReserve',$db)|Set-Content obj/qa.sql -Encoding UTF8
    [xml]$config=Get-Content GymReserve.UI/App.config -Raw
    $config.configuration.connectionStrings.add.connectionString="Data Source=$Servidor;Initial Catalog=$db;Integrated Security=True;TrustServerCertificate=True"
    foreach($entry in $config.configuration.appSettings.add){
        if($entry.key -eq 'Host'){$entry.value='127.0.0.1'}
        if($entry.key -eq 'Puerto'){$entry.value='25256'}
        if($entry.key -eq 'TLS'){$entry.value='false'}
        if($entry.key -in 'Cuenta','Clave'){$entry.value=''}
    }
    $config.Save("$PWD/$dir\GymReserve.Test.exe.config")
    sqlcmd -S $Servidor -E -C -b -f 65001 -i obj/qa.sql
    if($LASTEXITCODE -ne 0){throw "Revise la base temporal $db"}
    try{
        & "$dir\GymReserve.Test.exe"
        if($LASTEXITCODE -ne 0){throw 'Prueba fallida'}
    }finally{
        sqlcmd -S $Servidor -E -C -b -Q "DROP DATABASE [$db]"
    }
}finally{Pop-Location}

