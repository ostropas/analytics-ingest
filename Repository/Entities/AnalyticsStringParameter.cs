using System.ComponentModel.DataAnnotations.Schema;
using AnalyticsServer.Model;

namespace AnalyticsServer.Repository.Entities;

[Table("analytics_string_parameters")]
public class AnalyticsStringParameter : BaseAnalyticsParameter<string> {}