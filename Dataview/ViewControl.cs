using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Objects
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Linq;

    public class Nodes
    {
        public List<Node> NodesList { get; set; } = new List<Node>();
        
    }

    public class Node
    {
        public int AccountId { get; set; }
        public int Id { get; set; }
        public int NodeId { get; set; }
        public string? stringid { get; set; }
        public string? Name { get; set; }
        public OnNode? OnNode { get; set; }
        public OnLeaf? OnLeaf { get; set; }
        public OnExpand? OnExpand { get; set; }
        public dynamic? DRecords { get; set; }
        public List<object>? Records { get; set; }
        public string? Xml { get; set; }
    }

    public class OnNode
    {
        public DataViewer DataViewer { get; set; } = new DataViewer();

    }

    public class OnLeaf
    {
        public DataViewer DataViewer { get; set; } = new DataViewer();
    }

    public class OnExpand
    {
        public Group Group { get; set; } = new Group();
    }


    public class DataViewer
    {
        public List<Panel> Panels { get; set; } = new List<Panel>();
        public DataSource Datasource { get; set; }
    }

    public class DataSource 
    {
        public string ObjectType { get; set; }
        public string Endpoint { get; set; }
        public string Payload { get; set; }
        public string Namefrom { get; set; }
        public string Period { get; set; }
    }
    public class Panel
    {
        public string Id { get; set; }
        public Properties Properties { get; set; } = new Properties();
        public Component Component { get; set; }
    }

    public class Component
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string Datasource { get; set; }
        public Features Features { get; set; } = new Features();
        public List<Column> Columns { get; set; } = new List<Column>();
        public List<Column> Elements { get; set; } = new List<Column>();
        public List<Tab> Tabs { get; set; } = new List<Tab>();
        public List<Card> Cards { get; set; } = new List<Card>();
        public CntxMenu ContextMenu { get; set; } = new CntxMenu();
        public List<Control> Controls { get; set; } = new List<Control>();

    }

    public class Control
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public Component Component { get; set; }
    }
  
    public class Features
    {
        public bool Sorting { get; set; } = false;
        public bool Selection { get; set; }= false;
        public bool Checkbox { get; set; } = false;
        public bool Grouping { get; set; } = false;
        public string Gridlines { get; set; }
        public bool Filtering { get; set; } = false;
        public bool Pdf { get; set; } = false;
        public bool Excel { get; set; } = false;
    }

    public class Column
    {
        public string? Id { get; set; }
        public string? Field { get; set; }
        public string? Label { get; set; }
        public string? Width { get; set; }
        public string? Type { get; set; }
        public string? Edit { get; set; }
        public string? Format { get; set; }
        public string? Align { get; set; }
        public string? Sort { get; set; }
        public string? Where { get; set; }
        public bool HasTemplate { get; set; }
    }

    public class Tab
    {
        public string Id { get; set; }
        public string Label { get; set; }
        public Component Component { get; set; }
    }

    public class CntxMenu
    {
        public List<CntxtMenuItem> Items { get; set; } = new List<CntxtMenuItem>();
    }
    public class CntxtMenuItem
    {
        public string Label { get; set; }
        public string Action { get; set; }
        public string Icon { get; set; }
        public List<CntxtMenuItem> Items { get; set; }= new List<CntxtMenuItem>();
        public bool Check { get; set; }
        public string Id { get; set; }
        public string Group { get; set; }
        public int state { get; set; } = 1;
    }

    public class Properties
    {
        public string? Width { get; set; }
        public Aspect Aspect { get; set; } = new Aspect();
        public Location Location { get; set; } = new Location();
        public string? Format { get; set; }
    }


    public class Aspect
    {
        public string size { get; set; }
        public string Color { get; set; }
        public string Weight { get; set; }
    }

    public class Location
    {
        public string position { get; set; }
        public string left { get; set; }
        public string Top { get; set; }
    }

    public class Content
    {
        public string Value { get; set; }
    }

}
