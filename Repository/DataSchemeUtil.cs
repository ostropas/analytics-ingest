using System.ComponentModel.DataAnnotations.Schema;

namespace AnalyticsServer.Model;

public class DataSchemeUtil
{
    private Dictionary<Type, ObjInfo> _typesCaches = new();
    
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

    private class ObjInfo
    {
        public string TableName { get; set; }
    }
}