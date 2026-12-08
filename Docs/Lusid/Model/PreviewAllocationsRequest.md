# Finbourne.Sdk.Lusid.Model.PreviewAllocationsRequest

The request body for the PreviewAllocations endpoint.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **BlockId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **Quantity** | **decimal** | Required | The quantity that would be placed, which has to be greater than zero. It is allocated as though a placement  of this quantity had been executed in full. |
| **PortfolioWeights** | [List&lt;PortfolioWeight&gt;](PortfolioWeight.md) | Optional | The portfolio weights that decide the allocation split between Portfolios. Give them only for a Block that  has no Orders, and leave them out for a Block that has Orders, which is allocated to those Orders.  Weights are relative to each other and are not required to sum to 1 or 100. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PreviewAllocationsRequest(
    blockId: new ResourceId(...),  // required
    quantity: 0.0d,  // required — The quantity that would be placed, which has to be greater than zero. It is allocated as though a placement  of this quantity had been executed in full.
    portfolioWeights: new List<PortfolioWeight>()  // optional — The portfolio weights that decide the allocation split between Portfolios. Give them only for a Block that  has no Orders, and leave them out for a Block that has Orders, which is allocated to those Orders.  Weights are relative to each other and are not required to sum to 1 or 100.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PreviewAllocationsRequest>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [PortfolioWeight](PortfolioWeight.md) — used in `PortfolioWeights`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

