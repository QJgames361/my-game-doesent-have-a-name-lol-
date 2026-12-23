@echo off
title A Lenda da Lua Partida
cd /d "%~dp0"
where javac >nul 2>nul
if errorlevel 1 (
  echo Java nao foi encontrado.
  echo Instale um JDK e tente abrir este arquivo novamente.
  echo.
  echo Download: https://adoptium.net/temurin/releases/
  pause
  exit /b 1
)
javac Main.java
if errorlevel 1 (
  echo.
  echo Nao foi possivel compilar o jogo.
  pause
  exit /b 1
)
java Main
echo.
pause
