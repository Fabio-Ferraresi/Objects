using Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Objects
{
    public class Control
    {
        public string? id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public string? Width { get; set; }
        public string? CheckBox { get; set; }
        public string? Selection { get; set; }
        public string? Grouping { get; set; }
        public string? Pdf { get; set; }
        public string? Excel { get; set; }
        public string? Filtering { get; set; }
        public string? Gridlines { get; set; }
        public List<Column?>? Columns { get; set; }
        public List<object?>? Records { get; set; }
        public List<CntxtMenuItem?>? ContextMenu { get; set; }
        public List<Tab?>? Tabs { get; set; }
    }
}
