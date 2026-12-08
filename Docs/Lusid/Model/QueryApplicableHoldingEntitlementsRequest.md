# Finbourne.Sdk.Lusid.Model.QueryApplicableHoldingEntitlementsRequest

The window of ex dates to report on the holding entitlements of a portfolio, and the optional timeline to build them under.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **WindowStart** | **DateTimeOffset** | Required | The start of the window of ex dates. Entitlements with an ex date before it are not reported. |
| **WindowEnd** | **DateTimeOffset** | Required | The end of the window of ex dates. Entitlements with an ex date after it are not reported. Must not be before the start of the window. |
| **RecipeId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **TimelineScope** | **string** | Optional | The scope of the timeline to be used when building the holding entitlements. |
| **TimelineCode** | **string** | Optional | The code of the timeline to be used when building the holding entitlements. This can optionally include a colon, followed by the Closed Period Id to use at the head of the timeline, for a timeline with unconfirmed periods. |
| **ClosedPeriodId** | **string** | Optional | The id of the closed period, on the given timeline, to be used when building the holding entitlements. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new QueryApplicableHoldingEntitlementsRequest(
    windowStart: DateTimeOffset.Now,  // required — The start of the window of ex dates. Entitlements with an ex date before it are not reported.
    windowEnd: DateTimeOffset.Now,  // required — The end of the window of ex dates. Entitlements with an ex date after it are not reported. Must not be before the start of the window.
    recipeId: new ResourceId(...),  // required
    timelineScope: "...",  // optional — The scope of the timeline to be used when building the holding entitlements.
    timelineCode: "...",  // optional — The code of the timeline to be used when building the holding entitlements. This can optionally include a colon, followed by the Closed Period Id to use at the head of the timeline, for a timeline with unconfirmed periods.
    closedPeriodId: "..."  // optional — The id of the closed period, on the given timeline, to be used when building the holding entitlements.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<QueryApplicableHoldingEntitlementsRequest>(json);
```

- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

