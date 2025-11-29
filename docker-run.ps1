# PowerShell script to run both frontend and backend with Docker
# Always runs in watch mode with no-cache for clean builds
Write-Host "Starting KeyTalk Frontend and Backend with Docker..." -ForegroundColor Green
Write-Host ""

# Function to find and test Docker executable
function Find-Docker {
    # Check common Docker installation paths first
    $dockerPaths = @(
        "C:\Program Files\Docker\Docker\resources\bin\docker.exe",
        "C:\Program Files (x86)\Docker\Docker\resources\bin\docker.exe",
        "$env:ProgramFiles\Docker\Docker\resources\bin\docker.exe"
    )
    
    foreach ($path in $dockerPaths) {
        if (Test-Path $path) {
            try {
                $process = Start-Process -FilePath $path -ArgumentList "--version" -NoNewWindow -Wait -PassThru -RedirectStandardOutput "temp_docker_version.txt" -RedirectStandardError "temp_docker_error.txt" 2>&1
                if ($process.ExitCode -eq 0 -or (Test-Path "temp_docker_version.txt")) {
                    Remove-Item "temp_docker_version.txt" -ErrorAction SilentlyContinue
                    Remove-Item "temp_docker_error.txt" -ErrorAction SilentlyContinue
                    return $path
                }
                Remove-Item "temp_docker_version.txt" -ErrorAction SilentlyContinue
                Remove-Item "temp_docker_error.txt" -ErrorAction SilentlyContinue
            } catch {
                # Continue searching
            }
        }
    }
    
    # Try Get-Command (checks PATH) but skip system32
    $dockerCmd = Get-Command docker -ErrorAction SilentlyContinue
    if ($dockerCmd) {
        $path = $dockerCmd.Path
        if ($path -notlike "*\system32\docker.exe" -and $path -ne "docker.exe") {
            if (Test-Path $path) {
                try {
                    $process = Start-Process -FilePath $path -ArgumentList "--version" -NoNewWindow -Wait -PassThru -RedirectStandardOutput "temp_docker_version.txt" 2>&1
                    if ($process.ExitCode -eq 0 -or (Test-Path "temp_docker_version.txt")) {
                        Remove-Item "temp_docker_version.txt" -ErrorAction SilentlyContinue
                        return $path
                    }
                    Remove-Item "temp_docker_version.txt" -ErrorAction SilentlyContinue
                } catch {
                    # Continue to error handling
                }
            }
        }
    }
    
    return $null
}

# Find Docker
$dockerPath = Find-Docker
if (-not $dockerPath) {
    Write-Host "ERROR: Docker is not installed or not found." -ForegroundColor Red
    Write-Host "Please install Docker Desktop from https://www.docker.com/products/docker-desktop" -ForegroundColor Yellow
    exit 1
}

# Check if Docker daemon is running
Write-Host "Checking Docker daemon..." -ForegroundColor Cyan
$outputFile = "temp_docker_info.txt"
$errorFile = "temp_docker_info_error.txt"
$process = Start-Process -FilePath $dockerPath -ArgumentList "info" -NoNewWindow -Wait -PassThru -RedirectStandardOutput $outputFile -RedirectStandardError $errorFile
if ($process.ExitCode -ne 0) {
    Write-Host "ERROR: Docker daemon is not running." -ForegroundColor Red
    Write-Host "Please start Docker Desktop and try again." -ForegroundColor Yellow
    Remove-Item $outputFile -ErrorAction SilentlyContinue
    Remove-Item $errorFile -ErrorAction SilentlyContinue
    exit 1
}
Remove-Item $outputFile -ErrorAction SilentlyContinue
Remove-Item $errorFile -ErrorAction SilentlyContinue

Write-Host "Docker is ready!" -ForegroundColor Green
Write-Host ""

# Stop and remove any existing containers
Write-Host "Stopping and removing any existing containers..." -ForegroundColor Yellow
$composeCmd = Get-Command docker-compose -ErrorAction SilentlyContinue
if ($composeCmd -and $composeCmd.Path -notlike "*\system32\*") {
    Start-Process -FilePath "docker-compose" -ArgumentList "-f","docker-compose.yml","down","--remove-orphans" -NoNewWindow -Wait 2>&1 | Out-Null
} else {
    Start-Process -FilePath $dockerPath -ArgumentList "compose","-f","docker-compose.yml","down","--remove-orphans" -NoNewWindow -Wait 2>&1 | Out-Null
}

# Also remove containers by name if they exist (in case they weren't created by compose)
$containers = @("keytalk-app", "keytalk-backend")
foreach ($container in $containers) {
    $existing = Start-Process -FilePath $dockerPath -ArgumentList "ps","-a","--filter","name=$container","--format","{{.Names}}" -NoNewWindow -Wait -PassThru -RedirectStandardOutput "temp_container_check.txt" 2>&1
    if (Test-Path "temp_container_check.txt") {
        $output = Get-Content "temp_container_check.txt" -Raw
        Remove-Item "temp_container_check.txt" -ErrorAction SilentlyContinue
        if ($output -and $output.Trim() -eq $container) {
            Write-Host "Removing existing container: $container" -ForegroundColor Yellow
            Start-Process -FilePath $dockerPath -ArgumentList "rm","-f",$container -NoNewWindow -Wait 2>&1 | Out-Null
        }
    }
}

# Clean local build artifacts before Docker build
Write-Host "Cleaning local build artifacts..." -ForegroundColor Cyan
try {
    dotnet clean keytalk.sln --verbosity quiet 2>&1 | Out-Null
    Write-Host "Local build artifacts cleaned." -ForegroundColor Green
} catch {
    Write-Host "Note: Could not clean local artifacts (this is OK, Docker will build from scratch)." -ForegroundColor Yellow
}
Write-Host ""

# Build and start services
Write-Host "Building and starting services with Docker..." -ForegroundColor Cyan
Write-Host "Using --no-cache flag for fresh Docker build..." -ForegroundColor Yellow
Write-Host ""
Write-Host "Backend will be available at: http://localhost:50051" -ForegroundColor Green
Write-Host "Frontend will be available at: http://localhost:8080" -ForegroundColor Green
Write-Host ""

# Always run in watch mode with no-cache
Write-Host "Watch mode is ENABLED. Containers will be rebuilt on code changes." -ForegroundColor Yellow
Write-Host "Press Ctrl+C to stop the watcher and all services." -ForegroundColor Yellow
Write-Host ""

# Start containers in the background (detached) with no-cache
$oldErrorAction = $ErrorActionPreference
$ErrorActionPreference = 'SilentlyContinue'
try {
    if ($composeCmd -and $composeCmd.Path -notlike "*\system32\*") {
        docker-compose -f docker-compose.yml build --no-cache 2>&1 | ForEach-Object { Write-Host $_ }
        if ($LASTEXITCODE -ne 0) {
            Write-Host "ERROR: Docker build failed!" -ForegroundColor Red
            exit 1
        }
        docker-compose -f docker-compose.yml up -d 2>&1 | ForEach-Object { Write-Host $_ }
        if ($LASTEXITCODE -ne 0) {
            Write-Host "ERROR: Docker compose up failed!" -ForegroundColor Red
            exit 1
        }
    } else {
        & $dockerPath compose -f docker-compose.yml build --no-cache 2>&1 | ForEach-Object { Write-Host $_ }
        if ($LASTEXITCODE -ne 0) {
            Write-Host "ERROR: Docker build failed!" -ForegroundColor Red
            exit 1
        }
        & $dockerPath compose -f docker-compose.yml up -d 2>&1 | ForEach-Object { Write-Host $_ }
        if ($LASTEXITCODE -ne 0) {
            Write-Host "ERROR: Docker compose up failed!" -ForegroundColor Red
            exit 1
        }
    }
} finally {
    $ErrorActionPreference = $oldErrorAction
}

# Simple file watcher to rebuild on changes (excluding bin/obj/.git)
$watcher = New-Object System.IO.FileSystemWatcher
$watcher.Path = $PSScriptRoot
$watcher.IncludeSubdirectories = $true
$watcher.Filter = "*.*"
$watcher.NotifyFilter = [IO.NotifyFilters]'FileName, LastWrite, Size'
$watcher.EnableRaisingEvents = $true

Register-ObjectEvent $watcher Changed -SourceIdentifier "KeyTalkFileChanged" | Out-Null

$lastBuild = Get-Date 0
$debounceSeconds = 3

try {
    while ($true) {
        $event = Wait-Event -SourceIdentifier "KeyTalkFileChanged" -Timeout 1
        if ($event -ne $null) {
            $path = $event.SourceEventArgs.FullPath
            # Clean up the event
            Remove-Event -SourceIdentifier "KeyTalkFileChanged" -ErrorAction SilentlyContinue

            # Ignore changes in build and VCS folders
            if ($path -match "\\bin\\" -or $path -match "\\obj\\" -or $path -match "\\.git\\" -or $path -match "\\.vs\\") {
                continue
            }

            $now = Get-Date
            if (($now - $lastBuild).TotalSeconds -lt $debounceSeconds) {
                continue
            }
            $lastBuild = $now

            Write-Host ""
            Write-Host "Detected change in '$path'" -ForegroundColor Cyan
            Write-Host "Rebuilding and restarting containers..." -ForegroundColor Yellow

                $oldErrorAction = $ErrorActionPreference
                $ErrorActionPreference = 'SilentlyContinue'
                try {
                    if ($composeCmd -and $composeCmd.Path -notlike "*\system32\*") {
                        docker-compose -f docker-compose.yml build --no-cache 2>&1 | ForEach-Object { Write-Host $_ }
                        if ($LASTEXITCODE -ne 0) {
                            Write-Host "ERROR: Docker build failed!" -ForegroundColor Red
                            continue
                        }
                        docker-compose -f docker-compose.yml up -d 2>&1 | ForEach-Object { Write-Host $_ }
                        if ($LASTEXITCODE -ne 0) {
                            Write-Host "ERROR: Docker compose up failed!" -ForegroundColor Red
                            continue
                        }
                    } else {
                        & $dockerPath compose -f docker-compose.yml build --no-cache 2>&1 | ForEach-Object { Write-Host $_ }
                        if ($LASTEXITCODE -ne 0) {
                            Write-Host "ERROR: Docker build failed!" -ForegroundColor Red
                            continue
                        }
                        & $dockerPath compose -f docker-compose.yml up -d 2>&1 | ForEach-Object { Write-Host $_ }
                        if ($LASTEXITCODE -ne 0) {
                            Write-Host "ERROR: Docker compose up failed!" -ForegroundColor Red
                            continue
                        }
                    }
                } finally {
                    $ErrorActionPreference = $oldErrorAction
                }

            Write-Host "Containers rebuilt. Frontend: http://localhost:8080  Backend: http://localhost:50051" -ForegroundColor Green
            Write-Host "(Watching for further changes...)" -ForegroundColor DarkGray
        }
    }
} finally {
    # Cleanup watcher
    Unregister-Event -SourceIdentifier "KeyTalkFileChanged" -ErrorAction SilentlyContinue
    $watcher.Dispose()
}
