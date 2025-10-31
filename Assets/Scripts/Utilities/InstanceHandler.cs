using System;
using System.Collections.Generic;
using UnityEngine;

public static class InstanceHandler
{
    private static Dictionary<Type, object> _instances = new Dictionary<Type, object>();

    public static void Register<T>(T instance)
    {
        var type = typeof(T);
        if (!_instances.ContainsKey(type))
            _instances[type] = instance;
        else
            Debug.LogWarning($"Instance of type {type} already registered. Overwriting.");
    }

    public static bool TryGet<T>(out T instance) where T : class
    {
        var type = typeof(T);
        if (_instances.TryGetValue(type, out var objInstance))
        {
            instance = (T)objInstance;
            return true;
        }

        instance = null;
        return false;
    }
    

    public static void Unregister<T>()
    {
        var type = typeof(T);
        if (_instances.ContainsKey(type))
            _instances.Remove(type);
    }
}