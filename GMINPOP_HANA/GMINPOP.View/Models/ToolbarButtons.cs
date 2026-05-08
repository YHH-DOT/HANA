using System;
using System.Collections.Generic;
using System.Linq;

namespace GMINPOP.View.Models
{
    public class ToolbarButtons
    {
        public bool New { get; set; }
        public bool Copy { get; set; }
        public bool Save { get; set; }
        public bool SaveAndClose { get; set; }
        public bool SaveAndNew { get; set; }
        public bool Cancel { get; set; }
        public bool Delete { get; set; }
        public bool Confirm { get; set; }
        public bool Validate { get; set; }
        public bool Refresh { get; set; }
        public bool Previous { get; set; }
        public bool Next { get; set; }
        public bool Download { get; set; }
        public bool Export { get; set; }
        public bool Preview { get; set; }
        public bool Print { get; set; }

        public ToolbarButtons()
        {
            New = true;
            Copy = false;
            Save = true;
            SaveAndClose = true;
            SaveAndNew = true;
            Cancel = true;
            Delete = true;
            Confirm = false;
            Validate = false;
            Refresh = true;
            Previous = true;
            Next = true;
            Download = true;
            Export = true;
            Preview = true;
            Print = true;
        }
    }
}
