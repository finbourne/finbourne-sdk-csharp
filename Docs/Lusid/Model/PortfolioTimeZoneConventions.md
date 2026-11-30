# Finbourne.Sdk.Lusid.Model.PortfolioTimeZoneConventions

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PrimaryTimeZone** | **string** | Required | The IANA time zone identifier (e.g. &#39;America/New_York&#39;, &#39;Asia/Hong_Kong&#39;) used to determine local midnight when extending valuation lookback windows. When set, the lookback floors to midnight in this zone rather than UTC midnight. Accepts any zone in the IANA Time Zone Database (TZDB). Supply &#39;UTC&#39; or &#39;Etc/UTC&#39; to explicitly keep UTC behaviour. |
| **StartOfDay** | **string** | Optional | Reserved for future use. The cut label or time-of-day string representing the start of the business day in this portfolio&#39;s time zone. |
| **PrimaryMarketOpen** | **string** | Optional | Reserved for future use. The cut label or time-of-day string representing the primary market open for this portfolio&#39;s time zone. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PortfolioTimeZoneConventions(
    primaryTimeZone: "...",  // required — The IANA time zone identifier (e.g. &#39;America/New_York&#39;, &#39;Asia/Hong_Kong&#39;) used to determine local midnight when extending valuation lookback windows. When set, the lookback floors to midnight in this zone rather than UTC midnight. Accepts any zone in the IANA Time Zone Database (TZDB). Supply &#39;UTC&#39; or &#39;Etc/UTC&#39; to explicitly keep UTC behaviour.
    startOfDay: "...",  // optional — Reserved for future use. The cut label or time-of-day string representing the start of the business day in this portfolio&#39;s time zone.
    primaryMarketOpen: "..."  // optional — Reserved for future use. The cut label or time-of-day string representing the primary market open for this portfolio&#39;s time zone.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PortfolioTimeZoneConventions>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

