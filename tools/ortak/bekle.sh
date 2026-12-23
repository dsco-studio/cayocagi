#!/bin/bash
# bekle.sh <run id> <ad> [depo] : is bitince gunluge yazar
R=repos/dsco-studio/${3:-ucteuc}
for i in $(seq 1 400); do s=$(gh api $R/actions/runs/$1 --jq '.status+" "+(.conclusion//"-")' 2>/dev/null); case "$s" in completed*) break;; esac; sleep 30; done
echo "$(date +%H:%M) $1 $s -> [$2]" >> /home/claude/gece/topla.log
