using System.ComponentModel.DataAnnotations.Schema;

namespace AnalyticsServer.Model;

[Table("analytics_int_parameters")]
public class AnalyticsIntParameter : BaseAnalyticsParameter<int> {}