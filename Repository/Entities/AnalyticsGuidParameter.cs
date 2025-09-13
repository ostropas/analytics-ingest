using System.ComponentModel.DataAnnotations.Schema;
using AnalyticsServer.Model;

namespace AnalyticsServer.Repository.Entities;

[Table("analytics_guid_parameters")]
public class AnalyticsGuidParameter : BaseAnalyticsParameter<Guid> {}