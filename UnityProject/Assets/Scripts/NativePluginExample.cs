using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class NativePluginExample : MonoBehaviour
{
    //The string dll should match the name of your plugin
#if UNITY_IOS
    const string dll = "__Internal";
#else
    const string dll = "NativePlugin";
#endif

    [DllImport(dll)]
    private static extern void SeedRandomizer();

    [DllImport(dll)]
    private static extern int DieRoll(int sides);

    [DllImport(dll)]
    private static extern float Add(float a, float b);

    [DllImport(dll)]
    private static extern float Random();

    [DllImport(dll)]
    private static extern IntPtr HelloWorld();

    void Update()
    {
        SeedRandomizer();

        Debug.Log(Add(3.2f, 4.5f).ToString());
        Debug.Log(DieRoll(20).ToString());
        Debug.Log(Random().ToString());
        Debug.Log(Marshal.PtrToStringAnsi(HelloWorld()));
    }
}
