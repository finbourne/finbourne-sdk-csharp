# Finbourne.Sdk.Lusid.Model.ValuationPointSettlementActivity

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **JournalEntryAction** | **string** | Required | Default for activity settled in the period. Reversal and TrueUp for the correction of activity dated in a period accepted before it: what was reported and is no longer so, and what replaced it. Available values: Default, Reversal, TrueUp. |
| **AccountingDate** | **DateTimeOffset** | Required | The activity date of a Default row. The start of the period a Reversal or TrueUp row is reported in. |
| **OriginalValuationPointCode** | **string** | Optional | The valuation point whose period contains the activity date of a Reversal or TrueUp row. Not populated for a Default row. |
| **CorrectionReason** | **string** | Optional | Why a Reversal or TrueUp row is reported: TransactionBackdated, TransactionAmended, TransactionCancelled, InstructionAdded, InstructionAmended, InstructionCancelled, InstructionRejected, AutomaticCancelled, EventAdded, EventAmended, EventCancelled or EntitlementChanged. EventAdded is an event that did not exist when the period was accepted, and EventAmended one that did and has changed since. Not populated for a Default row. Available values: TransactionBackdated, TransactionAmended, TransactionCancelled, InstructionAdded, InstructionAmended, InstructionCancelled, InstructionRejected, AutomaticCancelled, EventAmended, EventCancelled, EntitlementChanged, EventAdded. |
| **SettlementCurrency** | **string** | Optional | The ISO code of the currency the cash settled in. For a settlement in lieu this is the currency paid. |
| **PortfolioId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **SettlementActivity** | [SettlementActivity](SettlementActivity.md) | Required | *No description available.* |
| **Properties** | [Dictionary&lt;string, Property&gt;](Property.md) | Optional | The requested properties of the instrument the activity settles, and of its portfolio. Not populated when none are asked for. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ValuationPointSettlementActivity(
    journalEntryAction: "...",  // required — Default for activity settled in the period. Reversal and TrueUp for the correction of activity dated in a period accepted before it: what was reported and is no longer so, and what replaced it. Available values: Default, Reversal, TrueUp.
    accountingDate: DateTimeOffset.Now,  // required — The activity date of a Default row. The start of the period a Reversal or TrueUp row is reported in.
    originalValuationPointCode: "...",  // optional — The valuation point whose period contains the activity date of a Reversal or TrueUp row. Not populated for a Default row.
    correctionReason: "...",  // optional — Why a Reversal or TrueUp row is reported: TransactionBackdated, TransactionAmended, TransactionCancelled, InstructionAdded, InstructionAmended, InstructionCancelled, InstructionRejected, AutomaticCancelled, EventAdded, EventAmended, EventCancelled or EntitlementChanged. EventAdded is an event that did not exist when the period was accepted, and EventAmended one that did and has changed since. Not populated for a Default row. Available values: TransactionBackdated, TransactionAmended, TransactionCancelled, InstructionAdded, InstructionAmended, InstructionCancelled, InstructionRejected, AutomaticCancelled, EventAmended, EventCancelled, EntitlementChanged, EventAdded.
    settlementCurrency: "...",  // optional — The ISO code of the currency the cash settled in. For a settlement in lieu this is the currency paid.
    portfolioId: new ResourceId(...),  // required
    settlementActivity: new SettlementActivity(...),  // required
    properties: new Property(...)  // optional — The requested properties of the instrument the activity settles, and of its portfolio. Not populated when none are asked for.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ValuationPointSettlementActivity>(json);
```

- [ResourceId](ResourceId.md)
- [SettlementActivity](SettlementActivity.md)
- [Property](Property.md) — used in `Properties`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

