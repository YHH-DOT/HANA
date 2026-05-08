using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GMINPOP.Util.Handler
{
    public class RegistryHandler
    {
        public static string GetValue(string path, string key, string defalutValue = "")
        {
            try
            {
                string keyPath = String.Format(@"{0}\{1}", Consts.MainPath, path);
                RegistryKey reg = Registry.CurrentUser.OpenSubKey(keyPath, true);
                if (reg == null)
                {
                    reg = Registry.CurrentUser.CreateSubKey(keyPath);
                }

                if (reg.GetValue(key) == null)
                {
                    SetValue(path, key, defalutValue);
                    return reg.GetValue(key).ToString();
                }
                else
                {
                    return reg.GetValue(key).ToString();
                }
            }
            catch
            {
                return null;
            }
        }

        public static T GetValueEx<T>(string path, string key, T defalutValue = default(T))
        {
            try
            {
                string keyPath = String.Format(@"{0}\{1}", Consts.MainPath, path);
                RegistryKey reg = Registry.CurrentUser.OpenSubKey(keyPath, true);
                if (reg == null)
                {
                    reg = Registry.CurrentUser.CreateSubKey(keyPath);
                }

                if (reg.GetValue(key) == null)
                {
                    SetValueEx(path, key, defalutValue);
                    return (T)Convert.ChangeType(reg.GetValue(key), typeof(T));
                }
                else
                {
                    if (typeof(T).BaseType == typeof(Enum))
                    {
                        return (T)Convert.ChangeType(Enum.Parse(typeof(T), reg.GetValue(key).ToString()), typeof(T));
                    }
                    else
                    {
                        return (T)Convert.ChangeType(reg.GetValue(key), typeof(T));
                    }
                }
                
            }
            catch
            {
                return default(T);
            }
        }

        public static bool GetValueBool(string path, string key)
        {
            try
            {
                string keyPath = String.Format(@"{0}\{1}", Consts.MainPath, path);
                RegistryKey reg = Registry.CurrentUser.OpenSubKey(keyPath, true);
                if (reg == null)
                {
                    reg = Registry.CurrentUser.CreateSubKey(keyPath);
                }
                return Convert.ToBoolean(reg.GetValue(key));
            }
            catch
            {
                return false;
            }
        }

        public static void SetValue(string path, string key, string value)
        {
            string keyPath = String.Format(@"{0}\{1}", Consts.MainPath, path);
            RegistryKey reg = Registry.CurrentUser.OpenSubKey(keyPath, true);
            if (reg == null)
            {
                reg = Registry.CurrentUser.CreateSubKey(keyPath);
            }
            reg.SetValue(key, value?? "");
        }

        public static void SetValue(string path, string key, int value)
        {
            string keyPath = String.Format(@"{0}\{1}", Consts.MainPath, path);
            RegistryKey reg = Registry.CurrentUser.OpenSubKey(keyPath, true);
            if (reg == null)
            {
                reg = Registry.CurrentUser.CreateSubKey(keyPath);
            }
            reg.SetValue(key, value);
        }

        public static void SetValue(string path, string key, decimal value)
        {
            string keyPath = String.Format(@"{0}\{1}", Consts.MainPath, path);
            RegistryKey reg = Registry.CurrentUser.OpenSubKey(keyPath, true);
            if (reg == null)
            {
                reg = Registry.CurrentUser.CreateSubKey(keyPath);
            }
            reg.SetValue(key, value);
        }
        public static void SetValue(string path, string key, bool value)
        {
            string keyPath = String.Format(@"{0}\{1}", Consts.MainPath, path);
            RegistryKey reg = Registry.CurrentUser.OpenSubKey(keyPath, true);
            if (reg == null)
            {
                reg = Registry.CurrentUser.CreateSubKey(keyPath);
            }
            reg.SetValue(key, value);
        }

        public static void SetValueEx(string path, string key, object value)
        {
            string keyPath = String.Format(@"{0}\{1}", Consts.MainPath, path);
            RegistryKey reg = Registry.CurrentUser.OpenSubKey(keyPath, true);
            if (reg == null)
            {
                reg = Registry.CurrentUser.CreateSubKey(keyPath);
            }
            reg.SetValue(key, value);
        }
    }
}
