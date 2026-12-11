using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class NativeLoadTester : MonoBehaviour
{
    [DllImport("kernel32", SetLastError = true)]
    private static extern IntPtr LoadLibrary(string lpFileName);

    void Start()
    {
        string path = System.IO.Path.Combine(Application.dataPath, "Plugins", "x86_64", "hidapi.dll");
        Debug.Log("Trying LoadLibrary: " + path);
        IntPtr h = LoadLibrary(path);
        if (h == IntPtr.Zero)
        {
            int err = Marshal.GetLastWin32Error();
            Debug.LogError("LoadLibrary failed. GetLastWin32Error = " + err);
        }
        else
        {
            Debug.Log("LoadLibrary succeeded: " + h);
        }
    }
}