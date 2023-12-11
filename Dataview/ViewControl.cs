using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Objects
{
    public class ViewControl
    {
        public Selector? Selector { get; set; }
        public Viewer? Viewer { get; set; }
    }

    public class Selector
    {
        public String? Collection { get; set; }
        public object? PayLoad { get; set; }
        public List<Control?>? Components { get; set; }
        public List<Claim?>? Properties { get; set; }
        public XElement? CntxtMenu { get; set; }
        public IEnumerable<object>? SelectedObjects { get; set; }
    }

    public class Control
    {
        public string? Type { get; set; }
        public List<Column?>? Columns { get; set; }
        public List<Tab?>? Tabs { get; set; }
    }


    public class Column
    {
        public string? Name { get; set; }
        public string? Label { get; set; }
        public string? Format { get; set; }
        public String? Width { get; set; }
    }

    public class Tab
    {
        public string? Label { get; set; }

    }

    public class Viewer
    {
        public string? Type { get; set; }
        public List<Control?>? Components { get; set; }
        public List<Claim?>? Properties { get; set; }
        public XElement? CntxtMenu { get; set; }

    }
}
