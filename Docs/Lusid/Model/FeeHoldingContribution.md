# Finbourne.Sdk.Lusid.Model.FeeHoldingContribution

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **LusidInstrumentId** | **string** | Required | The LUSID instrument identifier of the holding. |
| **SubHoldingKey** | **string** | Optional | The holding&#39;s sub-holding keys as comma-separated key&#x3D;value pairs, or null when it has none. |
| **Measure** | **string** | Required | The measure read from the holding, MarketValue or NotionalExposure, prefixed with &#39;Previous.&#39; when read at the previous valuation point. |
| **Amount** | **decimal** | Optional | What the holding contributed to the calculation base, in the fund currency. For a share class fee this is the class&#39;s capital-ratio share of the holding&#39;s value. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new FeeHoldingContribution(
    lusidInstrumentId: "...",  // required — The LUSID instrument identifier of the holding.
    subHoldingKey: "...",  // optional — The holding&#39;s sub-holding keys as comma-separated key&#x3D;value pairs, or null when it has none.
    measure: "...",  // required — The measure read from the holding, MarketValue or NotionalExposure, prefixed with &#39;Previous.&#39; when read at the previous valuation point.
    amount: 0.0d  // optional — What the holding contributed to the calculation base, in the fund currency. For a share class fee this is the class&#39;s capital-ratio share of the holding&#39;s value.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<FeeHoldingContribution>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

