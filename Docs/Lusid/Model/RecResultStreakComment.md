# Finbourne.Sdk.Lusid.Model.RecResultStreakComment

The latest comment on an earlier member of a streak, with the member it was written on.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Result** | [RecAgedResult](RecAgedResult.md) | Required | *No description available.* |
| **StreakTypes** | **List&lt;string&gt;** | Required | That member&#39;s streaks relative to this result: always Core, Difference if every link from that member to this result is Difference, and Open if that member is in the open sub-streak. Available values: Core, Difference, Open. |
| **Comment** | [RecUserComment](RecUserComment.md) | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecResultStreakComment(
    result: new RecAgedResult(...),  // required
    streakTypes: ,  // required — That member&#39;s streaks relative to this result: always Core, Difference if every link from that member to this result is Difference, and Open if that member is in the open sub-streak. Available values: Core, Difference, Open.
    comment: new RecUserComment(...)  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecResultStreakComment>(json);
```


## Related Models

- [RecAgedResult](RecAgedResult.md)
- [RecUserComment](RecUserComment.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

