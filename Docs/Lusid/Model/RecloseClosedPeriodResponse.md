# Finbourne.Sdk.Lusid.Model.RecloseClosedPeriodResponse

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **VersionAsAt** | **DateTimeOffset?** | Optional | The asAt at which every version the re-close wrote was published. Null for a preview, or when nothing changed. |
| **Changes** | [List&lt;ReclosedClosedPeriod&gt;](ReclosedClosedPeriod.md) | Optional | Every Closed Period the re-close versions, in effective order: the one re-closed, each later one whose cut-offs it raised, and the first one after those, whose cut-offs are unchanged but whose activity moves back into the re-closed periods. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecloseClosedPeriodResponse(
    versionAsAt: DateTimeOffset.Now,  // optional — The asAt at which every version the re-close wrote was published. Null for a preview, or when nothing changed.
    changes: new List<ReclosedClosedPeriod>()  // optional — Every Closed Period the re-close versions, in effective order: the one re-closed, each later one whose cut-offs it raised, and the first one after those, whose cut-offs are unchanged but whose activity moves back into the re-closed periods.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecloseClosedPeriodResponse>(json);
```

- [ReclosedClosedPeriod](ReclosedClosedPeriod.md) — used in `Changes`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

