#!/bin/bash
# dal_yaz.sh <klasor> <depo> <dal> <mesaj> : klasordeki dosyalari tek kayitlik dal olarak yazar (magaza gorselleri)
set -e; T=$(mktemp -d /tmp/dalXXXX); cp -r $1/. $T/; cd $T; git init -q; git add -A; git -c user.name="Serkan Karahan" -c user.email="dsco.studio@icloud.com" commit -qm "$4"
git push -q -f https://github.com/dsco-studio/$2.git HEAD:$3 2>&1 | grep -v "remote:\|acknowledgments\|negotiation" || true; echo "$2/$3 $(ls $T | wc -l) dosya"; rm -rf $T
