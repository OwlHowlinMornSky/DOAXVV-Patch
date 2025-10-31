@echo off & pushd %~dp0

bin\hexfind.exe 920a06bfc3b8b23ec3b8323e920a063f DOAX_VV.exe>nul || goto changed

set doax=-DOAX_VV-FOV修改备份.exe
set datetime=%date:~5,2%月%date:~8,2%日%time:~0,2%.%time:~3,2%.%time:~6,2%
set file=%datetime%%doax%
if exist DOAX_VV.a del DOAX_VV.a >nul 
copy DOAX_VV.exe DOAX_VV.a >nul 
ren DOAX_VV.a %file%

rem  提示 : "920a06bf"   "c3b8b23e"   "c3b8323e"   "920a063f"  第1和第3部分控制放大比例，其中第3部分的值越小所能达到的放大比例值就越大；第2和第4部分控制缩小比例，两个值相互制约，只有同时变大时，画面才能缩得更小，其中第2部分和实际所能达到的缩小比例相关，第4部分和拍照界面的控制条显示相关（注：均为小端模式，请自行转化）
bin\sfk.exe replace DOAX_VV.exe -yes -bin -pat /920a06bfc3b8b23ec3b8323e920a063ff366df3ecdcc4c3d/920a06bf00ddDB3F8888f83c00ddDB3Ff366df3eccccdc3c/
echo FOV限制修改成功
pause
goto exit

:changed
echo ........................................
echo FOV限制已经解锁过了？
echo ........................................
pause
goto exit

:exit