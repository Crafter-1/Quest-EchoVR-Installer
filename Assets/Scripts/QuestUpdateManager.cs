using System;
using System.IO;
using UnityEngine;

public class QuestUpdateManager : MonoBehaviour
{
    public const string EchoPackageName = "com.readyatdawn.r15";

    public string TargetRoot => GetTargetRoot();

    public bool FinalizePendingInstall(out string error)
    {
        return InstallVersionMarker.FinalizePending(
            GetTargetRoot(),
            GetInstalledEchoVersionCode(),
            out error);
    }

    public bool TryGetInstalledMarker(out InstallVersionMarkerData marker)
    {
        return InstallVersionMarker.TryReadFinal(GetTargetRoot(), out marker);
    }

    public static int GetInstalledEchoVersionCode()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var packageManager = activity.Call<AndroidJavaObject>("getPackageManager"))
            using (var packageInfo = packageManager.Call<AndroidJavaObject>(
                       "getPackageInfo", EchoPackageName, 0))
                return packageInfo == null ? 0 : packageInfo.Get<int>("versionCode");
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"[QuestUpdateManager] Could not read Echo version code: {exception.Message}");
            return 0;
        }
#else
        return 0;
#endif
    }

    private static string GetTargetRoot()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        return Path.Combine("/storage/emulated/0/Android/media", EchoPackageName);
#else
        return Path.Combine(Application.persistentDataPath, "EchoUpdateTest", EchoPackageName);
#endif
    }
}
