#!/bin/bash
# imza_yukle.sh <oyun> : AAB'yi bulutta imzalat (imzala.yml), sonra Play kapali testine yukle
g=$1; R=repos/dsco-studio/dedemindeposu
gh api -X POST $R/actions/workflows/imzala.yml/dispatches -f ref=main -f "inputs[oyun]=$g" || exit 1; sleep 8
I=$(gh api "$R/actions/workflows/imzala.yml/runs?per_page=1" --jq '.workflow_runs[0].id')
for k in $(seq 1 90); do s=$(gh api $R/actions/runs/$I --jq '.status+" "+(.conclusion//"-")'); [[ $s == completed* ]] && break; sleep 5; done
echo "imza $g $I $s"; [[ $s == "completed success" ]] || exit 1
/tmp/play.sh "{\"islem\":\"yukle\",\"oyun\":\"$g\"}" 100 | tail -8
