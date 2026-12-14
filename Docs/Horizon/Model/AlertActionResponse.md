# Finbourne.Sdk.Horizon.Model.AlertActionResponse

Who took an action on an alert, when, and the note they left.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **At** | **DateTimeOffset** | Required | *No description available.* |
| **By** | **string** | Required | *No description available.* |
| **Note** | **string** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new AlertActionResponse(
    at: DateTimeOffset.Now,  // required
    by: "...",  // required
    note: "..."  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AlertActionResponse>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

