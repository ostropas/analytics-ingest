-- `default`.analytics_bool_parameters definition

CREATE TABLE default.analytics_bool_parameters
(

    `Id` UUID,

    `AnalyticsEventId` UUID,

    `Name` String,

    `Value` Bool
)
ENGINE = StripeLog;


-- `default`.analytics_datetime_parameters definition

CREATE TABLE default.analytics_datetime_parameters
(

    `Id` UUID,

    `AnalyticsEventId` UUID,

    `Name` String,

    `Value` DateTime
)
ENGINE = StripeLog;


-- `default`.analytics_double_parameters definition

CREATE TABLE default.analytics_double_parameters
(

    `Id` UUID,

    `AnalyticsEventId` UUID,

    `Name` String,

    `Value` Float64
)
ENGINE = StripeLog;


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
ENGINE = StripeLog;


-- `default`.analytics_guid_parameters definition

CREATE TABLE default.analytics_guid_parameters
(

    `Id` UUID,

    `AnalyticsEventId` UUID,

    `Name` String,

    `Value` UUID
)
ENGINE = StripeLog;


-- `default`.analytics_int_parameters definition

CREATE TABLE default.analytics_int_parameters
(

    `Id` UUID,

    `AnalyticsEventId` UUID,

    `Name` String,

    `Value` Int32
)
ENGINE = StripeLog;


-- `default`.analytics_string_parameters definition

CREATE TABLE default.analytics_string_parameters
(

    `Id` UUID,

    `AnalyticsEventId` UUID,

    `Name` String,

    `Value` String
)
ENGINE = StripeLog;