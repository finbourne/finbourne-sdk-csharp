# Finbourne.Sdk.Lusid.Model.SweepBlocksResponse

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Values** | [List&lt;ResourceId&gt;](ResourceId.md) | Optional | The identifiers of blocks which have been successfully swept. |
| **Failed** | [Dictionary&lt;string, ErrorDetail&gt;](ErrorDetail.md) | Optional | The identifiers of blocks that could not be swept, along with the reasons. The errorDetails of each block has one entry for each reason, giving the type, scope and code of the entity the reason is about, the reason, and the value it refers to. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SweepBlocksResponse(
    values: new List<ResourceId>(),  // optional — The identifiers of blocks which have been successfully swept.
    failed: new ErrorDetail(...)  // optional — The identifiers of blocks that could not be swept, along with the reasons. The errorDetails of each block has one entry for each reason, giving the type, scope and code of the entity the reason is about, the reason, and the value it refers to.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SweepBlocksResponse>(json);
```


## Related Models

- [ResourceId](ResourceId.md) — used in `Values`
- [ErrorDetail](ErrorDetail.md) — used in `Failed`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

