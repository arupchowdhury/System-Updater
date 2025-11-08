using System;
using System.Collections.Generic;
using System.Text;

namespace SystemUpdate
{
    public class Source
    {
        public Int32 Id { get; set; }
        public string ScriptName { get; set; }
        public string ScriptDetails { get; set; }
        public DateTime CreateDate { get; set; }
        public bool IsExecuted { get; set; }
    }
}
