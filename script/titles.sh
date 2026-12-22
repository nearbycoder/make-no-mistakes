#!/bin/bash
# Photograph the title screen as it looks after each ending, with the test build. Pictures in .work/titles
cd "$(dirname "$0")/.."; R=$PWD; APP="$R/.work/test/Sam.app/Contents/MacOS/Make No Mistakes"; rm -rf .work/titles
for e in ${@:-none paperclips pause board citation limit vibe lemon onebit sunset grass horse glazing reward deploy}; do perl -e "alarm 70; exec @ARGV" "$APP" -batchmode -title $e -shots "$R/.work/titles" -w ${W:-1280} -h ${H:-720} -logFile "$R/.work/title_$e.log" >/dev/null 2>&1 & done; wait; grep -l "Exception" .work/title_*.log; ls .work/titles | wc -l
