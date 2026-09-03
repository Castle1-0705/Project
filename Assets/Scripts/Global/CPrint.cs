using System.Collections.Generic;
using UnityEngine;

public static class CPrint
{
    public static bool Enable = true;

    private static readonly HashSet<string> _onceSet = new HashSet<string>();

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

    public static void CheckNull(object obj, string msg)
    {
        if (obj != null)
        {
            return;
        }

        Warn($"[NULL] {msg}");
    }

    public static void Once(string key, string msg)
    {
        if (!Enable)
        {
            return;
        }

        if (_onceSet.Contains(key))
        {
            return;
        }

        _onceSet.Add(key);

        Warn($"[ONCE] {msg}");
    }

    public static void OnceClear()
    {
        _onceSet.Clear();
    }
}