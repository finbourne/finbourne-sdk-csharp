# Finbourne.Sdk.Lusid.Model.DeemedDisposalSelection

A deemed disposal definition a Valuation Point applies, and how its deemed disposals are kept once the Valuation Point is final.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Scope** | **string** | Required | The scope of the deemed disposal definition. |
| **Code** | **string** | Required | The code of the deemed disposal definition. |
| **Mode** | **string** | Optional | Defaults to &#39;Recalculate&#39;. How the deemed disposals of this definition are kept once the Valuation Point is final. &#39;Recalculate&#39; works them out again on every read, so a later correction reverses them and trues them up. &#39;Fixed&#39; keeps them as they were booked when the Valuation Point was made final. Available values: Recalculate, Fixed. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new DeemedDisposalSelection(
    scope: "...",  // required — The scope of the deemed disposal definition.
    code: "...",  // required — The code of the deemed disposal definition.
    mode: "..."  // optional — Defaults to &#39;Recalculate&#39;. How the deemed disposals of this definition are kept once the Valuation Point is final. &#39;Recalculate&#39; works them out again on every read, so a later correction reverses them and trues them up. &#39;Fixed&#39; keeps them as they were booked when the Valuation Point was made final. Available values: Recalculate, Fixed.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<DeemedDisposalSelection>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

