# Finbourne.Sdk.Lusid.Model.NextPeriodApportionment

The latest apportionment factors recalculated against a final valuation point, for the period after it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **VarVersion** | **int** | Required | The version of the factors. Each recalculation against the valuation point adds a version; earlier ones are kept. |
| **CalculatedAsAt** | **DateTimeOffset** | Required | The asAt the factors were recalculated at. |
| **Nodes** | [List&lt;NextPeriodApportionmentNode&gt;](NextPeriodApportionmentNode.md) | Required | The factors for the fund, and for each allocation group the fund apportions within. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new NextPeriodApportionment(
    varVersion: 0,  // required — The version of the factors. Each recalculation against the valuation point adds a version; earlier ones are kept.
    calculatedAsAt: DateTimeOffset.Now,  // required — The asAt the factors were recalculated at.
    nodes: new List<NextPeriodApportionmentNode>()  // required — The factors for the fund, and for each allocation group the fund apportions within.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<NextPeriodApportionment>(json);
```

- [NextPeriodApportionmentNode](NextPeriodApportionmentNode.md) — used in `Nodes`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

