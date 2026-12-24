#!/bin/bash
# "Sira Bende" ureticisi (NuGet'siz). ./derle.sh && dotnet out/sira.dll ../../../CayOcagi/Assets/CayOcagi/Resources/Levels/levels.json <cikis.json> 50
cd "$(dirname "$0")"; C=../../../CayOcagi/Assets/CayOcagi/Scripts/Core
CSC=$(ls /usr/lib/dotnet/sdk/*/Roslyn/bincore/csc.dll | head -1); RT=$(ls -d /usr/lib/dotnet/shared/Microsoft.NETCore.App/8.* | head -1)
REFS=""; for f in $RT/*.dll; do case $(basename $f) in Microsoft.VisualBasic*|*Native*) ;; *) REFS="$REFS -r:$f";; esac; done
mkdir -p out; dotnet $CSC -nologo -noconfig -nostdlib -optimize+ -langversion:9.0 -target:exe $REFS -out:out/sira.dll stub.cs prog.cs $C/CORules.cs $C/COSolver.cs 2>&1 | grep -v warning | head -20
printf '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"%s"}}}' "$(basename $RT)" > out/sira.runtimeconfig.json
