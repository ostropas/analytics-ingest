using System.ComponentModel.DataAnnotations.Schema;
using AnalyticsServer.Model;

namespace AnalyticsServer.Repository.Entities;

[Table("analytics_double_parameters")]
public class AnalyticsDoubleParameter : BaseAnalyticsParameter<double> {}
