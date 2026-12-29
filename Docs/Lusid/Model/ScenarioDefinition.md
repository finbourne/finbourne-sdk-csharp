# Finbourne.Sdk.Lusid.Model.ScenarioDefinition

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Scope** | **string** | Required | *No description available.* |
| **Code** | **string** | Required | *No description available.* |
| **DisplayName** | **string** | Optional | *No description available.* |
| **Description** | **string** | Optional | *No description available.* |
| **ShortCode** | **string** | Optional | A short, memorable identifier for the scenario, for use in reporting. Optional on upsert:  when omitted, reads return a value inferred from the display name (falling back to the  code) rather than null; the inferred value is computed fresh on every read and is never  persisted. When supplied, the value is stored and returned verbatim. Independent of  scenarioType. |
| **ScenarioType** | **string** | Required | Classifies the scenario. Required on upsert; supported string (enumeration) values are:  [Historical, Regulatory, Hypothetical]. Independent of shortCode. Available values: Historical, Regulatory, Hypothetical. |
| **Shifts** | [List&lt;ScenarioShiftDefinition&gt;](ScenarioShiftDefinition.md) | Optional | *No description available.* |
| **CashFlowRules** | [List&lt;ScenarioCashFlowRule&gt;](ScenarioCashFlowRule.md) | Optional | What the scenario does to cash flows: a haircut, a delay of the payment date, or both. Rules are read in order and only the first rule that matches a cash flow applies to it. At most 200. Empty when not given. |
| **LiquiditySchedule** | [List&lt;LiquidityScheduleRow&gt;](LiquidityScheduleRow.md) | Optional | How fast holdings can be sold or redeemed under the scenario. Rows are read in order and only the first row that matches a holding applies to it. At most 200. Empty when not given. |
| **CashFlowForecastOverrides** | [List&lt;ScenarioCashFlowForecastOverride&gt;](ScenarioCashFlowForecastOverride.md) | Optional | Documents this scenario&#39;s loaded cash flows are read from on the cash ladder, in order and ahead of the document the recipe names. At most 10. Empty when not given. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ScenarioDefinition(
    scope: "...",  // required
    code: "...",  // required
    displayName: "...",  // optional
    description: "...",  // optional
    shortCode: "...",  // optional — A short, memorable identifier for the scenario, for use in reporting. Optional on upsert:  when omitted, reads return a value inferred from the display name (falling back to the  code) rather than null; the inferred value is computed fresh on every read and is never  persisted. When supplied, the value is stored and returned verbatim. Independent of  scenarioType.
    scenarioType: "...",  // required — Classifies the scenario. Required on upsert; supported string (enumeration) values are:  [Historical, Regulatory, Hypothetical]. Independent of shortCode. Available values: Historical, Regulatory, Hypothetical.
    shifts: new List<ScenarioShiftDefinition>(),  // optional
    cashFlowRules: new List<ScenarioCashFlowRule>(),  // optional — What the scenario does to cash flows: a haircut, a delay of the payment date, or both. Rules are read in order and only the first rule that matches a cash flow applies to it. At most 200. Empty when not given.
    liquiditySchedule: new List<LiquidityScheduleRow>(),  // optional — How fast holdings can be sold or redeemed under the scenario. Rows are read in order and only the first row that matches a holding applies to it. At most 200. Empty when not given.
    cashFlowForecastOverrides: new List<ScenarioCashFlowForecastOverride>()  // optional — Documents this scenario&#39;s loaded cash flows are read from on the cash ladder, in order and ahead of the document the recipe names. At most 10. Empty when not given.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ScenarioDefinition>(json);
```

- [ScenarioShiftDefinition](ScenarioShiftDefinition.md)
- [ScenarioCashFlowRule](ScenarioCashFlowRule.md) — used in `CashFlowRules`
- [LiquidityScheduleRow](LiquidityScheduleRow.md) — used in `LiquiditySchedule`
- [ScenarioCashFlowForecastOverride](ScenarioCashFlowForecastOverride.md) — used in `CashFlowForecastOverrides`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

