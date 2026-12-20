# Finbourne.Sdk.Lusid.Model.TaxLateChangeFigure

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Name** | **string** | Required | The name of the figure. Available values: LineA, LineD, LineLR, LedgerCapitalGainLoss. |
| **Description** | **string** | Required | A description of the figure. |
| **Before** | **decimal** | Required | The figure as the return was finalised. |
| **After** | **decimal** | Required | The figure as it stands at asAt. |
| **Change** | **decimal** | Required | The figure as it stands less the figure as finalised. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxLateChangeFigure(
    name: "...",  // required — The name of the figure. Available values: LineA, LineD, LineLR, LedgerCapitalGainLoss.
    description: "...",  // required — A description of the figure.
    before: 0.0d,  // required — The figure as the return was finalised.
    after: 0.0d,  // required — The figure as it stands at asAt.
    change: 0.0d  // required — The figure as it stands less the figure as finalised.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxLateChangeFigure>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

