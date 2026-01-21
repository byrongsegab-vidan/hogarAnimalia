# Script para generar LINQ to SQL usando SqlMetal
# Ejecutar desde PowerShell en esta carpeta

# Rutas comunes de SqlMetal
$sqlMetalPaths = @(
    "C:\Program Files (x86)\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.8 Tools\SqlMetal.exe",
    "C:\Program Files\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.8 Tools\SqlMetal.exe",
    "C:\Program Files (x86)\Microsoft SDKs\Windows\v10.0A\bin\SqlMetal.exe",
    "C:\Program Files\Microsoft SDKs\Windows\v10.0A\bin\SqlMetal.exe"
)

$sqlMetal = $null

# Buscar SqlMetal
foreach ($path in $sqlMetalPaths) {
    if (Test-Path $path) {
        $sqlMetal = $path
        Write-Host "SqlMetal encontrado en: $path" -ForegroundColor Green
        break
    }
}

# Si no se encuentra, buscar en todo el sistema
if ($null -eq $sqlMetal) {
    Write-Host "Buscando SqlMetal en el sistema..." -ForegroundColor Yellow
    $sqlMetal = Get-ChildItem -Path "C:\Program Files*" -Filter "SqlMetal.exe" -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1 -ExpandProperty FullName
}

if ($null -eq $sqlMetal) {
    Write-Host "ERROR: No se encontró SqlMetal.exe" -ForegroundColor Red
    Write-Host "Por favor, instala las herramientas de desarrollo de .NET desde Visual Studio Installer" -ForegroundColor Yellow
    Write-Host "O ejecuta este comando manualmente con la ruta correcta de SqlMetal" -ForegroundColor Yellow
    pause
    exit
}

# Parámetros
$server = "SEFORA"
$database = "GestionAdopcionMascotas"
$codeFile = "DataClasses.designer.cs"
$dbmlFile = "DataClasses.dbml"
$namespace = "hogarAnimalia.Datos"
$context = "DataClassesDataContext"

# Ruta actual
$currentPath = Get-Location

Write-Host "`nGenerando LINQ to SQL..." -ForegroundColor Cyan
Write-Host "Servidor: $server" -ForegroundColor White
Write-Host "Base de datos: $database" -ForegroundColor White
Write-Host "`nEjecutando SqlMetal..." -ForegroundColor Yellow

# Ejecutar SqlMetal para generar solo el .dbml (Visual Studio generará el .designer.cs automáticamente)
& $sqlMetal /server:$server /database:$database /dbml:$dbmlFile /namespace:$namespace /context:$context /pluralize

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n¡ÉXITO! Archivos generados:" -ForegroundColor Green
    Write-Host "  - $codeFile" -ForegroundColor White
    Write-Host "  - $dbmlFile" -ForegroundColor White
    Write-Host "`nAhora recarga el proyecto en Visual Studio" -ForegroundColor Cyan
} else {
    Write-Host "`nERROR al ejecutar SqlMetal" -ForegroundColor Red
    Write-Host "Verifica que:" -ForegroundColor Yellow
    Write-Host "  1. El servidor SQL esté accesible" -ForegroundColor White
    Write-Host "  2. Tengas permisos en la base de datos" -ForegroundColor White
    Write-Host "  3. La base de datos exista" -ForegroundColor White
}

pause
