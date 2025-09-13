using System.ComponentModel.DataAnnotations.Schema;
using AnalyticsServer.Model;

namespace AnalyticsServer.Repository.Entities;

[Table("analytics_datetime_parameters")]
public class AnalyticsDateTimeParameter : BaseAnalyticsParameter<DateTime> {}