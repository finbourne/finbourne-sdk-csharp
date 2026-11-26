# Finbourne.Sdk.Lusid.Model.MissingMovementOption

A movement option one of a transaction type's line legs must carry for the register to see what it books, and does not, named by that movement.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **MovementName** | **string** | Optional | The name of the movement that carries the delta. |
| **Side** | **string** | Required | The side of the movement that carries the delta. |
| **Option** | **string** | Required | The movement option the leg lacks. Currently always &#39;Registry&#39;. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new MissingMovementOption(
    movementName: "...",  // optional — The name of the movement that carries the delta.
    side: "...",  // required — The side of the movement that carries the delta.
    option: "..."  // required — The movement option the leg lacks. Currently always &#39;Registry&#39;.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<MissingMovementOption>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

