# Finbourne.Sdk.Lusid.Model.EconomicBucketAmount

An amount in one economic bucket, in the holding's currency and the portfolio currency.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Bucket** | **string** | Optional | The economic bucket, such as &#39;NA_Cost&#39;, &#39;NA_Accrued&#39;, &#39;PL_Carry&#39; or &#39;PL_RealPriceGL&#39;. |
| **Component** | **string** | Optional | The component of the economic bucket, such as &#39;TradedInterest&#39;, &#39;Income&#39;, &#39;Expense&#39; or &#39;CoreMarket&#39;. Null where the bucket has no component. |
| **Variant** | **string** | Optional | The variant of the economic bucket, such as &#39;Bought&#39;, &#39;Sold&#39;, &#39;Coupon&#39;, &#39;Dividend&#39;, &#39;Fee&#39;, &#39;Tax&#39;, &#39;ShortTerm&#39; or &#39;LongTerm&#39;. Null where the bucket has no variant. |
| **Local** | **decimal** | Optional | The amount in the holding&#39;s currency. |
| **Portfolio** | **decimal** | Optional | The amount in the portfolio currency. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new EconomicBucketAmount(
    bucket: "...",  // optional — The economic bucket, such as &#39;NA_Cost&#39;, &#39;NA_Accrued&#39;, &#39;PL_Carry&#39; or &#39;PL_RealPriceGL&#39;.
    component: "...",  // optional — The component of the economic bucket, such as &#39;TradedInterest&#39;, &#39;Income&#39;, &#39;Expense&#39; or &#39;CoreMarket&#39;. Null where the bucket has no component.
    variant: "...",  // optional — The variant of the economic bucket, such as &#39;Bought&#39;, &#39;Sold&#39;, &#39;Coupon&#39;, &#39;Dividend&#39;, &#39;Fee&#39;, &#39;Tax&#39;, &#39;ShortTerm&#39; or &#39;LongTerm&#39;. Null where the bucket has no variant.
    local: 0.0d,  // optional — The amount in the holding&#39;s currency.
    portfolio: 0.0d  // optional — The amount in the portfolio currency.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<EconomicBucketAmount>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

