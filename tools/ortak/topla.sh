#!/bin/bash
# topla.sh <run id> <dal> <hedef klasor> : is bitince sonuc dalini kopyalar (dal sonradan ezilebilir)
R=repos/dsco-studio/${4:-ucteuc}
for i in $(seq 1 240); do s=$(gh api $R/actions/runs/$1 --jq '.status+" "+(.conclusion//"-")' 2>/dev/null); case "$s" in completed*) break;; esac; sleep 30; done
rm -rf $3; git clone -q --depth 1 -b $2 https://github.com/dsco-studio/${4:-ucteuc}.git $3 && echo "$(date +%H:%M) $1 $s -> $3 $(ls $3 | wc -l)" >> /home/claude/gece/topla.log
