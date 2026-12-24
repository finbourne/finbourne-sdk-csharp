# Finbourne.Sdk.Lusid.Model.LiquidityScheduleRow

How fast the holdings a row matches can be sold or redeemed under a scenario. Rows are read in order and only  the first row that matches a holding applies to it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Code** | **string** | Required | The code of the row, unique within the schedule. Reported as the rule on each holding the row matches. |
| **InstrumentFilter** | **string** | Optional | A filter in the language of a price shift&#39;s filter, read against each valuation row; scope and identifiers[...] are not supported. The row may also be read directly with AddressKeys[...], for example AddressKeys[CustodianAccount/CustodianAccountId/Code]. When omitted the row matches every holding. |
| **Frequency** | **string** | Optional | How often the holding can be sold or redeemed, as a positive tenor such as &#39;1M&#39; or &#39;1BD&#39;, where BD counts weekdays. |
| **Notice** | **string** | Optional | The notice needed before a window, as a positive tenor. Omit for no notice. |
| **Settlement** | **string** | Optional | The time from a window to cash, as a positive tenor. Omit for cash on the window date. |
| **FractionPerWindow** | **decimal?** | Optional | The share of the holding&#39;s value that can leave in one window, above 0 and up to 1. |
| **SuspendedFor** | **string** | Optional | No window opens before the effective date plus this positive tenor. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new LiquidityScheduleRow(
    code: "...",  // required — The code of the row, unique within the schedule. Reported as the rule on each holding the row matches.
    instrumentFilter: "...",  // optional — A filter in the language of a price shift&#39;s filter, read against each valuation row; scope and identifiers[...] are not supported. The row may also be read directly with AddressKeys[...], for example AddressKeys[CustodianAccount/CustodianAccountId/Code]. When omitted the row matches every holding.
    frequency: "...",  // optional — How often the holding can be sold or redeemed, as a positive tenor such as &#39;1M&#39; or &#39;1BD&#39;, where BD counts weekdays.
    notice: "...",  // optional — The notice needed before a window, as a positive tenor. Omit for no notice.
    settlement: "...",  // optional — The time from a window to cash, as a positive tenor. Omit for cash on the window date.
    fractionPerWindow: 0.0d,  // optional — The share of the holding&#39;s value that can leave in one window, above 0 and up to 1.
    suspendedFor: "..."  // optional — No window opens before the effective date plus this positive tenor.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<LiquidityScheduleRow>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

