# Finbourne.Sdk.Horizon.Model.AlertNoteRequest

The optional note left when acknowledging or dismissing an alert.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Note** | **string** | Optional | Why the action was taken, shown beside the alert. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new AlertNoteRequest(
    note: "..."  // optional — Why the action was taken, shown beside the alert.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AlertNoteRequest>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

