using System;
using System.Collections.Generic;
using System.Linq;

namespace GMINPOP.Models
{
    [Serializable]
    public class DataStore<T> : Dictionary<string, T>
    {
        public T GetData(string key)
        {
            T val;
            if (base.TryGetValue(key, out val))
                return val;
            else
                return default(T);
        }

        public T GetData(int index)
        {
            int i = 0;
            foreach (var pair in this)
            {
                if (i == index)
                    return pair.Value;
                i++;
            }
            return default(T);
        }
    }
}
