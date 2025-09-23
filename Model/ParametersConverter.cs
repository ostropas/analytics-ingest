using AnalyticsServer.Model.Pool;
using AnalyticsServer.Repository.Entities;

namespace AnalyticsServer.Model;

public class ParametersConverter
{
    private readonly IObjectPool _objectPool;
    private readonly IDataPool _dataPool;
    
    private AnalyticsBoolParameter[] _boolParameters;
    private AnalyticsDateTimeParameter[] _dateTimeParameters;
    private AnalyticsDoubleParameter[] _doubleParameters;
    private AnalyticsGuidParameter[] _guidParameters;
    private AnalyticsIntParameter[] _intParameters;
    private AnalyticsStringParameter[] _stringParameters;
    private AnalyticsEvent _analyticsEvent;
    private Dictionary<Type, int> _parametersCount;
    
    public AnalyticsEvent AnalyticsEvent => _analyticsEvent;
    public AnalyticsBoolParameter[] BoolParameters => _boolParameters;
    public AnalyticsDateTimeParameter[] DateTimeParameters => _dateTimeParameters;
    public AnalyticsDoubleParameter[] DoubleParameters => _doubleParameters;
    public AnalyticsGuidParameter[] GuidParameters => _guidParameters;
    public AnalyticsIntParameter[] IntParameters => _intParameters;
    public AnalyticsStringParameter[] StringParameters => _stringParameters;
    public Dictionary<Type, int> ParametersCount => _parametersCount;

    public ParametersConverter(AnalyticsEvent analyticsEvent, IObjectPool objectPool, IDataPool dataPool)
    {
        _analyticsEvent = analyticsEvent;
        _objectPool = objectPool;
        _dataPool = dataPool;

        _parametersCount = new()
        {
            [typeof(AnalyticsBoolParameter)] = 0,
            [typeof(AnalyticsDateTimeParameter)] = 0,
            [typeof(AnalyticsDoubleParameter)] = 0,
            [typeof(AnalyticsGuidParameter)] = 0,
            [typeof(AnalyticsIntParameter)] = 0,
            [typeof(AnalyticsStringParameter)] = 0
        };
        
        _boolParameters = Array.Empty<AnalyticsBoolParameter>();
        _dateTimeParameters = Array.Empty<AnalyticsDateTimeParameter>();
        _doubleParameters = Array.Empty<AnalyticsDoubleParameter>();
        _guidParameters = Array.Empty<AnalyticsGuidParameter>();
        _intParameters = Array.Empty<AnalyticsIntParameter>();
        _stringParameters = Array.Empty<AnalyticsStringParameter>();
    }
    
    public void AddParameter(Guid eventId, string name, int value)
    {
        var array = _objectPool.Rent(4);
        var param = new AnalyticsIntParameter(Guid.NewGuid(), eventId, name, value, array);
        AddParameter(ref _intParameters, param);
    }
    
    public void AddParameter(Guid eventId, string name, double value)
    {
        var array = _objectPool.Rent(4);
        var param = new AnalyticsDoubleParameter(Guid.NewGuid(), eventId, name, value, array);
        AddParameter(ref _doubleParameters, param);
    }
    
    public void AddParameter(Guid eventId, string name, bool value)
    {
        var array = _objectPool.Rent(4);
        var param = new AnalyticsBoolParameter(Guid.NewGuid(), eventId, name, value, array);
        AddParameter(ref _boolParameters, param);
    }
    
    public void AddParameter(Guid eventId, string name, DateTime value)
    {
        var array = _objectPool.Rent(4);
        var param = new AnalyticsDateTimeParameter(Guid.NewGuid(), eventId, name, value, array);
        AddParameter(ref _dateTimeParameters, param);
    }
    
    public void AddParameter(Guid eventId, string name, Guid value)
    {
        var array = _objectPool.Rent(4);
        var param = new AnalyticsGuidParameter(Guid.NewGuid(), eventId, name, value, array);
        AddParameter(ref _guidParameters, param);
    }
    
    public void AddParameter(Guid eventId, string name, string value)
    {
        var array = _objectPool.Rent(4);
        var param = new AnalyticsStringParameter(Guid.NewGuid(), eventId, name, value, array);
        AddParameter(ref _stringParameters, param);
    }

    private void AddParameter<T>(ref T[] array, T value) where T : struct
    {
        var type = typeof(T);
        if (!_parametersCount.TryGetValue(type, out int count))
        {
            _parametersCount[type] = count = 0;
        }

        if (count == 0)
        {
            array = _dataPool.GetBuffer<T>(5);
        }
        
        if (count >= array.Length)
        {
            var newArray = _dataPool.GetBuffer<T>(array.Length * 2);
            Array.Copy(array, newArray, array.Length);
            _dataPool.ReturnBuffer(array);
            array = newArray;
        }
        
        array[count] = value;
        _parametersCount[type] = count + 1;
    }

    public void CopyArrays()
    {
        CopyArray(ref _boolParameters);
        CopyArray(ref _dateTimeParameters);
        CopyArray(ref _doubleParameters);
        CopyArray(ref _guidParameters);
        CopyArray(ref _intParameters);
        CopyArray(ref _stringParameters);
    }
    
    private void CopyArray<T>(ref T[] array) where T : struct
    {
        var type = typeof(T);
        if (_parametersCount.TryGetValue(type, out int count))
        {
            if (count < array.Length)
            {
                var newArray = _dataPool.GetBuffer<T>(count);
                Array.Copy(array, newArray, count);
                _dataPool.ReturnBuffer(array);
                array = newArray;
            }
        }
    }
}