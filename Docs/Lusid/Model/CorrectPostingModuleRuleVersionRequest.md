# Finbourne.Sdk.Lusid.Model.CorrectPostingModuleRuleVersionRequest

The corrected content of one version of a Posting Rule. The version keeps its rule identifier and version number.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **GeneralLedgerAccountCode** | **string** | Required | The general ledger account this version of the rule posts the Activity credit or debit to. |
| **RuleFilter** | **string** | Required | The filter syntax for this version of the rule. See https://support.lusid.com/docs/assigning-economic-activity-to-general-ledger-accounts-using-posting-rules for more information on filter syntax. |
| **EffectiveFrom** | **DateTimeOffset?** | Optional | The inclusive accounting date from which this version of the rule applies. If not set, it applies from the beginning of time. |
| **EffectiveUntil** | **DateTimeOffset?** | Optional | The exclusive accounting date until which this version of the rule applies. If not set, it applies until the end of time. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new CorrectPostingModuleRuleVersionRequest(
    generalLedgerAccountCode: "...",  // required — The general ledger account this version of the rule posts the Activity credit or debit to.
    ruleFilter: "...",  // required — The filter syntax for this version of the rule. See https://support.lusid.com/docs/assigning-economic-activity-to-general-ledger-accounts-using-posting-rules for more information on filter syntax.
    effectiveFrom: DateTimeOffset.Now,  // optional — The inclusive accounting date from which this version of the rule applies. If not set, it applies from the beginning of time.
    effectiveUntil: DateTimeOffset.Now  // optional — The exclusive accounting date until which this version of the rule applies. If not set, it applies until the end of time.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<CorrectPostingModuleRuleVersionRequest>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

