using System;
using System.Collections.Generic;
using System.Text;

namespace SystemUpdate
{
    public class Destination
    {
        public Int64 Id { get; set; }
        public string ScriptName { get; set; }
        public string ScriptDetails { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime GenerateDate { get; set; }
    }
}
