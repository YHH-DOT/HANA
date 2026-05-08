using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraEditors.Controls;
using GMINPOP.Util.Handler;

namespace GMINPOP.View.GridControls
{
    public class KoreanEditorsLocalizer: Localizer
    {
        public override string Language
        {
            get { return "Korean"; }
        }
        public override string GetLocalizedString(StringId id)
        {
            try
            {
                string ret = ResourceHandler.GetGridEditorsValue(id.ToString().Replace("StringId.", ""));
                if (String.IsNullOrEmpty(ret) || ret.Equals(id))
                    ret = base.GetLocalizedString(id);
                return ret;
            }
            catch
            {
                return base.GetLocalizedString(id);
            }
        }
    }
}
