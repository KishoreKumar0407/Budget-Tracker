$path = "E:\Ollama\ollama.exe"
$seconds = 0
Write-Output "Waiting for Ollama to install on E:\..."

while (!(Test-Path $path) -and $seconds -lt 240) {
    Start-Sleep -Seconds 2
    $seconds += 2
}

if (Test-Path $path) {
    Write-Output "Ollama installed on E:\! Configuring environment and downloading model..."
    
    # Force the models directory to E:\OllamaModels
    $env:OLLAMA_MODELS = "E:\OllamaModels"
    
    # Start Ollama server in background
    Start-Process -FilePath $path -ArgumentList "serve" -NoNewWindow
    Start-Sleep -Seconds 5
    
    # Pull model
    Write-Output "Downloading qwen3:8b model (this will take a while, progress is written to pull_output.txt)..."
    & $path pull qwen3:8b
    Write-Output "Successfully downloaded model qwen3:8b!"
} else {
    Write-Output "Timed out waiting for installation in E:\Ollama\ollama.exe."
}
