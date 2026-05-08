using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace GMINPOP.Util.Handler
{
    public class AppConfigHandler
    {
        /// <summary>
        /// App.Config의 값을 읽어온다.
        /// </summary>
        /// <param name="key">키값</param>
        /// <returns></returns>
        public static string GetValue(string key)
        {
            try
            {
                string result;
                AppSettingsReader config = new AppSettingsReader();
                result = ((string)(config.GetValue(key, typeof(string))));

                return result;
            }
            catch
            {
                return null;
            }
        }
    }
}
