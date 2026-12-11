# Finbourne.Sdk.Lusid.Model.RecAdoptedResultCounts

Counts for the results of earlier instances that a result set currently adopts.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Total** | **int** | Required | The number of results this result set currently adopts. |
| **ByReviewStatus** | [RecResultCountByReviewStatus](RecResultCountByReviewStatus.md) | Required | *No description available.* |
| **OpenExceptions** | [RecOpenExceptionCounts](RecOpenExceptionCounts.md) | Required | *No description available.* |
| **ClosedExceptions** | [RecClosedExceptionCounts](RecClosedExceptionCounts.md) | Required | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecAdoptedResultCounts(
    total: 0,  // required — The number of results this result set currently adopts.
    byReviewStatus: new RecResultCountByReviewStatus(...),  // required
    openExceptions: new RecOpenExceptionCounts(...),  // required
    closedExceptions: new RecClosedExceptionCounts(...)  // required
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecAdoptedResultCounts>(json);
```

- [RecResultCountByReviewStatus](RecResultCountByReviewStatus.md)
- [RecOpenExceptionCounts](RecOpenExceptionCounts.md)
- [RecClosedExceptionCounts](RecClosedExceptionCounts.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

