using System.ComponentModel.DataAnnotations.Schema;
using AnalyticsServer.Model;

namespace AnalyticsServer.Repository.Entities;

[Table("analytics_bool_parameters")]
public class AnalyticsBoolParameter : BaseAnalyticsParameter<bool> {}