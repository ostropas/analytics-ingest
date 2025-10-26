-- `default`.analytics_bool_parameters definition

CREATE TABLE default.analytics_bool_parameters
(

    `Id` UUID,

    `AnalyticsEventId` UUID,

    `Name` String,

    `Value` Bool
)
ENGINE = MergeTree
ORDER BY (AnalyticsEventId, Name);


-- `default`.analytics_datetime_parameters definition

CREATE TABLE default.analytics_datetime_parameters
(

    `Id` UUID,

    `AnalyticsEventId` UUID,

    `Name` String,

    `Value` DateTime
)
ENGINE = MergeTree
ORDER BY (AnalyticsEventId, Name);


-- `default`.analytics_double_parameters definition

CREATE TABLE default.analytics_double_parameters
(

    `Id` UUID,

    `AnalyticsEventId` UUID,

    `Name` String,

    `Value` Float64
)
ENGINE = MergeTree
ORDER BY (AnalyticsEventId, Name);


-- `default`.analytics_events definition

CREATE TABLE default.analytics_events
(

    `Id` UUID,

    `AppVersion` String,

    `UserId` UUID,

    `UserTimestamp` DateTime,

    `ServerUTCTimestamp` DateTime,

    `EventName` String
)
ENGINE = MergeTree
ORDER BY (EventName, UserId);


-- `default`.analytics_guid_parameters definition

CREATE TABLE default.analytics_guid_parameters
(

    `Id` UUID,

    `AnalyticsEventId` UUID,

    `Name` String,

    `Value` UUID
)
ENGINE = MergeTree
ORDER BY (AnalyticsEventId, Name);


-- `default`.analytics_int_parameters definition

CREATE TABLE default.analytics_int_parameters
(

    `Id` UUID,

    `AnalyticsEventId` UUID,

    `Name` String,

    `Value` Int32
)
ENGINE = MergeTree
ORDER BY (AnalyticsEventId, Name);


-- `default`.analytics_string_parameters definition

CREATE TABLE default.analytics_string_parameters
(

    `Id` UUID,

    `AnalyticsEventId` UUID,

    `Name` String,

    `Value` String
)
ENGINE = MergeTree
ORDER BY (AnalyticsEventId, Name);
