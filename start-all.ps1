Write-Host "Starting Dominos Microservices..." -ForegroundColor Green

$services = @(
    @{Name="ReservationService"; Port=5001; Path="src/Services/ReservationService"},
    @{Name="OrderService"; Port=5002; Path="src/Services/OrderService"},
    @{Name="TakeoutService"; Port=5003; Path="src/Services/TakeoutService"},
    @{Name="MenuService"; Port=5004; Path="src/Services/MenuService"}
)

$processes = @()

foreach ($svc in $services) {
    Write-Host "Starting $($svc.Name) on port $($svc.Port)..." -ForegroundColor Cyan
    $process = Start-Process -FilePath "dotnet" -ArgumentList "run --project $($svc.Path)" -NoNewWindow -PassThru
    $processes += $process
    Start-Sleep -Seconds 2
}

Write-Host "`nStarting MVC Web App..." -ForegroundColor Green
Start-Process -FilePath "dotnet" -ArgumentList "run --project src/Web/Dominos.Web" -NoNewWindow

Write-Host "`nAll services started!" -ForegroundColor Green
Write-Host "MVC Web App: http://localhost:5185" -ForegroundColor Yellow
Write-Host "`nPress Ctrl+C in each terminal to stop." -ForegroundColor Magenta
