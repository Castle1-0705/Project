using UnityEngine;

public static class CPrint
{
    public static bool Enable = true;


    public static void Log(string msg)
    {
        if (!Enable)
        {
            return;
        }

        Debug.Log(msg);
    }


    public static void Warn(string msg)
    {
        if (!Enable)
        {
            return;
        }

        Debug.LogWarning($"[WARN] {msg}");
    }


    public static void Error(string msg)
    {
        if (!Enable)
        {
            return;
        }

        Debug.LogError($"[ERROR] {msg}");
    }


    public static void Success(string msg)
    {
        if (!Enable)
        {
            return;
        }

        Debug.Log($"[OK] {msg}");
    }
}