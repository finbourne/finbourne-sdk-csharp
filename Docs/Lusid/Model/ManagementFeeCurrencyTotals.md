# Finbourne.Sdk.Lusid.Model.ManagementFeeCurrencyTotals

The management fee totals over the partners charged in one currency.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Currency** | **string** | Required | The currency these totals are in. |
| **Gross** | **decimal** | Required | The fee before offsets, rounded to the minor unit of the currency the fee is charged in. |
| **Offset** | **decimal** | Required | The offset applied to the fee. |
| **Net** | **decimal** | Required | The fee after offsets. |
| **CarriedForward** | **decimal** | Required | Offset in excess of the fee, carried forward to the next period. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ManagementFeeCurrencyTotals(
    currency: "...",  // required — The currency these totals are in.
    gross: 0.0d,  // required — The fee before offsets, rounded to the minor unit of the currency the fee is charged in.
    offset: 0.0d,  // required — The offset applied to the fee.
    net: 0.0d,  // required — The fee after offsets.
    carriedForward: 0.0d  // required — Offset in excess of the fee, carried forward to the next period.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ManagementFeeCurrencyTotals>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

