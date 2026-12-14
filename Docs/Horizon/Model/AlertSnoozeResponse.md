# Finbourne.Sdk.Horizon.Model.AlertSnoozeResponse

A snooze on an alert. Active while Until is in the future.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Until** | **DateTimeOffset** | Required | *No description available.* |
| **At** | **DateTimeOffset** | Required | *No description available.* |
| **By** | **string** | Required | *No description available.* |
| **Note** | **string** | Optional | *No description available.* |
| **Active** | **bool** | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new AlertSnoozeResponse(
    until: DateTimeOffset.Now,  // required
    at: DateTimeOffset.Now,  // required
    by: "...",  // required
    note: "...",  // optional
    active: true  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AlertSnoozeResponse>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

