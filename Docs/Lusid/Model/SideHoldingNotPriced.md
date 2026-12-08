# Finbourne.Sdk.Lusid.Model.SideHoldingNotPriced

A holding that the bid or offer side of a valuation point could not price, and why.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Side** | **string** | Required | The side that could not be priced for the holding: Bid or Offer. |
| **Instrument** | **string** | Required | The holding&#39;s instrument, as its LUSID instrument id. |
| **Units** | **decimal** | Required | The units held. |
| **RuleStack** | **string** | Required | The recipe&#39;s market rules the side&#39;s price was looked for in: bidMarketRules or offerMarketRules. |
| **Reason** | **string** | Required | Why the side could not be priced for the holding, naming the market data that was missing. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SideHoldingNotPriced(
    side: "...",  // required — The side that could not be priced for the holding: Bid or Offer.
    instrument: "...",  // required — The holding&#39;s instrument, as its LUSID instrument id.
    units: 0.0d,  // required — The units held.
    ruleStack: "...",  // required — The recipe&#39;s market rules the side&#39;s price was looked for in: bidMarketRules or offerMarketRules.
    reason: "..."  // required — Why the side could not be priced for the holding, naming the market data that was missing.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SideHoldingNotPriced>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

