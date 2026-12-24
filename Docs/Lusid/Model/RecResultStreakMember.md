# Finbourne.Sdk.Lusid.Model.RecResultStreakMember

A member of a result's streak, tagged relative to the requested result.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Result** | [RecResult](RecResult.md) | Required | *No description available.* |
| **StreakTypes** | **List&lt;string&gt;** | Required | Which streaks the member shares with the requested result: always Core; Difference when, on every link between them, the difference of each aggregate rule is unchanged and each non-numeric rule with a difference above zero has the same two values; Open when it, the requested result and every member between them have an open exception. The requested result is always Difference. Available values: Core, Difference, Open. |
| **Relation** | **string** | Required | Where the member sits relative to the requested result: Predecessor in an earlier instance, Requested for the result itself, Successor in a later instance. Available values: Predecessor, Requested, Successor. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecResultStreakMember(
    result: new RecResult(...),  // required
    streakTypes: ,  // required — Which streaks the member shares with the requested result: always Core; Difference when, on every link between them, the difference of each aggregate rule is unchanged and each non-numeric rule with a difference above zero has the same two values; Open when it, the requested result and every member between them have an open exception. The requested result is always Difference. Available values: Core, Difference, Open.
    relation: "..."  // required — Where the member sits relative to the requested result: Predecessor in an earlier instance, Requested for the result itself, Successor in a later instance. Available values: Predecessor, Requested, Successor.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecResultStreakMember>(json);
```


## Related Models

- [RecResult](RecResult.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

