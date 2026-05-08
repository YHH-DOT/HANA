using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using GMINMES.Util.Resources;

namespace GMINMES.Util.Handler
{
    public static class ResourceHandler
    {
        public static string GetMessageValue(string key)
        {
            try
            {
                //Assembly assembly = this.GetType().Assembly;
                ResourceManager rm = new ResourceManager("GMINMES.Util.Resources.MessageResource", typeof(MessageResource).Assembly);
                return rm.GetString(key);
            }
            catch
            {
                return null;
            }
        }
        public static string GetGridMenuValue(string key)
        {
            try
            {
                ResourceManager rm = new ResourceManager("GMINMES.Util.Resources.GridMenuResource", typeof(GridMenuResource).Assembly);
                return rm.GetString(key);
            }
            catch
            {
                return null;
            }
        }
        public static string GetGridEditorsValue(string key)
        {
            try
            {
                ResourceManager rm = new ResourceManager("GMINMES.Util.Resources.GridEditorsResource", typeof(GridEditorsResource).Assembly);
                return rm.GetString(key);
            }
            catch
            {
                return null;
            }
        }
        public static string GetColumnCaption(string key)
        {
            try
            {
                ResourceManager rm = new ResourceManager("GMINMES.Util.Resources.ColumnCaptionResource", typeof(GridEditorsResource).Assembly);
                string value = rm.GetString(key);
                if (String.IsNullOrEmpty(value))
                    value = "";				
                return value.Trim().Replace(" ","");
            }
            catch
            {
                return null;
            }
        }
        public static object GetViewResource(string key)
        {
            try
            {
                ResourceManager rm = new ResourceManager("GMINMES.Util.Properties.Resources", typeof(Properties.Resources).Assembly);
                return rm.GetObject(key);
            }
            catch
            {
                return null;
            }
        }
    }
}
