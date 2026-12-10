using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace CayOcagi.EditorTools
{
    // v1.2: Android (Google Play) derlemesi.
    //  - Menu: "Çay Ocağı/Android AAB üret (Google Play)" ve "Çay Ocağı/Derleme desteğini kontrol et"
    //  - Istek dosyasi: proje kokunde Build/istek.txt ("kontrol" ya da "android"); editor 2 sn'de bir bakar,
    //    isi yapar, sonucu Build/durum.txt'ye yazar (bilgisayar kontrolu ile menu tiklamadan derlemek icin).
    // Imzalama anahtari ve sifreleri REPO DISINDA: C:\Cay Ocagi\gizli\keystore.txt (anahtar=deger satirlari).
    [InitializeOnLoad]
    public static class COBuild
    {
        const string SecretFile = "C:/Cay Ocagi/gizli/keystore.txt";
        const string OutDir = "C:/Cay Ocagi/Build";
        static double next;

        static COBuild()
        {
            EditorApplication.update += Poll;
        }

        static string ReqPath => Path.Combine(Directory.GetCurrentDirectory(), "Build/istek.txt");
        static string StatusPath => Path.Combine(Directory.GetCurrentDirectory(), "Build/durum.txt");

        static void Poll()
        {
            if (EditorApplication.timeSinceStartup < next) return;
            next = EditorApplication.timeSinceStartup + 2.0;
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            if (!File.Exists(ReqPath)) return;
            string req;
            try { req = File.ReadAllText(ReqPath).Trim().ToLowerInvariant(); File.Delete(ReqPath); }
            catch (Exception) { return; }
            // derleme uzun surer: istegi bir sonraki kareye birak ki dosya silme islemi tamamlansin
            EditorApplication.delayCall += () =>
            {
                if (req.StartsWith("android")) BuildAndroid();
                else if (req.StartsWith("ios")) BuildIOS();
                else Check();
            };
        }

        static void Status(string s)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(StatusPath));
            File.WriteAllText(StatusPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\n" + s + "\n", Encoding.UTF8);
            Debug.Log("Cay Ocagi derleme: " + s);
        }

        [MenuItem("Çay Ocağı/Derleme desteğini kontrol et")]
        public static void Check()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Unity " + Application.unityVersion);
            sb.AppendLine("Android destegi: " + (BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android) ? "VAR" : "YOK"));
            sb.AppendLine("iOS destegi: " + (BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.iOS, BuildTarget.iOS) ? "VAR" : "YOK"));
            sb.AppendLine("Aktif hedef: " + EditorUserBuildSettings.activeBuildTarget);
            sb.AppendLine("Anahtar dosyasi: " + (File.Exists(SecretFile) ? "VAR" : "YOK"));
            sb.AppendLine("Paket adi: " + PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android));
            sb.AppendLine("Surum: " + PlayerSettings.bundleVersion + " (" + PlayerSettings.Android.bundleVersionCode + ")");
            Status(sb.ToString());
        }

        static bool LoadSecrets(out string keystore, out string alias, out string storePass, out string keyPass)
        {
            keystore = alias = storePass = keyPass = null;
            if (!File.Exists(SecretFile)) return false;
            foreach (var line in File.ReadAllLines(SecretFile))
            {
                int i = line.IndexOf('=');
                if (i <= 0) continue;
                string k = line.Substring(0, i).Trim(), v = line.Substring(i + 1).Trim();
                if (k == "keystore") keystore = v;
                else if (k == "alias") alias = v;
                else if (k == "storepass") storePass = v;
                else if (k == "keypass") keyPass = v;
            }
            return !string.IsNullOrEmpty(keystore) && File.Exists(keystore) && !string.IsNullOrEmpty(alias) && !string.IsNullOrEmpty(storePass);
        }

        static void ResolveAndroidDependencies()
        {
            try
            {
                // PlayServicesResolver [InitializeOnLoad] isaretli; TypeCache ile bulunur
                Type t = null;
                foreach (var c in TypeCache.GetTypesWithAttribute<InitializeOnLoadAttribute>())
                    if (c.FullName == "GooglePlayServices.PlayServicesResolver") { t = c; break; }
                var m = t?.GetMethod("ResolveSync", new[] { typeof(bool) });
                if (m == null) { Debug.LogWarning("Cay Ocagi: Android Resolver bulunamadi"); return; }
                bool ok = (bool)m.Invoke(null, new object[] { true });
                Debug.Log("Cay Ocagi: Android bagimliliklari cozuldu: " + ok);
            }
            catch (Exception e) { Debug.LogWarning("Cay Ocagi: Android Resolver hatasi: " + e.Message); }
        }

        [MenuItem("Çay Ocağı/Android AAB üret (Google Play)")]
        public static void BuildAndroid()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                Status("HATA: Unity'de Android Build Support modulu kurulu degil (Unity Hub > Installs > 6000.6.12f1 > Add modules > Android Build Support + OpenJDK + Android SDK & NDK).");
                return;
            }
            if (!LoadSecrets(out var ks, out var alias, out var sp, out var kp))
            {
                Status("HATA: imzalama anahtari bulunamadi: " + SecretFile);
                return;
            }
            Status("Android derlemesi basladi...");

            // Google Play gereksinimleri: IL2CPP + 64 bit, AAB, en yuksek hedef API
            var nt = NamedBuildTarget.Android;
            PlayerSettings.SetScriptingBackend(nt, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.SetManagedStrippingLevel(nt, ManagedStrippingLevel.Low);
            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = ks;
            PlayerSettings.Android.keystorePass = sp;
            PlayerSettings.Android.keyaliasName = alias;
            PlayerSettings.Android.keyaliasPass = string.IsNullOrEmpty(kp) ? sp : kp;
            PlayerSettings.Android.preferredInstallLocation = AndroidPreferredInstallLocation.Auto;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            EditorUserBuildSettings.buildAppBundle = true;

            // surum kodu: Build/android_build.txt varsa onu kullan (Play her yuklemede artan kod ister)
            string vcFile = Path.Combine(Directory.GetCurrentDirectory(), "Build/android_build.txt");
            if (File.Exists(vcFile) && int.TryParse(File.ReadAllText(vcFile).Trim(), out var vc)) PlayerSettings.Android.bundleVersionCode = vc;
            Directory.CreateDirectory(OutDir);
            string file = $"{OutDir}/CayOcagi-{PlayerSettings.bundleVersion}-{PlayerSettings.Android.bundleVersionCode}.aab";
            var opts = new BuildPlayerOptions
            {
                scenes = Array.ConvertAll(EditorBuildSettings.scenes, s => s.path),
                locationPathName = file,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None,
            };
            // Not: Android Resolver'i elle cagirmiyoruz (ResolveSync, EDM'nin otomatik cozme penceresiyle kilitleniyordu);
            // GvhProjectSettings AutoResolveOnBuild=True ile derleme sirasinda kendisi cozer.
            BuildReport rep;
            try { rep = BuildPipeline.BuildPlayer(opts); }
            catch (Exception e) { Status("HATA (istisna): " + e.Message); return; }
            finally
            {
                // sifreler proje ayarlarina kaydedilmesin
                PlayerSettings.Android.keystorePass = "";
                PlayerSettings.Android.keyaliasPass = "";
            }
            var sum = rep.summary;
            var sb = new StringBuilder();
            sb.AppendLine("SONUC: " + sum.result + "  sure: " + sum.totalTime + "  hata: " + sum.totalErrors + "  uyari: " + sum.totalWarnings);
            if (sum.result == BuildResult.Succeeded)
                sb.AppendLine("DOSYA: " + file + "  (" + (new FileInfo(file).Length / (1024f * 1024f)).ToString("0.0") + " MB)");
            foreach (var step in rep.steps)
                foreach (var m in step.messages)
                    if (m.type == LogType.Error || m.type == LogType.Exception)
                        sb.AppendLine("- " + m.content.Split('\n')[0]);
            Status(sb.ToString());
        }

        // v1.4: iOS -> Xcode projesi (Mac yok; derleme/imza/TestFlight GitHub Actions bulut Mac'inde).
        // Istek "ios": aktif hedef iOS degilse once gecer (domain reload sonrasi UNITY_IOS ile post-build derlensin),
        // istegi yeniden yazar, gecis bitince derler. Cikti: C:/Cay Ocagi/Build/iOS (her seferinde yeniden).
        public const string IosOut = "C:/Cay Ocagi/Build/iOS";

        [MenuItem("Çay Ocağı/iOS Xcode projesi üret (TestFlight)")]
        public static void BuildIOS()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.iOS, BuildTarget.iOS))
            {
                Status("HATA: Unity'de iOS Build Support modulu kurulu degil.");
                return;
            }
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS)
            {
                Status("Hedef iOS'a geciliyor (yeniden ice aktarma birkac dakika surebilir)...");
                File.WriteAllText(ReqPath, "ios");
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS);
                return;
            }
            Status("iOS (Xcode) derlemesi basladi...");
            var nt = NamedBuildTarget.iOS;
            PlayerSettings.SetScriptingBackend(nt, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(nt, ManagedStrippingLevel.Low);
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
            PlayerSettings.iOS.appleEnableAutomaticSigning = true;
            PlayerSettings.iOS.appleDeveloperTeamID = COProjectSetup.TeamId;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneOnly; // ilk surum yalniz iPhone (10 Ara)
            // build numarasi: Build/ios_build.txt varsa onu kullan (CI de ustune yazabilir)
            string bnFile = Path.Combine(Directory.GetCurrentDirectory(), "Build/ios_build.txt");
            if (File.Exists(bnFile)) { var bn = File.ReadAllText(bnFile).Trim(); if (bn.Length > 0) PlayerSettings.iOS.buildNumber = bn; }

            var opts = new BuildPlayerOptions
            {
                scenes = Array.ConvertAll(EditorBuildSettings.scenes, s => s.path),
                locationPathName = IosOut,
                target = BuildTarget.iOS,
                targetGroup = BuildTargetGroup.iOS,
                options = BuildOptions.None,
            };
            BuildReport rep;
            try { rep = BuildPipeline.BuildPlayer(opts); }
            catch (Exception e) { Status("HATA (istisna): " + e.Message); return; }
            var sum = rep.summary;
            var sb = new StringBuilder();
            sb.AppendLine("SONUC: " + sum.result + "  sure: " + sum.totalTime + "  hata: " + sum.totalErrors + "  uyari: " + sum.totalWarnings);
            if (sum.result == BuildResult.Succeeded)
                sb.AppendLine("KLASOR: " + IosOut + "  surum " + PlayerSettings.bundleVersion + " (" + PlayerSettings.iOS.buildNumber + ")");
            foreach (var step in rep.steps)
                foreach (var m in step.messages)
                    if (m.type == LogType.Error || m.type == LogType.Exception)
                        sb.AppendLine("- " + m.content.Split('\n')[0]);
            Status(sb.ToString());
        }
    }
}
