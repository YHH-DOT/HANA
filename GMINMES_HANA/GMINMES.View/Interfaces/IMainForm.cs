using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using GMINMES.View.Bases;
using System.Windows.Forms;

namespace GMINMES.View.Interfaces
{
    public interface IMainForm
    {
		void SetFormTitle();

        void SetMessage(string message);

        int GetExistsChildForm(string childName);

        void OpenForm(object id, Image tabImage);

        DataTable GetFormInfoData(object id);

        BaseForm CreateForm(string assemblyName, string namespaceName, string instanceName);

        void ClearAlarmList();
    }
}
