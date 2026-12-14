# Finbourne.Sdk.Horizon.Model.AlertSnoozeRequest

How long to silence an alert, and its rule on its instance, for.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Until** | **DateTimeOffset** | Required | The instant the snooze ends. Must be in the future and at most 30 days away. |
| **Note** | **string** | Optional | Why the alert was snoozed, shown beside it. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new AlertSnoozeRequest(
    until: DateTimeOffset.Now,  // required — The instant the snooze ends. Must be in the future and at most 30 days away.
    note: "..."  // optional — Why the alert was snoozed, shown beside it.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AlertSnoozeRequest>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

