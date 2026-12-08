# Finbourne.Sdk.Horizon.Model.DataflowCalendarId

A LUSID calendar reference (scope + code) declared on a dataflow instance via Finbourne.Horizon.Integrations.Web.Dto.Integrations.IntegrationDataflow.DataflowInstanceDetails.Calendars. These are consulted by processors that opt into business-day awareness — the IngestProcessor's `skipOnNonBusinessDay` gate and `{{DATE:RULE:format}}` token resolution (e.g. a `start_date` of `{{DATE:LAST_BD_PRIOR_MONTH:yyyy-MM-dd}}`) — so business-day rules skip weekends AND holidays from the named calendars. Also declared at instance level as `calendars` on the shared instance contract, so the identifier validation lives on the record itself.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Scope** | **string** | Required | *No description available.* |
| **Code** | **string** | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new DataflowCalendarId(
    scope: "...",  // required
    code: "..."  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<DataflowCalendarId>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

