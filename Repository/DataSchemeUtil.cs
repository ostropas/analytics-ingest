using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;

namespace AnalyticsServer.Model;

public class DataSchemeUtil
{
    private Dictionary<Type, ObjInfo> _typesCaches = new();
    private HashSet<Type> _typesToPreload = new()
    {
        typeof(AnalyticsEvent)
    };
    
    private Dictionary<Type, string> _dataTypes = new()
    {
        { typeof(int), "Int32" },
        { typeof(string), "String" },
        { typeof(DateTime), "DateTime" },
        { typeof(bool), "Bool" },
        { typeof(double), "Decimal32" },
        { typeof(Guid), "UUID" }
    };

    public DataSchemeUtil()
    {
        foreach (Type type in _typesToPreload)
        {
            GetTableName(type);
        }
    }
    
    public string GetTableName<T>()
    {
        var type = typeof(T);
        return GetTableName(type);
    }
    
    private string GetTableName(Type type)
    {
        if (_typesCaches.TryGetValue(type, out var info))
            return info.TableName;
        var tableAttribute = (TableAttribute?)Attribute.GetCustomAttribute(type, typeof(TableAttribute));
        if (tableAttribute == null)
        {
            throw new InvalidOperationException($"The class {type.Name} does not have a Table attribute.");
        }

        _typesCaches[type] = new ObjInfo()
        {
            TableName = tableAttribute.Name
        };
        return tableAttribute.Name;
    }

    public (string, string) GetPropertyInfo<T>(string name)
    {
        var type = typeof(T);
        if (!_typesCaches.ContainsKey(type))
            GetTableName(type);

        var typeInfo = _typesCaches[type];
        if (typeInfo.Fields.TryGetValue(name, out var fieldInfo))
            return fieldInfo;

        var property = type.GetProperty(name);
        
        var columnAttribute = (ColumnAttribute?)Attribute.GetCustomAttribute(property!, typeof(ColumnAttribute));
        string columnName = name;
        if (columnAttribute != null)
            columnName = columnAttribute.Name;
        
        var info = (columnName, _dataTypes[property.PropertyType]);
        typeInfo.Fields[name] = info;
        return info;
    }
    
    private class ObjInfo
    {
        public string TableName { get; set; }
        public Dictionary<string, (string, string)> Fields { get; set; } = new();
    }
}