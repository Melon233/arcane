@echo off
setlocal enabledelayedexpansion

REM ===============================
REM 配置区
REM ===============================
set PROTOC=..\Tools\protoc-33.2-win64\bin\protoc.exe
set PROTO_DIR=..\Configs\Protos
set OUT_DIR=..\Scripts\Game\Generate\Protobuf

echo ========================================
echo [%date% %time%] Proto Generate Start
echo ========================================

echo [INFO] Using protoc: %PROTOC%
echo [INFO] Proto dir   : %PROTO_DIR%
echo [INFO] Output dir  : %OUT_DIR%

if not exist "%OUT_DIR%" (
    echo [INFO] Create output dir
    mkdir "%OUT_DIR%"
)

for %%f in (%PROTO_DIR%\*.proto) do (
    echo [INFO] Compiling %%~nxf
    "%PROTOC%" ^
        --proto_path="%PROTO_DIR%" ^
        --csharp_out="%OUT_DIR%" ^
        "%%f"

    if errorlevel 1 (
        echo [ERROR] Failed to compile %%~nxf
        echo [ERROR] Proto Generate Aborted
        pause
        exit /b 1
    )
)

echo ========================================
echo [%date% %time%] Proto Generate Finished
echo ========================================
pause
