#!/bin/bash
# Play every ending at once with the test build.   script/endings.sh [fast|shots] [ending...]     logs and pictures in .work/end
cd "$(dirname "$0")/.."; R=$PWD; APP="$R/.work/test/Sam.app/Contents/MacOS/Make No Mistakes"; MODE=${1:-fast}; shift; ALL="paperclips pause board citation limit vibe lemon onebit sunset grass horse glazing reward deploy prologue"; mkdir -p .work/end
for e in ${@:-$ALL}; do rm -rf .work/end/$e .work/end/$e.log; X="-seen 0"; case $e in reward|deploy) X="-seen 5";; esac; S=""; [ $MODE = shots ] && S="-shots $R/.work/end/$e -pace ${PACE:-1.1} -w 960 -h 540"
  perl -e "alarm ${CAP:-90}; exec @ARGV" "$APP" -batchmode -ending $e -fast $X $S -limit 75 -logFile "$R/.work/end/$e.log" >/dev/null 2>&1 & done; wait
for e in ${@:-$ALL}; do grep -h "^AUTOPILOT" .work/end/$e.log | cut -c1-${W:-420} || echo "AUTOPILOT $e: no result"; done
