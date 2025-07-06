using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;

namespace Objects
{
    /// <summary>
    /// Represents a document item with fully dynamic attributes
    /// </summary>
    public class XItem : DynamicObject
    {
        private readonly Dictionary<string, object?> _attributes = new();

        public XItem() { }

        public XItem(IDictionary<string, string> attributes)
        {
            foreach (var kvp in attributes)
                SetAttribute(kvp.Key, kvp.Value);
        }

        public void SetAttribute(string name, string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                _attributes[name] = null;
                return;
            }

            _attributes[name] = ConvertValue(value);
        }

        public T? GetAttribute<T>(string name)
        {
            if (_attributes.TryGetValue(name, out var value))
            {
                if (value is T typedValue)
                    return typedValue;

                try
                {
                    return (T?)Convert.ChangeType(value, typeof(T));
                }
                catch
                {
                    return default;
                }
            }
            return default;
        }

        public object? GetAttribute(string name)
        {
            _attributes.TryGetValue(name, out var value);
            return value;
        }

        public bool HasAttribute(string name)
        {
            return _attributes.ContainsKey(name) && _attributes[name] != null;
        }

        public IEnumerable<string> GetAttributeNames()
        {
            return _attributes.Keys;
        }

        public IReadOnlyDictionary<string, object?> GetAllAttributes()
        {
            return _attributes;
        }

        public Dictionary<string, object?> ToDictionary()
        {
            return new Dictionary<string, object?>(_attributes);
        }

        private object ConvertValue(string value)
        {
            if (Guid.TryParse(value, out var guid))
                return guid;

            if (DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                return date;

            if (decimal.TryParse(value, out var decimalValue))
                return decimalValue;

            if (int.TryParse(value, out var intValue))
                return intValue;

            if (bool.TryParse(value, out var boolValue))
                return boolValue;

            return value;
        }

        public override bool TryGetMember(GetMemberBinder binder, out object? result)
        {
            result = GetAttribute(binder.Name);
            return true;
        }

        public override bool TrySetMember(SetMemberBinder binder, object? value)
        {
            _attributes[binder.Name] = value;
            return true;
        }

        public override IEnumerable<string> GetDynamicMemberNames()
        {
            return _attributes.Keys;
        }

        public override string ToString()
        {
            return string.Join(", ", _attributes
                .Where(a => a.Value != null)
                .Select(kvp =>
                {
                    var valueStr = kvp.Value switch
                    {
                        DateTime dt => dt.ToString("yyyy-MM-dd"),
                        decimal dec => dec.ToString("N2"),
                        _ => kvp.Value?.ToString()
                    };
                    return $"{kvp.Key}: {valueStr}";
                }));
        }
    }

    public class XGroup
    {
        public string StringId { get; set; } = string.Empty;
        public List<XItem> Items { get; set; } = new();

        public XGroup(string stringId)
        {
            StringId = stringId;
        }

        public void AddItem(XItem item)
        {
            Items.Add(item);
        }

        public IEnumerable<XItem> GetItemsByType(string docType)
        {
            return Items.Where(item =>
                item.GetAttribute<string>("type")?.Equals(docType, StringComparison.OrdinalIgnoreCase) == true);
        }

        public IEnumerable<XItem> GetItemsWithAttribute(string attributeName)
        {
            return Items.Where(item => item.HasAttribute(attributeName));
        }

        public IEnumerable<XItem> GetItemsWhereAttributeEquals(string attributeName, object value)
        {
            return Items.Where(item =>
            {
                var attrValue = item.GetAttribute(attributeName);
                return attrValue?.Equals(value) == true;
            });
        }

        public IEnumerable<object> GetUniqueAttributeValues(string attributeName)
        {
            return Items
                .Where(item => item.HasAttribute(attributeName))
                .Select(item => item.GetAttribute(attributeName))
                .Where(value => value != null)!
                .Distinct()!;
        }

        public XGroupDto ToDto()
        {
            return new XGroupDto
            {
                StringId = this.StringId,
                Items = this.Items.Select(i => i.ToDictionary()).ToList()
            };
        }
    }

    public class XTree
    {
        public string Name { get; set; } = string.Empty;
        public List<XGroup> XGroups { get; set; } = new();

        public XTree(string name)
        {
            Name = name;
        }

        public void AddGroup(XGroup group)
        {
            XGroups.Add(group);
        }

        public XGroup? GetGroupByStringId(string stringId)
        {
            return XGroups.FirstOrDefault(g => g.StringId.Equals(stringId, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<XItem> GetAllItems()
        {
            return XGroups.SelectMany(g => g.Items);
        }

        public IEnumerable<XItem> GetItemsByType(string docType)
        {
            return XGroups.SelectMany(g => g.GetItemsByType(docType));
        }

        public IEnumerable<string> GetAllDocumentTypes()
        {
            return GetAllItems()
                .Select(item => item.GetAttribute<string>("type"))
                .Where(type => !string.IsNullOrEmpty(type))
                .Distinct()!;
        }

        public decimal GetTotalAmount()
        {
            return GetAllItems()
                .Where(item => item.HasAttribute("amount"))
                .Sum(item => item.GetAttribute<decimal>("amount"));
        }

        public IEnumerable<string> GetAllAttributeNames()
        {
            return GetAllItems()
                .SelectMany(item => item.GetAttributeNames())
                .Distinct()
                .OrderBy(name => name);
        }

        public IEnumerable<XItem> SearchItemsByAttribute(string attributeName, object value)
        {
            return GetAllItems().Where(item =>
            {
                var attrValue = item.GetAttribute(attributeName);
                return attrValue?.Equals(value) == true;
            });
        }

        public XTreeDto ToDto()
        {
            return new XTreeDto
            {
                Name = this.Name,
                XGroups = this.XGroups.Select(g => g.ToDto()).ToList()
            };
        }
    }

    public static class XMLParser
    {
        public static XTree ParseXmlString(string xmlString, string section)
        {
            var doc = XDocument.Parse(xmlString);
            return ParseElements(doc.Root!, section);
        }

        public static XTree ParseXmlFile(string filePath, string section)
        {
            var doc = XDocument.Load(filePath);
            return ParseElements(doc.Root!, section);
        }

        private static XTree ParseElements(XElement element, string section)
        {
            var xelement = new XTree(element.Attribute("name")?.Value ?? "");

            var xmlElement = element.Element(section);
            if (xmlElement != null)
            {
                foreach (var groupElement in xmlElement.Elements("Group"))
                {
                    var group = ParseGroup(groupElement);
                    xelement.AddGroup(group);
                }
            }

            return xelement;
        }

        private static XGroup ParseGroup(XElement groupElement)
        {
            var group = new XGroup(groupElement.Attribute("stringid")?.Value ?? "");

            foreach (var itemElement in groupElement.Elements("Item"))
            {
                var item = ParseItem(itemElement);
                group.AddItem(item);
            }

            return group;
        }

        private static XItem ParseItem(XElement itemElement)
        {
            var item = new XItem();

            foreach (var attribute in itemElement.Attributes())
            {
                item.SetAttribute(attribute.Name.LocalName, attribute.Value);
            }

            return item;
        }
    }

    /// <summary>
    /// DTO for frontend-safe representation of XTree
    /// </summary>
    public class XTreeDto
    {
        public string Name { get; set; } = string.Empty;
        public List<XGroupDto> XGroups { get; set; } = new();
    }

    public class XGroupDto
    {
        public string StringId { get; set; } = string.Empty;
        public List<Dictionary<string, object?>> Items { get; set; } = new();
    }
}


//using Objects;
//using System;
//using System.Collections.Generic;
//using System.Dynamic;
//using System.Globalization;
//using System.Linq;
//using System.Text.Json;
//using System.Text.Json.Serialization;
//using System.Xml.Linq;

//namespace Objects
//{
//    /// <summary>
//    /// Represents a document item with fully dynamic attributes
//    /// </summary>
//    public class XItem : DynamicObject
//    {
//        private readonly Dictionary<string, object?> _attributes = new Dictionary<string, object?>();

//        public XItem()
//        {
//        }

//        public XItem(IDictionary<string, string> attributes)
//        {
//            foreach (var kvp in attributes)
//            {
//                SetAttribute(kvp.Key, kvp.Value);
//            }
//        }

//        /// <summary>
//        /// Set an attribute value with automatic type conversion
//        /// </summary>
//        public void SetAttribute(string name, string? value)
//        {
//            if (string.IsNullOrEmpty(value))
//            {
//                _attributes[name] = null;
//                return;
//            }

//            Console.WriteLine($"Setting {name} = {value}");
//            _attributes[name] = string.IsNullOrEmpty(value) ? null : ConvertValue(value);
//            // Try to convert to appropriate type
//            //_attributes[name] = ConvertValue(value);
//        }

//        /// <summary>
//        /// Get an attribute value
//        /// </summary>
//        public T? GetAttribute<T>(string name)
//        {
//            if (_attributes.TryGetValue(name, out var value))
//            {
//                if (value is T typedValue)
//                    return typedValue;

//                // Try to convert
//                try
//                {
//                    return (T?)Convert.ChangeType(value, typeof(T));
//                }
//                catch
//                {
//                    return default(T);
//                }
//            }
//            return default(T);
//        }

//        /// <summary>
//        /// Get an attribute value as object
//        /// </summary>
//        public object? GetAttribute(string name)
//        {
//            _attributes.TryGetValue(name, out var value);
//            return value;
//        }

//        /// <summary>
//        /// Check if attribute exists
//        /// </summary>
//        public bool HasAttribute(string name)
//        {
//            return _attributes.ContainsKey(name) && _attributes[name] != null;
//        }

//        /// <summary>
//        /// Get all attribute names
//        /// </summary>
//        public IEnumerable<string> GetAttributeNames()
//        {
//            return _attributes.Keys;
//        }

//        /// <summary>
//        /// Get all attributes as dictionary
//        /// </summary>
//        public IReadOnlyDictionary<string, object?> GetAllAttributes()
//        {
//            return _attributes;
//        }

//        /// <summary>
//        /// Convert string value to appropriate type
//        /// </summary>
//        private object ConvertValue(string value)
//        {
//            // Try Guid first
//            if (Guid.TryParse(value, out var guid))
//                return guid;

//            // Try DateTime (ISO format)
//            if (DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
//                return date;

//            // Try decimal
//            if (decimal.TryParse(value, out var decimalValue))
//                return decimalValue;

//            // Try int
//            if (int.TryParse(value, out var intValue))
//                return intValue;

//            // Try bool
//            if (bool.TryParse(value, out var boolValue))
//                return boolValue;

//            // Default to string
//            return value;
//        }

//        // Dynamic object implementation for property access
//        public override bool TryGetMember(GetMemberBinder binder, out object? result)
//        {
//            result = GetAttribute(binder.Name);
//            return true;
//        }

//        public override bool TrySetMember(SetMemberBinder binder, object? value)
//        {
//            _attributes[binder.Name] = value;
//            return true;
//        }

//        public override IEnumerable<string> GetDynamicMemberNames()
//        {
//            return _attributes.Keys;
//        }

//        public override string ToString()
//        {
//            var parts = new List<string>();
//            foreach (var kvp in _attributes.Where(a => a.Value != null))
//            {
//                var valueStr = kvp.Value switch
//                {
//                    DateTime dt => dt.ToString("yyyy-MM-dd"),
//                    decimal dec => dec.ToString("N2"),
//                    _ => kvp.Value.ToString()
//                };
//                parts.Add($"{kvp.Key}: {valueStr}");
//            }
//            return string.Join(", ", parts);
//        }
//    }

//    /// <summary>
//    /// Represents a group 
//    /// </summary>
//    public class XGroup
//    {
//        public string StringId { get; set; } = string.Empty;
//        public List<XItem> Items { get; set; } = new List<XItem>();

//        public XGroup(string stringId)
//        {
//            StringId = stringId;
//        }

//        /// <summary>
//        /// Add a document item to this group
//        /// </summary>
//        public void AddItem(XItem item)
//        {
//            Items.Add(item);
//        }

//        /// <summary>
//        /// Get all items of a specific type
//        /// </summary>
//        public IEnumerable<XItem> GetItemsByType(string docType)
//        {
//            return Items.Where(item =>
//                item.GetAttribute<string>("type")?.Equals(docType, StringComparison.OrdinalIgnoreCase) == true);
//        }

//        /// <summary>
//        /// Get items that have a specific attribute
//        /// </summary>
//        public IEnumerable<XItem> GetItemsWithAttribute(string attributeName)
//        {
//            return Items.Where(item => item.HasAttribute(attributeName));
//        }

//        /// <summary>
//        /// Get items where an attribute matches a value
//        /// </summary>
//        public IEnumerable<XItem> GetItemsWhereAttributeEquals(string attributeName, object value)
//        {
//            return Items.Where(item =>
//            {
//                var attrValue = item.GetAttribute(attributeName);
//                return attrValue?.Equals(value) == true;
//            });
//        }

//        /// <summary>
//        /// Get all unique values for a specific attribute
//        /// </summary>
//        public IEnumerable<object> GetUniqueAttributeValues(string attributeName)
//        {
//            return Items
//                .Where(item => item.HasAttribute(attributeName))
//                .Select(item => item.GetAttribute(attributeName))
//                .Where(value => value != null)
//                .Distinct()!;
//        }
//    }

//    /// <summary>
//    /// Main operation class containing all document groups
//    /// </summary>
//    public class XTree
//    {
//        public string Name { get; set; } = string.Empty;
//        public List<XGroup> XGroups { get; set; } = new List<XGroup>();

//        public XTree(string name)
//        {
//            Name = name;
//        }

//        /// <summary>
//        /// Add a document group to this operation
//        /// </summary>
//        public void AddGroup(XGroup group)
//        {
//            XGroups.Add(group);
//        }

//        /// <summary>
//        /// Get a specific document group by its stringid
//        /// </summary>
//        public XGroup? GetGroupByStringId(string stringId)
//        {
//            return XGroups.FirstOrDefault(g => g.StringId.Equals(stringId, StringComparison.OrdinalIgnoreCase));
//        }

//        /// <summary>
//        /// Get all document items from all groups
//        /// </summary>
//        public IEnumerable<XItem> GetAllItems()
//        {
//            return XGroups.SelectMany(g => g.Items);
//        }

//        /// <summary>
//        /// Get all items of a specific type across all groups
//        /// </summary>
//        public IEnumerable<XItem> GetItemsByType(string docType)
//        {
//            return XGroups.SelectMany(g => g.GetItemsByType(docType));
//        }

//        /// <summary>
//        /// Get all unique document types in this operation
//        /// </summary>
//        public IEnumerable<string> GetAllDocumentTypes()
//        {
//            return GetAllItems()
//                .Select(item => item.GetAttribute<string>("type"))
//                .Where(type => !string.IsNullOrEmpty(type))
//                .Distinct()!;
//        }

//        /// <summary>
//        /// Get total amount for all items with amounts
//        /// </summary>
//        public decimal GetTotalAmount()
//        {
//            return GetAllItems()
//                .Where(item => item.HasAttribute("amount"))
//                .Sum(item => item.GetAttribute<decimal>("amount"));
//        }

//        /// <summary>
//        /// Get all unique attribute names across all items
//        /// </summary>
//        public IEnumerable<string> GetAllAttributeNames()
//        {
//            return GetAllItems()
//                .SelectMany(item => item.GetAttributeNames())
//                .Distinct()
//                .OrderBy(name => name);
//        }

//        /// <summary>
//        /// Search items by attribute value
//        /// </summary>
//        public IEnumerable<XItem> SearchItemsByAttribute(string attributeName, object value)
//        {
//            return GetAllItems().Where(item =>
//            {
//                var attrValue = item.GetAttribute(attributeName);
//                return attrValue?.Equals(value) == true;
//            });
//        }
//    }

//    /// <summary>
//    /// Parser to create Tree objects from XML
//    /// </summary>
//    public static class XMLParser
//    {
//        /// <summary>
//        /// Parse XML string and return Tree object
//        /// </summary>
//        public static XTree ParseXmlString(string xmlString, string Section)
//        {
//            var doc = XDocument.Parse(xmlString);
//            return ParseElements(doc.Root!, Section);
//        }

//        /// <summary>
//        /// Parse XML file and return Tree object
//        /// </summary>
//        public static XTree ParseXmlFile(string filePath, string Section)
//        {
//            var doc = XDocument.Load(filePath);
//            return ParseElements(doc.Root!,Section);
//        }

//        /// <summary>
//        /// Parse Tree element
//        /// </summary>
//        private static XTree ParseElements(XElement Element, string Section)
//        {
//            var xelement = new XTree(Element.Attribute("name")?.Value ?? "");

//            // Find x element
//            var xmlElement = Element.Element(Section);
//            if (xmlElement != null)
//            {
//                // Parse each Group
//                foreach (var groupElement in xmlElement.Elements("Group"))
//                {
//                    var group = ParseGroup(groupElement);
//                    xelement.AddGroup(group);
//                }
//            }

//            return xelement;
//        }

//        /// <summary>
//        /// Parse group element
//        /// </summary>
//        private static XGroup ParseGroup(XElement groupElement)
//        {
//            var group = new XGroup(groupElement.Attribute("stringid")?.Value ?? "");

//            // Parse each Item
//            foreach (var itemElement in groupElement.Elements("Item"))
//            {
//                var item = ParseItem(itemElement);
//                group.AddItem(item);
//            }

//            return group;
//        }

//        /// <summary>
//        /// Parse item element with all its attributes dynamically
//        /// </summary>
//        private static XItem ParseItem(XElement itemElement)
//        {
//            var item = new XItem();

//            // Set all attributes dynamically
//            foreach (var attribute in itemElement.Attributes())
//            {
//                item.SetAttribute(attribute.Name.LocalName, attribute.Value);
//            }

//            return item;
//        }
//    }
//}


//public class XItemJsonConverter : JsonConverter<XItem>
//{
//    public override XItem? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
//    {
//        // Deserialization is not needed for your API response
//        throw new NotImplementedException();
//    }

//    public override void Write(Utf8JsonWriter writer, XItem value, JsonSerializerOptions options)
//    {
//        writer.WriteStartObject();

//        foreach (var kvp in value.GetAllAttributes())
//        {
//            writer.WritePropertyName(kvp.Key);
//            JsonSerializer.Serialize(writer, kvp.Value, options);
//        }

//        writer.WriteEndObject();
//    }
//}