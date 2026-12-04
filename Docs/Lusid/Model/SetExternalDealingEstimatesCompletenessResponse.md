# Finbourne.Sdk.Lusid.Model.SetExternalDealingEstimatesCompletenessResponse

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **FundId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **DealingPoint** | **DateTimeOffset** | Optional | The dealing point the declaration is for: the exact date and time of the valuation point that reads the estimates. It can be declared before that valuation point exists. |
| **Complete** | **bool** | Optional | Whether the external dealing estimates at the dealing point are complete. False reopens a point that was complete. |
| **SourceSystem** | **string** | Optional | The one sending system whose set is declared, as if it had sent its set with that completeness. Leave it out to declare the whole dealing point, whatever systems loaded it: every share class is then complete, or not, and one with no estimates is complete with no flow. |
| **ShareClassCompleteness** | **Dictionary&lt;string, bool&gt;** | Optional | Whether the external dealing estimates of each share class of the fund are complete at the dealing point once the declaration is applied, keyed by the share class&#39;s LUSID instrument id. |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SetExternalDealingEstimatesCompletenessResponse(
    fundId: new ResourceId(...),  // optional
    dealingPoint: DateTimeOffset.Now,  // optional — The dealing point the declaration is for: the exact date and time of the valuation point that reads the estimates. It can be declared before that valuation point exists.
    complete: true,  // optional — Whether the external dealing estimates at the dealing point are complete. False reopens a point that was complete.
    sourceSystem: "...",  // optional — The one sending system whose set is declared, as if it had sent its set with that completeness. Leave it out to declare the whole dealing point, whatever systems loaded it: every share class is then complete, or not, and one with no estimates is complete with no flow.
    shareClassCompleteness: ,  // optional — Whether the external dealing estimates of each share class of the fund are complete at the dealing point once the declaration is applied, keyed by the share class&#39;s LUSID instrument id.
    links: new List<Link>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SetExternalDealingEstimatesCompletenessResponse>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

