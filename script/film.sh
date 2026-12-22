#!/bin/bash
# Film a piece of the game, frame by frame, with the test build:  script/film.sh <name> <ending|title> <from> <to> [extra player arguments]     frames and log in .work/film/<name>
cd "$(dirname "$0")/.."; R=$PWD; N=$1 E=$2 A=$3 B=$4; shift 4; D="$R/.work/film/$N"; rm -rf "$D"; mkdir -p "$D"; X="-ending $E -seen 0"; case $E in title) X="-title none";; reward|deploy) X="-ending $E -seen 5";; esac
perl -e 'alarm 500; exec @ARGV' "$R/.work/test/Sam.app/Contents/MacOS/Make No Mistakes" -batchmode $X -film "$A,$B" -shots "$D" -w ${W:-1920} -h ${H:-1080} "$@" -logFile "$D/log" >/dev/null 2>&1; echo "$N $(ls "$D" | grep -c jpg) frames"; grep '^FILM' "$D/log" | awk '{printf "%s %s(%s)  ", $2,$3,$4}'; echo
