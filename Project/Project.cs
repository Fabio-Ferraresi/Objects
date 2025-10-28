using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Objects
{
    public class Project
    {
        [XmlAttribute] public int id { get; set; }
        [XmlAttribute] public string? Name { get; set; }
        [XmlAttribute] public Account? Account { get; set; }
        [XmlAttribute] public Company? Stakeholder { get; set; }
        [XmlAttribute] public DateTime StartDate { get; set; }
        [XmlAttribute] public DateTime EndDate { get; set; }
        [XmlAttribute] public Overview? Overview { get; set; }
        [XmlAttribute] public decimal? Quota { get; set; }
        [XmlAttribute] public Dictionary<string,List<ProjectDrawings>>? Drawings { get; set; }
        public string? xml { get; set; }
    }
    public class TaskData
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public string? TaskName { get; set; }
        public Company? Stakeholder { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Duration { get; set; }
        public int? ParentId { get; set; }
        public int Completed { get; set; }
        public int Planned { get; set; }
        public int Balance { get; set; }
        public int ActualDays { get; set; }
        public int ActualAccrued { get; set; }
    }

    public class Overview
    {
        [XmlAttribute] public FileItem? image { get; set; }
        [XmlAttribute] public string? use { get; set; }
        [XmlAttribute] public Plot? plot { get; set; }
        [XmlAttribute] public string? permit { get; set; }
        [XmlAttribute] public string? footprint { get; set; }
        [XmlAttribute] public string? far { get; set; }
    }
    public class Plot
    {
        [XmlAttribute] public FileItem? image { get; set; }
        [XmlAttribute] public string? address { get; set; }
        [XmlAttribute] public string? location { get; set; }
        [XmlAttribute] public string? area { get; set; }
    }

    public class ProjectDrawings
    {
        [XmlAttribute] public string? stringid { get; set; }
        [XmlAttribute] public string? title { get; set; }
        [XmlAttribute] public DateTime date { get; set; }
        [XmlAttribute] public string? designer { get; set; }
        [XmlAttribute] public string? id { get; set; }
        [XmlAttribute] public string? filetype { get; set; }
    }

    public class ObjectInfo
    {
        public string Id { get; set; } = "";
        public string Layer { get; set; } = "";
        public string Tag { get; set; } = "";
        public string Preview { get; set; } = "";
        public Dictionary<string, string> Attributes { get; set; } = new();

        // Hold extracted extended data / xdata-like values (flattened)
        public Dictionary<string, string> XData { get; set; } = new();
    }

}
