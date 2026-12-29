#if UNITY_ANDROID
using System.IO;
using UnityEditor.Android;
using UnityEngine;

// Android 8+ uses adaptive icon layers. In particular, headless builds can
// leave Unity's launcher resources in place despite the default project icon.
public sealed class AndroidLauncher : IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 1000;
    public void OnPostGenerateGradleAndroidProject(string library)
    {
        string res = Path.GetFullPath(Path.Combine(library, "../launcher/src/main/res"));
        string drawable = Directory.CreateDirectory(Path.Combine(res, "drawable-nodpi")).FullName;
        string adaptive = Directory.CreateDirectory(Path.Combine(res, "mipmap-anydpi-v26")).FullName;
        File.Copy(Path.Combine(Application.dataPath, "Rail.png"),
                  Path.Combine(drawable, "junction_rail.png"), true);
        string fallback = Directory.CreateDirectory(Path.Combine(res, "mipmap-anydpi")).FullName;
        File.WriteAllText(Path.Combine(fallback, "app_icon.xml"),
@"<bitmap xmlns:android=""http://schemas.android.com/apk/res/android"" android:src=""@drawable/junction_rail"" android:gravity=""fill"" />");
        // Leave a bleed around the 72dp launcher mask in the 108dp adaptive canvas.
        File.WriteAllText(Path.Combine(adaptive, "app_icon.xml"),
@"<adaptive-icon xmlns:android=""http://schemas.android.com/apk/res/android"">
  <background android:drawable=""@drawable/junction_rail"" />
  <foreground>
    <inset android:drawable=""@drawable/junction_rail"" android:inset=""13%"" />
  </foreground>
</adaptive-icon>");
        Debug.Log("Midnight Junction adaptive launcher installed at " + adaptive);
    }
}
#endif
