@echo off
gplex.exe /unicode SimpleLex.lex
if errorlevel 1 exit /b %errorlevel%
gppg.exe /no-lines /gplex SimpleYacc.y
exit /b %errorlevel%
