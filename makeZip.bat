echo mml2vgm

rem 既存ファイルの削除
del /Q .\output\*.*

rem Remcoposer64のコピー
xcopy .\Remcoposer64.App\bin\Release\net10.0-windows\*.* .\output\Remcoposer64\ /E /R /Y /I /K

copy /Y .\CHANGE.txt .\output
copy /Y .\LICENSE.txt .\output
copy /Y .\README.md .\output
copy /Y .\OperationManual.txt .\output
copy /Y .\removeZoneIdent.bat .\output

del /Q .\output\*.pdb
del /Q .\output\Remcoposer64\*.pdb
del /Q .\output\*.wav
del /Q .\output\Remcoposer64\*.wav

pause
