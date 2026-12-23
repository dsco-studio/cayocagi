"""Cay, Hali, Ucte Uc: sutun + perde + iPad ayarlari."""
import re,os
S='/home/claude/gece/sablon/'
def oku(p): return open(p,encoding='utf-8').read()
def yaz(p,s): os.makedirs(os.path.dirname(p),exist_ok=True); open(p,'w',encoding='utf-8').write(s)
def d(p,*q):
    s=oku(p)
    for a,b,*n in q:
        c=s.count(a); assert c==(n[0] if n else 1),(p,a,c); s=s.replace(a,b)
    yaz(p,s)
G=[('CO','CayOcagi','/home/claude/cayocagi/CayOcagi/Assets/CayOcagi/','Assets/CayOcagi/'),('PH','PirilHali','/home/claude/dedemindeposu/PirilHali/Assets/PirilHali/','Assets/PirilHali/'),('UU','UcteUc','/home/claude/ucteuc/UcteUc/Assets/UcteUc/','Assets/UcteUc/')]
for P,NS,K,A in G:
    t=lambda s:s.replace('@P@',P).replace('@NS@',NS).replace('@TAM@',A+'Resources/Art/Acilis/acilis_tam.png').replace('@YATAY@',A+'Marka/acilis_yatay.png')
    yaz(K+f'Scripts/UI/{P}Sutun.cs',t(oku(S+'Sutun.cs'))); yaz(K+f'Editor/{P}IosPencere.cs',t(oku(S+'IosPencere.cs')))
    app=K+f'Scripts/{P}App.cs'
    d(app,('            canvasRt = (RectTransform)go.transform;\n',f'            canvasRt = {P}Sutun.Kur((RectTransform)go.transform);      // genis pencerede butun arayuz ortadaki sutunda kalir\n'),
        ('        void BuildCanvas()\n        {\n',f'        void BuildCanvas()\n        {{\n            {P}Sutun.Yonler();                                         // iPad: dort yon\n'))
    ui=K+f'Scripts/UI/{P}UI.cs'
    d(ui,('            rt.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height);\n            rt.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);\n',
          f'            float x0 = {P}Sutun.X0, w = Mathf.Max(1f, {P}Sutun.W);                        // yatayda sutuna gore\n            rt.anchorMin = new Vector2(Mathf.Clamp01((sa.xMin - x0) / w), sa.yMin / Screen.height);\n            rt.anchorMax = new Vector2(Mathf.Clamp01((sa.xMax - x0) / w), sa.yMax / Screen.height);\n'))
    b=K+f'Scripts/Game/{P}Board.cs'; s=oku(b); n=s.count('cam.aspect'); s=s.replace('cam.aspect',f'{P}Sutun.Oran'); yaz(b,s); print(P,'cam.aspect',n)
    ci=K+f'Editor/{P}CIBuild.cs'; s=oku(ci); assert s.count('PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneOnly;')==1,ci
    s=s.replace('PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneOnly;',f'PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad; PlayerSettings.iOS.requiresFullScreen = false;   // 23 Ara: iPad acik, pencere duzeni UI/{P}Sutun.cs'); yaz(ci,s)
    ed=K+f'Editor/{P}Editor.cs'; s=oku(ed); s=re.sub(r'PlayerSettings\.iOS\.requiresFullScreen = true;[^\n]*',f'PlayerSettings.iOS.requiresFullScreen = false;                // iPad pencere kipleri: UI/{P}Sutun.cs',s); s=s.replace('iOSTargetDevice.iPhoneOnly','iOSTargetDevice.iPhoneAndiPad'); yaz(ed,s)
    sp=K+f'Editor/{P}SplashSetup.cs'
    d(sp,(f'        const string Bg = "{A}Resources/Art/Acilis/acilis_tam.png";\n',f'        const string Bg = "{A}Resources/Art/Acilis/acilis_tam.png", BgYatay = "{A}Marka/acilis_yatay.png";   // uretim: genis.py\n'),
        ('            var bg = AsSprite(Bg, 2048);\n','            var bg = AsSprite(Bg, 2048); var by = AsSprite(BgYatay, 2048);\n'),('SplashScreen.background = bg;','SplashScreen.background = by != null ? by : bg;'))
    # sikistirma: perde kucuk, kayipsiz kalabilir
