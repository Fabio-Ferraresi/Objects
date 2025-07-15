using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace Objects
{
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
            _attributes[name] = string.IsNullOrEmpty(value) ? null : ConvertValue(value);
        }

        public T? GetAttribute<T>(string name)
        {
            if (_attributes.TryGetValue(name, out var value))
            {
                if (value is T typedValue)
                    return typedValue;

                try
                {
                    var targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
                    return (T?)Convert.ChangeType(value, targetType);
                }
                catch
                {
                    return default;
                }
            }
            return default;
        }

        public object? GetAttribute(string name) =>
            _attributes.TryGetValue(name, out var value) ? value : null;

        public bool HasAttribute(string name) =>
            _attributes.ContainsKey(name) && _attributes[name] != null;

        public IEnumerable<string> GetAttributeNames() => _attributes.Keys;

        public IReadOnlyDictionary<string, object?> GetAllAttributes() => _attributes;

        public Dictionary<string, object?> ToDictionary() => new(_attributes);

        private object ConvertValue(string value)
        {
            if (Guid.TryParse(value, out var guid)) return guid;
            if (DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)) return date;
            if (decimal.TryParse(value, out var dec)) return dec;
            if (int.TryParse(value, out var intVal)) return intVal;
            if (bool.TryParse(value, out var boolVal)) return boolVal;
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

        public override IEnumerable<string> GetDynamicMemberNames() => _attributes.Keys;

        public override string ToString()
        {
            return string.Join(", ", _attributes
                .Where(a => a.Value != null)
                .Select(kvp =>
                {
                    var valueStr = kvp.Value switch
                    {
                        DateTime dt => dt.ToString("yyyy-MM-dd"),
                        decimal dec => dec.ToString("N2", CultureInfo.InvariantCulture),
                        _ => kvp.Value?.ToString()
                    };
                    return $"{kvp.Key}: {valueStr}";
                }));
        }

        public XItemDto ToDto(XGroupDto parent) => new()
        {
            Id = GetAttribute<string>("id") ?? string.Empty,
            Name = GetAttribute<string>("name") ?? string.Empty,
            Properties = ToDictionary(),
            Parent = parent
        };
    }

    public class XGroup
    {
        public string StringId { get; set; } = string.Empty;
        public List<XItem> Items { get; set; } = new();

        public XGroup(string stringId)
        {
            StringId = stringId;
        }

        public void AddItem(XItem item) => Items.Add(item);

        public IEnumerable<XItem> GetItemsByType(string docType) =>
            Items.Where(item => item.GetAttribute<string>("type")?.Equals(docType, StringComparison.OrdinalIgnoreCase) == true);

        public IEnumerable<XItem> GetItemsWithAttribute(string attributeName) =>
            Items.Where(item => item.HasAttribute(attributeName));

        public IEnumerable<XItem> GetItemsWhereAttributeEquals(string attributeName, object value) =>
            Items.Where(item => item.GetAttribute(attributeName)?.Equals(value) == true);

        public IEnumerable<object> GetUniqueAttributeValues(string attributeName) =>
            Items.Where(item => item.HasAttribute(attributeName))
                 .Select(item => item.GetAttribute(attributeName))
                 .Where(value => value != null)
                 .Distinct()!;

        public XGroupDto ToDto()
        {
            var dto = new XGroupDto
            {
                StringId = this.StringId,
                DisplayName = this.StringId,
                Properties = new Dictionary<string, object?>()
            };
            foreach (var item in this.Items)
                dto.Items.Add(item.ToDto(dto));
            return dto;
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

        public void AddGroup(XGroup group) => XGroups.Add(group);

        public XGroup? GetGroupByStringId(string stringId) =>
            XGroups.FirstOrDefault(g => g.StringId.Equals(stringId, StringComparison.OrdinalIgnoreCase));

        public IEnumerable<XItem> GetAllItems() => XGroups.SelectMany(g => g.Items);

        public IEnumerable<XItem> GetItemsByType(string docType) =>
            XGroups.SelectMany(g => g.GetItemsByType(docType));

        public IEnumerable<string> GetAllDocumentTypes() =>
            GetAllItems()
                .Select(item => item.GetAttribute<string>("type"))
                .Where(type => !string.IsNullOrEmpty(type))
                .Distinct();

        public decimal GetTotalAmount() =>
            GetAllItems()
                .Where(item => item.HasAttribute("amount"))
                .Sum(item => item.GetAttribute<decimal?>("amount") ?? 0);

        public IEnumerable<string> GetAllAttributeNames() =>
            GetAllItems()
                .SelectMany(item => item.GetAttributeNames())
                .Distinct()
                .OrderBy(name => name);

        public IEnumerable<XItem> SearchItemsByAttribute(string attributeName, object value) =>
            GetAllItems().Where(item => item.GetAttribute(attributeName)?.Equals(value) == true);

        public XTreeDto ToDto() => new()
        {
            Name = this.Name,
            XGroups = new ObservableCollection<XGroupDto>(this.XGroups.Select(g => g.ToDto()))
        };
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
                item.SetAttribute(attribute.Name.LocalName, attribute.Value);
            return item;
        }
    }

    public class XTreeDto : INotifyPropertyChanged
    {
        private string _name = string.Empty;
        private ObservableCollection<XGroupDto> _xGroups = new();

        public string Name
        {
            get => _name;
            set => SetField(ref _name, value);
        }

        public ObservableCollection<XGroupDto> XGroups
        {
            get => _xGroups;
            set => SetField(ref _xGroups, value);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null!) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null!)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }

    public class XGroupDto : INotifyPropertyChanged
    {
        private string _stringId = string.Empty;
        private string _displayName = string.Empty;
        private ObservableCollection<XItemDto> _items = new();
        private bool _isExpanded = true;
        private Dictionary<string, object?> _properties = new();

        public string StringId
        {
            get => _stringId;
            set => SetField(ref _stringId, value);
        }

        public string DisplayName
        {
            get => _displayName;
            set => SetField(ref _displayName, value);
        }

        public ObservableCollection<XItemDto> Items
        {
            get => _items;
            set => SetField(ref _items, value);
        }

        public bool IsExpanded
        {
            get => _isExpanded;
            set => SetField(ref _isExpanded, value);
        }

        public Dictionary<string, object?> Properties
        {
            get => _properties;
            set => SetField(ref _properties, value);
        }

        public bool HasChildren => Items?.Count > 0;
        public int Level => 0;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null!) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null!)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }

    public class XItemDto : INotifyPropertyChanged
    {
        private string _id = string.Empty;
        private string _name = string.Empty;
        private Dictionary<string, object?> _properties = new();
        private XGroupDto? _parent;

        public string Id
        {
            get => _id;
            set => SetField(ref _id, value);
        }

        public string Name
        {
            get => _name;
            set => SetField(ref _name, value);
        }

        public Dictionary<string, object?> Properties
        {
            get => _properties;
            set => SetField(ref _properties, value);
        }

        public XGroupDto? Parent
        {
            get => _parent;
            set => SetField(ref _parent, value);
        }

        public bool HasChildren => false;
        public int Level => 1;
        public string ParentId => Parent?.StringId ?? string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null!) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null!)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}





//using System;
//using System.Collections.Generic;
//using System.Dynamic;
//using System.Globalization;
//using System.Linq;
//using System.Xml.Linq;

//namespace Objects
//{
//    /// <summary>
//    /// Represents a document item with fully dynamic attributes
//    /// </summary>
//    public class XItem : DynamicObject
//    {
//        private readonly Dictionary<string, object?> _attributes = new();

//        public XItem() { }

//        public XItem(IDictionary<string, string> attributes)
//        {
//            foreach (var kvp in attributes)
//                SetAttribute(kvp.Key, kvp.Value);
//        }

//        public void SetAttribute(string name, string? value)
//        {
//            if (string.IsNullOrEmpty(value))
//            {
//                _attributes[name] = null;
//                return;
//            }

//            _attributes[name] = ConvertValue(value);
//        }

//        public T? GetAttribute<T>(string name)
//        {
//            if (_attributes.TryGetValue(name, out var value))
//            {
//                if (value is T typedValue)
//                    return typedValue;

//                try
//                {
//                    return (T?)Convert.ChangeType(value, typeof(T));
//                }
//                catch
//                {
//                    return default;
//                }
//            }
//            return default;
//        }

//        public object? GetAttribute(string name)
//        {
//            _attributes.TryGetValue(name, out var value);
//            return value;
//        }

//        public bool HasAttribute(string name)
//        {
//            return _attributes.ContainsKey(name) && _attributes[name] != null;
//        }

//        public IEnumerable<string> GetAttributeNames()
//        {
//            return _attributes.Keys;
//        }

//        public IReadOnlyDictionary<string, object?> GetAllAttributes()
//        {
//            return _attributes;
//        }

//        public Dictionary<string, object?> ToDictionary()
//        {
//            return new Dictionary<string, object?>(_attributes);
//        }

//        private object ConvertValue(string value)
//        {
//            if (Guid.TryParse(value, out var guid))
//                return guid;

//            if (DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
//                return date;

//            if (decimal.TryParse(value, out var decimalValue))
//                return decimalValue;

//            if (int.TryParse(value, out var intValue))
//                return intValue;

//            if (bool.TryParse(value, out var boolValue))
//                return boolValue;

//            return value;
//        }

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
//            return string.Join(", ", _attributes
//                .Where(a => a.Value != null)
//                .Select(kvp =>
//                {
//                    var valueStr = kvp.Value switch
//                    {
//                        DateTime dt => dt.ToString("yyyy-MM-dd"),
//                        decimal dec => dec.ToString("N2"),
//                        _ => kvp.Value?.ToString()
//                    };
//                    return $"{kvp.Key}: {valueStr}";
//                }));
//        }
//    }

//    public class XGroup
//    {
//        public string StringId { get; set; } = string.Empty;
//        public List<XItem> Items { get; set; } = new();

//        public XGroup(string stringId)
//        {
//            StringId = stringId;
//        }

//        public void AddItem(XItem item)
//        {
//            Items.Add(item);
//        }

//        public IEnumerable<XItem> GetItemsByType(string docType)
//        {
//            return Items.Where(item =>
//                item.GetAttribute<string>("type")?.Equals(docType, StringComparison.OrdinalIgnoreCase) == true);
//        }

//        public IEnumerable<XItem> GetItemsWithAttribute(string attributeName)
//        {
//            return Items.Where(item => item.HasAttribute(attributeName));
//        }

//        public IEnumerable<XItem> GetItemsWhereAttributeEquals(string attributeName, object value)
//        {
//            return Items.Where(item =>
//            {
//                var attrValue = item.GetAttribute(attributeName);
//                return attrValue?.Equals(value) == true;
//            });
//        }

//        public IEnumerable<object> GetUniqueAttributeValues(string attributeName)
//        {
//            return Items
//                .Where(item => item.HasAttribute(attributeName))
//                .Select(item => item.GetAttribute(attributeName))
//                .Where(value => value != null)!
//                .Distinct()!;
//        }

//        public XGroupDto ToDto()
//        {
//            return new XGroupDto
//            {
//                StringId = this.StringId,
//                Items = this.Items.Select(i => i.ToDictionary()).ToList()
//            };
//        }
//    }

//    public class XTree
//    {
//        public string Name { get; set; } = string.Empty;
//        public List<XGroup> XGroups { get; set; } = new();

//        public XTree(string name)
//        {
//            Name = name;
//        }

//        public void AddGroup(XGroup group)
//        {
//            XGroups.Add(group);
//        }

//        public XGroup? GetGroupByStringId(string stringId)
//        {
//            return XGroups.FirstOrDefault(g => g.StringId.Equals(stringId, StringComparison.OrdinalIgnoreCase));
//        }

//        public IEnumerable<XItem> GetAllItems()
//        {
//            return XGroups.SelectMany(g => g.Items);
//        }

//        public IEnumerable<XItem> GetItemsByType(string docType)
//        {
//            return XGroups.SelectMany(g => g.GetItemsByType(docType));
//        }

//        public IEnumerable<string> GetAllDocumentTypes()
//        {
//            return GetAllItems()
//                .Select(item => item.GetAttribute<string>("type"))
//                .Where(type => !string.IsNullOrEmpty(type))
//                .Distinct()!;
//        }

//        public decimal GetTotalAmount()
//        {
//            return GetAllItems()
//                .Where(item => item.HasAttribute("amount"))
//                .Sum(item => item.GetAttribute<decimal>("amount"));
//        }

//        public IEnumerable<string> GetAllAttributeNames()
//        {
//            return GetAllItems()
//                .SelectMany(item => item.GetAttributeNames())
//                .Distinct()
//                .OrderBy(name => name);
//        }

//        public IEnumerable<XItem> SearchItemsByAttribute(string attributeName, object value)
//        {
//            return GetAllItems().Where(item =>
//            {
//                var attrValue = item.GetAttribute(attributeName);
//                return attrValue?.Equals(value) == true;
//            });
//        }

//        public XTreeDto ToDto()
//        {
//            return new XTreeDto
//            {
//                Name = this.Name,
//                XGroups = this.XGroups.Select(g => g.ToDto()).ToList()
//            };
//        }
//    }

//    public static class XMLParser
//    {
//        public static XTree ParseXmlString(string xmlString, string section)
//        {
//            var doc = XDocument.Parse(xmlString);
//            return ParseElements(doc.Root!, section);
//        }

//        public static XTree ParseXmlFile(string filePath, string section)
//        {
//            var doc = XDocument.Load(filePath);
//            return ParseElements(doc.Root!, section);
//        }

//        private static XTree ParseElements(XElement element, string section)
//        {
//            var xelement = new XTree(element.Attribute("name")?.Value ?? "");

//            var xmlElement = element.Element(section);
//            if (xmlElement != null)
//            {
//                foreach (var groupElement in xmlElement.Elements("Group"))
//                {
//                    var group = ParseGroup(groupElement);
//                    xelement.AddGroup(group);
//                }
//            }

//            return xelement;
//        }

//        private static XGroup ParseGroup(XElement groupElement)
//        {
//            var group = new XGroup(groupElement.Attribute("stringid")?.Value ?? "");

//            foreach (var itemElement in groupElement.Elements("Item"))
//            {
//                var item = ParseItem(itemElement);
//                group.AddItem(item);
//            }

//            return group;
//        }

//        private static XItem ParseItem(XElement itemElement)
//        {
//            var item = new XItem();

//            foreach (var attribute in itemElement.Attributes())
//            {
//                item.SetAttribute(attribute.Name.LocalName, attribute.Value);
//            }

//            return item;
//        }
//    }

//    /// <summary>
//    /// DTO for frontend-safe representation of XTree
//    /// </summary>
//    public class XTreeDto
//    {
//        public string Name { get; set; } = string.Empty;
//        public List<XGroupDto> XGroups { get; set; } = new();
//    }

//    public class XGroupDto
//    {
//        public string StringId { get; set; } = string.Empty;
//        public List<Dictionary<string, object?>> Items { get; set; } = new();
//    }
//}
