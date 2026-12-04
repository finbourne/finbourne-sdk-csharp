# Finbourne.Sdk.Lusid.Model.NavTypeHoldingsRequest

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **NavTypeCode** | **string** | Optional | The code of the NAV type whose holdings are set. When not provided the primary NAV type is used. |
| **Holdings** | [List&lt;AdjustHoldingRequest&gt;](AdjustHoldingRequest.md) | Required | The complete set of target holdings for the NAV type&#39;s derived portfolio. |
| **ReconciliationMethods** | **List&lt;string&gt;** | Optional | Optional parameter for specifying a reconciliation method: e.g. FxForward. Available values: FxForward. |
| **OverrideMovementName** | **string** | Optional | Optional parameter to override movement name for the set holdings. |
| **OverrideOffsetMovementName** | **string** | Optional | Optional parameter to create an additional offset movement for the set holdings with this new name and transaction type: CarryAsPnl. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new NavTypeHoldingsRequest(
    navTypeCode: "...",  // optional — The code of the NAV type whose holdings are set. When not provided the primary NAV type is used.
    holdings: new List<AdjustHoldingRequest>(),  // required — The complete set of target holdings for the NAV type&#39;s derived portfolio.
    reconciliationMethods: ,  // optional — Optional parameter for specifying a reconciliation method: e.g. FxForward. Available values: FxForward.
    overrideMovementName: "...",  // optional — Optional parameter to override movement name for the set holdings.
    overrideOffsetMovementName: "..."  // optional — Optional parameter to create an additional offset movement for the set holdings with this new name and transaction type: CarryAsPnl.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<NavTypeHoldingsRequest>(json);
```

- [AdjustHoldingRequest](AdjustHoldingRequest.md) — used in `Holdings`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

