# Finbourne.Sdk.Lusid.Model.ScenarioCashFlowForecastOverride

A document a scenario's loaded cash flows are read from on the cash ladder, ahead of the recipe's. A short form of  a recipe's result data rule for UnitResult/Valuation/Cashflows: what it leaves out is taken from the recipe's rule.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **DocumentCode** | **string** | Required | The code of the document to read loaded cash flows (UnitResult/Valuation/Cashflows) from. 1 to 64 letters, digits, hyphens or underscores. |
| **Scope** | **string** | Optional | The scope of the document in the structured result store. When absent, the scope of the recipe&#39;s rule for UnitResult/Valuation/Cashflows. |
| **Supplier** | **string** | Optional | The supplier of the document, such as Client. When absent, the supplier of the recipe&#39;s rule for UnitResult/Valuation/Cashflows. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ScenarioCashFlowForecastOverride(
    documentCode: "...",  // required — The code of the document to read loaded cash flows (UnitResult/Valuation/Cashflows) from. 1 to 64 letters, digits, hyphens or underscores.
    scope: "...",  // optional — The scope of the document in the structured result store. When absent, the scope of the recipe&#39;s rule for UnitResult/Valuation/Cashflows.
    supplier: "..."  // optional — The supplier of the document, such as Client. When absent, the supplier of the recipe&#39;s rule for UnitResult/Valuation/Cashflows.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ScenarioCashFlowForecastOverride>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

