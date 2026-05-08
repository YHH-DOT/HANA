using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraGrid.Localization;
using GMINPOP.Util.Handler;

namespace GMINPOP.View.GridControls
{
    public class KoreanGridLocalizer: GridLocalizer
    {
        public override string Language
        {
            get { return "Korean"; }
        }
        public override string GetLocalizedString(GridStringId id)
        {
            try
            {
                string ret = ResourceHandler.GetGridMenuValue(id.ToString().Replace("GridStringId.", ""));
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
