using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace CayOcagi.EditorTools
{
    // v2.0: Bulut derlemesi (GitHub Actions, .github/workflows/derle.yml).
    // Unity komut satiriyla cagrilir:
    //   Unity -batchmode -quit -projectPath CayOcagi -buildTarget WebGL -executeMethod CayOcagi.EditorTools.COCIBuild.Run -ciHedef webgl
    // Cikti: <depo>/build/<Hedef>. Gizli bilgiler (Android imzasi) yalnizca ortam degiskenlerinden okunur,
    // proje ayarlarina YAZILMAZ.
    public static class COCIBuild
    {
        static string Arg(string name)
        {
            var a = Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++) if (a[i] == name) return a[i + 1];
            return null;
        }

        static string Env(string k) => Environment.GetEnvironmentVariable(k);

        static string[] Scenes => Array.ConvertAll(EditorBuildSettings.scenes, s => s.path);

        static string OutRoot => Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "build"));

        public static void Run()
        {
            string hedef = (Arg("-ciHedef") ?? Env("CI_HEDEF") ?? "webgl").ToLowerInvariant();
            Debug.Log("COCIBuild: hedef = " + hedef);
            COSplashSetup.Apply();
            BuildReport rep;
            try
            {
                switch (hedef)
                {
                    case "android": rep = Android(); break;
                    case "ios": rep = Ios(); break;
                    case "ekran": rep = WebGL(); break;   // ekran turu: WebGL + basliksiz Chrome
                    case "video": rep = WebGL(); break;   // tanitim videosu: WebGL + kare kare kayit
                    default: rep = WebGL(); break;
                }
            }
            catch (Exception e)
            {
                Debug.LogError("COCIBuild: istisna: " + e);
                EditorApplication.Exit(2);
                return;
            }
            var sum = rep.summary;
            Debug.Log($"COCIBuild: SONUC {sum.result}  sure {sum.totalTime}  hata {sum.totalErrors}  uyari {sum.totalWarnings}  boyut {sum.totalSize / (1024f * 1024f):0.0} MB");
            foreach (var step in rep.steps)
                foreach (var m in step.messages)
                    if (m.type == LogType.Error || m.type == LogType.Exception)
                        Debug.LogError("COCIBuild hata: " + m.content.Split('\n')[0]);
            EditorApplication.Exit(sum.result == BuildResult.Succeeded ? 0 : 1);
        }

        // Tarayicida oynanabilir onizleme. Sikistirma kapali: dosyalar herhangi bir yerde (ek ayar gerekmeden) sunulabilsin.
        static BuildReport WebGL()
        {
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            // -f 'inputs[ek]=astc': telefon tarayicisi icin ASTC dokular (iPhone DXT acamaz; dokular bellekte 4-6 kat buyurdu)
            if (System.Environment.GetEnvironmentVariable("WEBGL_DOKU") == "astc") EditorUserBuildSettings.webGLBuildSubtarget = WebGLTextureSubtarget.ASTC;
            PlayerSettings.WebGL.decompressionFallback = false;
            PlayerSettings.WebGL.dataCaching = false;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Low);
            string dir = Path.Combine(OutRoot, "WebGL");
            Directory.CreateDirectory(dir);
            return BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = dir,
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL,
                options = BuildOptions.None,
            });
        }

        // v2.0 test: ekran turu icin Linux oyuncusu (CI'da sanal ekranda calistirilip goruntu alinir)
        static BuildReport Linux()
        {
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.defaultScreenWidth = 720; PlayerSettings.defaultScreenHeight = 1560;
            string dir = Path.Combine(OutRoot, "Linux");
            Directory.CreateDirectory(dir);
            return BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = Path.Combine(dir, "CayOcagi.x86_64"),
                target = BuildTarget.StandaloneLinux64,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None,
            });
        }

        static BuildReport Android()
        {
            var nt = NamedBuildTarget.Android;
            PlayerSettings.SetScriptingBackend(nt, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.SetManagedStrippingLevel(nt, ManagedStrippingLevel.Low);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            EditorUserBuildSettings.buildAppBundle = true;

            string vc = Env("ANDROID_VERSION_CODE");
            if (int.TryParse(vc, out var code) && code > 0) PlayerSettings.Android.bundleVersionCode = code;

            // imza: GitHub gizli bilgileri (base64 anahtar dosyasi + sifreler). Yoksa imzasiz (yalnizca deneme) derler.
            string ksB64 = Env("ANDROID_KEYSTORE_BASE64");
            string ksPath = null;
            if (!string.IsNullOrEmpty(ksB64))
            {
                // Unity 6.6 proje disindaki (gecici klasor) anahtar yolunu bulamiyor -> proje kokune yaz (git'te *.keystore yok sayilir)
                ksPath = Path.GetFullPath("cayocagi-upload.keystore");
                var bytes = Convert.FromBase64String(ksB64.Trim().Replace("\r", "").Replace("\n", "").Replace(" ", ""));
                File.WriteAllBytes(ksPath, bytes);
                Debug.Log("COCIBuild: anahtar " + bytes.Length + " bayt -> " + ksPath + " var=" + File.Exists(ksPath));
                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = "cayocagi-upload.keystore";
                PlayerSettings.Android.keystorePass = Env("ANDROID_KEYSTORE_PASS");
                PlayerSettings.Android.keyaliasName = Env("ANDROID_KEYALIAS_NAME");
                string kp = Env("ANDROID_KEYALIAS_PASS");
                PlayerSettings.Android.keyaliasPass = string.IsNullOrEmpty(kp) ? Env("ANDROID_KEYSTORE_PASS") : kp;
            }
            else
            {
                Debug.LogWarning("COCIBuild: ANDROID_KEYSTORE_BASE64 yok -> imzasiz deneme derlemesi (Play'e yuklenemez)");
                PlayerSettings.Android.useCustomKeystore = false;
            }

            string dir = Path.Combine(OutRoot, "Android");
            Directory.CreateDirectory(dir);
            string file = Path.Combine(dir, $"CayOcagi-{PlayerSettings.bundleVersion}-{PlayerSettings.Android.bundleVersionCode}.aab");
            try
            {
                return BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = Scenes,
                    locationPathName = file,
                    target = BuildTarget.Android,
                    targetGroup = BuildTargetGroup.Android,
                    options = BuildOptions.None,
                });
            }
            finally
            {
                PlayerSettings.Android.keystorePass = "";
                PlayerSettings.Android.keyaliasPass = "";
                if (ksPath != null && File.Exists(ksPath)) File.Delete(ksPath);
            }
        }

        // Xcode projesi: imza/derleme/TestFlight Mac'te (Codemagic ya da cayocagi-ios) yapilir.
        static BuildReport Ios()
        {
            var nt = NamedBuildTarget.iOS;
            PlayerSettings.SetScriptingBackend(nt, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(nt, ManagedStrippingLevel.Low);
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
            PlayerSettings.iOS.appleEnableAutomaticSigning = true;
            PlayerSettings.iOS.appleDeveloperTeamID = COProjectSetup.TeamId;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad; PlayerSettings.iOS.requiresFullScreen = false;   // 23 Ara: iPad acik, pencere duzeni UI/COSutun.cs
            string bn = Env("IOS_BUILD_NUMBER");
            if (!string.IsNullOrEmpty(bn)) PlayerSettings.iOS.buildNumber = bn;
            string dir = Path.Combine(OutRoot, "iOS");
            Directory.CreateDirectory(dir);
            return BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = dir,
                target = BuildTarget.iOS,
                targetGroup = BuildTargetGroup.iOS,
                options = BuildOptions.None,
            });
        }
    }
}
