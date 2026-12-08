# Finbourne.Sdk.Lusid.Model.SideMarketDataReadAtMid

A curve, volatility surface or yield or rate quote that the bid or offer side of a valuation point read at its mid  value, listed once for the side.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Side** | **string** | Required | The side that read the mid value: Bid or Offer. |
| **MarketData** | **string** | Required | The curve, volatility surface or yield or rate quote the side read at its mid value. |
| **Reason** | **string** | Required | Why the side read it at mid. CurveOrSurfaceNotInStack: a curve or volatility surface that no rule in the side&#39;s market rules matches. YieldOrRateQuoteNotInStack: a yield or rate quote that no rule in the side&#39;s market rules matches. |
| **Holdings** | **int** | Required | How many of the fund&#39;s holdings depend on it on that side. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SideMarketDataReadAtMid(
    side: "...",  // required — The side that read the mid value: Bid or Offer.
    marketData: "...",  // required — The curve, volatility surface or yield or rate quote the side read at its mid value.
    reason: "...",  // required — Why the side read it at mid. CurveOrSurfaceNotInStack: a curve or volatility surface that no rule in the side&#39;s market rules matches. YieldOrRateQuoteNotInStack: a yield or rate quote that no rule in the side&#39;s market rules matches.
    holdings: 0  // required — How many of the fund&#39;s holdings depend on it on that side.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SideMarketDataReadAtMid>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

