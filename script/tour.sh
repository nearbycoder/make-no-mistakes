#!/bin/bash
# Photograph every place in script/tour.txt with the test build, then make contact sheets in .work/tour
cd "$(dirname "$0")/.."; R=$PWD; APP="$R/.work/test/Sam.app/Contents/MacOS/Make No Mistakes"; [ -e "$APP" ] || APP=$(ls $R/.work/test/Sam.app/Contents/MacOS/* | head -1); rm -rf .work/tour; mkdir -p .work/tour; S=${1:-script/tour.txt}
split -l 9 "$S" .work/tour/part_; i=0; for p in .work/tour/part_*; do nice -n 15 perl -e "alarm 80; exec @ARGV" "$APP" -batchmode -tour "$R/$p" -shots "$R/.work/tour/s$i" -w ${W:-1280} -h ${H:-720} -logFile "$R/.work/tour/log$i" >/dev/null 2>&1 & i=$((i+1)); while [ $(jobs -rp | wc -l) -ge ${JOBS:-3} ]; do sleep .3; done; done; wait; grep -h AUTOPILOT .work/tour/log*
