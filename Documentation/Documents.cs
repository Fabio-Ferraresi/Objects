
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Objects
{
    public class Document
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public decimal? Amount { get; set; }
        public string Currency { get; set; }

        public static Document FromXml(XElement element)
        {
            return new Document
            {
                Type = element.Attribute("type")?.Value,
                Name = element.Attribute("name")?.Value,
                Date = DateTime.Parse(element.Attribute("date")?.Value ?? string.Empty),
                Amount = element.Attribute("amount") != null
                    ? decimal.Parse(element.Attribute("amount").Value)
                    : (decimal?)null,
                Currency = element.Attribute("currency")?.Value
            };
        }

        public override string ToString()
        {
            var amountInfo = Amount.HasValue
                ? $", Amount={Amount} {Currency}"
                : string.Empty;
            return $"Document(Type={Type}, Name={Name}, Date={Date:yyyy-MM-dd}{amountInfo})";
        }
    }

    public class Documents
    {
        public List<Document> Items { get; set; }

        public Documents()
        {
            Items = new List<Document>();
        }

        public static Documents FromXml(XElement element)
        {
            var documents = new Documents();
            var docElements = element.Elements("Document");

            foreach (var docElement in docElements)
            {
                documents.Items.Add(Document.FromXml(docElement));
            }

            return documents;
        }

        public List<Document> GetByType(string docType)
        {
            return Items.Where(d => d.Type == docType).ToList();
        }

        public int Count => Items.Count;

        public override string ToString()
        {
            return $"Documents(Count={Items.Count})";
        }
    }
}