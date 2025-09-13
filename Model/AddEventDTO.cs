namespace AnalyticsServer.Model;

public class AddEventDTO
{
    public Guid UserId { get; set; } 
    public DateTime UserTimestamp { get; set; }
    public string EventName { get; set; }
    public string AppVersion { get; set; }
    public List<ParameterDTO> Parameters { get; set; }
}

public class ParameterDTO
{
    public ParameterDTO(string name, object value)
    {
        Name = name;
        Value = value;
    }

    public string Name { get; set; }
    public object Value { get; set; }
}