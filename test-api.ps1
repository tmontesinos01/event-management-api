$BASE = "http://localhost:5000/api"
$TOKEN = ""  # Se llenará tras el login

function Invoke-Api {
    param($Method, $Path, $Body = $null, $Auth = $false)
    $headers = @{ "Content-Type" = "application/json" }
    if ($Auth -and $script:TOKEN) { $headers["Authorization"] = "Bearer $script:TOKEN" }
    try {
        $params = @{ Uri = "$BASE$Path"; Method = $Method; Headers = $headers; UseBasicParsing = $true }
        if ($Body) { $params["Body"] = ($Body | ConvertTo-Json -Depth 5) }
        $r = Invoke-WebRequest @params -ErrorAction Stop
        Write-Host "  ✅ $Method $Path → $($r.StatusCode)" -ForegroundColor Green
        return $r.Content | ConvertFrom-Json
    } catch {
        $code = $_.Exception.Response.StatusCode.value__
        Write-Host "  ❌ $Method $Path → HTTP $code" -ForegroundColor Red
        Write-Host "     $($_.Exception.Message)" -ForegroundColor DarkRed
        return $null
    }
}

Write-Host "`n====== AUTH ======" -ForegroundColor Cyan

# Register
$user = @{ fullName = "Test User"; email = "test_$(Get-Random)@mail.com"; password = "Test1234!" }
Write-Host "`n[POST] auth/register"
$reg = Invoke-Api -Method POST -Path "/auth/register" -Body $user
if ($reg) { Write-Host "       Id: $($reg.userId)" }

# Login
Write-Host "`n[POST] auth/login"
$login = Invoke-Api -Method POST -Path "/auth/login" -Body @{ email = $user.email; password = $user.password }
if ($login) {
    $script:TOKEN = $login.token
    Write-Host "       Token: $($TOKEN.Substring(0,30))..." -ForegroundColor Yellow
}

Write-Host "`n====== CATEGORIAS ======" -ForegroundColor Cyan

Write-Host "`n[GET] categorias/obtener-todos (anon)"
$cats = Invoke-Api -Method GET -Path "/categorias/obtener-todos"

Write-Host "`n[POST] categorias/crear (auth)"
$cat = Invoke-Api -Method POST -Path "/categorias/crear" -Body @{ name = "Cultura $(Get-Random)" } -Auth $true
$catId = $cat.id

if ($catId) {
    Write-Host "`n[GET] categorias/obtener/$catId (anon)"
    Invoke-Api -Method GET -Path "/categorias/obtener/$catId"

    Write-Host "`n[PUT] categorias/actualizar/$catId (auth)"
    Invoke-Api -Method PUT -Path "/categorias/actualizar/$catId" -Body @{ name = "Cultura Editada" } -Auth $true

    Write-Host "`n[DELETE] categorias/eliminar/$catId (auth)"
    Invoke-Api -Method DELETE -Path "/categorias/eliminar/$catId" -Auth $true
}

Write-Host "`n====== EVENTOS ======" -ForegroundColor Cyan

# Necesitamos una categoría para crear un evento
$cat2 = Invoke-Api -Method POST -Path "/categorias/crear" -Body @{ name = "Deportes $(Get-Random)" } -Auth $true
$catId2 = $cat2.id

Write-Host "`n[GET] eventos/obtener-todos (anon)"
$eventos = Invoke-Api -Method GET -Path "/eventos/obtener-todos"

Write-Host "`n[POST] eventos/crear (auth)"
$evento = Invoke-Api -Method POST -Path "/eventos/crear" -Body @{
    title = "Evento Test $(Get-Random)"
    description = "Descripción de prueba"
    categoryId = $catId2
    latitude = -34.6037
    longitude = -58.3816
    address = "Buenos Aires, Argentina"
    dateFrom = (Get-Date).AddDays(1).ToString("o")
    dateTo = (Get-Date).AddDays(2).ToString("o")
} -Auth $true
$eventoId = $evento.id

if ($eventoId) {
    Write-Host "`n[GET] eventos/obtener/$eventoId (anon)"
    Invoke-Api -Method GET -Path "/eventos/obtener/$eventoId"

    Write-Host "`n[PUT] eventos/actualizar/$eventoId (auth)"
    Invoke-Api -Method PUT -Path "/eventos/actualizar/$eventoId" -Body @{
        title = "Evento Editado"
        description = "Editado"
        categoryId = $catId2
        latitude = -34.6037
        longitude = -58.3816
        dateFrom = (Get-Date).AddDays(1).ToString("o")
        dateTo = (Get-Date).AddDays(3).ToString("o")
    } -Auth $true

    Write-Host "`n[POST] eventos/$eventoId/like (auth)"
    Invoke-Api -Method POST -Path "/eventos/$eventoId/like" -Auth $true

    Write-Host "`n[POST] eventos/$eventoId/dislike (auth)"
    Invoke-Api -Method POST -Path "/eventos/$eventoId/dislike" -Auth $true

    Write-Host "`n[DELETE] eventos/eliminar/$eventoId (auth)"
    Invoke-Api -Method DELETE -Path "/eventos/eliminar/$eventoId" -Auth $true
}

Write-Host "`n====== USUARIOS ======" -ForegroundColor Cyan

Write-Host "`n[GET] usuarios/perfil-actual (auth)"
$me = Invoke-Api -Method GET -Path "/usuarios/perfil-actual" -Auth $true
if ($me) { 
    Write-Host "       Email: $($me.email)"
    $userId = $me.id

    Write-Host "`n[GET] usuarios/obtener/$userId (auth)"
    Invoke-Api -Method GET -Path "/usuarios/obtener/$userId" -Auth $true

    Write-Host "`n[PUT] usuarios/actualizar/$userId (auth)"
    Invoke-Api -Method PUT -Path "/usuarios/actualizar/$userId" -Body @{ nombre = "Usuario Editado $(Get-Random)" } -Auth $true
}

Write-Host "`n====== PERFILES ======" -ForegroundColor Cyan

Write-Host "`n[GET] perfiles/obtener-todos (auth)"
$perfiles = Invoke-Api -Method GET -Path "/perfiles/obtener-todos" -Auth $true

Write-Host "`n[POST] perfiles/crear (auth)"
$perfil = Invoke-Api -Method POST -Path "/perfiles/crear" -Body @{ nombre = "Perfil Test $(Get-Random)" } -Auth $true
$perfilId = $perfil.id

if ($perfilId) {
    Write-Host "`n[GET] perfiles/obtener/$perfilId (auth)"
    Invoke-Api -Method GET -Path "/perfiles/obtener/$perfilId" -Auth $true

    Write-Host "`n[PUT] perfiles/actualizar/$perfilId (auth)"
    Invoke-Api -Method PUT -Path "/perfiles/actualizar/$perfilId" -Body @{ nombre = "Perfil Editado" } -Auth $true

    Write-Host "`n[DELETE] perfiles/eliminar/$perfilId (auth)"
    Invoke-Api -Method DELETE -Path "/perfiles/eliminar/$perfilId" -Auth $true
}

Write-Host "`n====== RESUMEN ======" -ForegroundColor Cyan
Write-Host "Prueba completa finalizada.`n" -ForegroundColor White
