using System;
using System.Collections.Generic;
using System.Text;

namespace FactPDA.Models
{
    public class Login : BaseModel
    {
        public string LOGIN_ID { get; set; }
        public string PWD { get; set; }
        public string EMP_NO { get; set; }
        public string EMP_NM { get; set; }
        public string ORG_NO { get; set; }
        public string ORG_NM { get; set; }
        public string MSECT_CD { get; set; }
        public string MSECT_NM { get; set; }
    }
}
