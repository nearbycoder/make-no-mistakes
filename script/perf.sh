#!/bin/bash
# How hard does every place work the machine?   script/perf.sh [quality 0|1]     one at a time, so nothing else gets in the way
cd "$(dirname "$0")/.."; R=$PWD; Q=${1:-1}; APP="$R/.work/test/Sam.app/Contents/MacOS/Make No Mistakes"; grep -v '^$' script/tour.txt > .work/perf.txt
perl -e 'alarm 170; exec @ARGV' "$APP" -batchmode -tour "$R/.work/perf.txt" -shots "$R/.work/perfs" -clean -perf ${N:-30} -q $Q -w ${W:-1920} -h ${H:-1080} -logFile "$R/.work/perf$Q.log" >/dev/null 2>&1
grep -h '^PERF' .work/perf$Q.log | sort -k3 -rn | awk '{printf "%-13s %6.2f ms, worst %6.2f, processor %5.2f   parts %5d   triangles %5dk   lamps with shadows %d\n",$2,$3,$4,$5,$6,$7,$8}'
