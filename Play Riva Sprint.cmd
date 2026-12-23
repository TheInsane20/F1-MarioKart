@echo off
setlocal
cd /d "%~dp0"
set "GODOT_FOLDER=%USERPROFILE%\Downloads\Godot_v4.7-stable_mono_win64\Godot_v4.7-stable_mono_win64"
set "GODOT_EXE=%GODOT_FOLDER%\Godot_v4.7-stable_mono_win64.exe"
if not exist "%GODOT_EXE%" (
  echo Open project.godot with Godot 4.7 .NET and press F5.
  pause
  exit /b 1
)
if not exist ".godot\mono\temp\bin\Debug\RivaSprint.dll" (
  dotnet build RivaSprint.csproj --verbosity quiet
  if errorlevel 1 (
    pause
    exit /b 1
  )
)
if not exist ".godot\imported\*.ctex" (
  "%GODOT_FOLDER%\Godot_v4.7-stable_mono_win64_console.exe" --headless --path "%CD%" --import
)
start "" "%GODOT_EXE%" --path "%CD%" --windowed --resolution 1280x720
endlocal
