using System.ComponentModel.DataAnnotations.Schema;
using AnalyticsServer.Model;

namespace AnalyticsServer.Repository.Entities;

[Table("analytics_float_parameters")]
public class AnalyticsFloatParameter : BaseAnalyticsParameter<float> {}
