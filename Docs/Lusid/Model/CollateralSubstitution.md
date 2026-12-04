# Finbourne.Sdk.Lusid.Model.CollateralSubstitution

A swap of collateral already posted for cheaper free collateral under one margin item: what to take back and what  to post in its place, with the daily cost before and after. Delivery never covers less than the recall. An item  the pass found no swap for is listed with the reason. Amounts are in the agreement's base currency.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RunId** | **string** | Required | The run whose allocation pass made the substitution. Filterable. |
| **Outcome** | **string** | Required | What the pass found: Swapped, NoPostedCollateral, NoFreeInventory, NoCheaperCollateral or BelowMinimum. Filterable. |
| **InventorySource** | **string** | Required | Where the holdings were read from: RunStore for the proposal the run made. |
| **AsAt** | **DateTimeOffset** | Required | The asAt the holdings and terms were read at. |
| **AgreementId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **Item** | **string** | Optional | The margin item the collateral is posted against. Filterable. |
| **Counterparty** | [CounterpartyIdentifier](CounterpartyIdentifier.md) | Optional | *No description available.* |
| **BusinessDate** | **DateTimeOffset?** | Optional | The business date of the item&#39;s call, which a transaction for a line trades on. |
| **MarginAccount** | **string** | Optional | The code of the custodian account the item names for collateral we post, which a recall moves assets out of and a delivery moves them into. Null when the item names none. |
| **BaseCurrency** | **string** | Required | The agreement&#39;s base currency, which every amount is in. |
| **SubstitutedValue** | **decimal** | Required | The collateral value taken back, which the delivery replaces. Filterable. |
| **CarryBeforePerDay** | **decimal** | Required | What the collateral posted under the item costs the fund a day before the swap, in the base currency. Filterable. |
| **CarryAfterPerDay** | **decimal** | Required | What the collateral posted under the item costs a day after the swap, in the base currency. Filterable. |
| **SavingPerDay** | **decimal** | Required | What the swap saves a day: the carry before less the carry after. Zero when there is no swap. Filterable. |
| **Recall** | [List&lt;CollateralAllocationLine&gt;](CollateralAllocationLine.md) | Required | The posted assets to take back from the margin account, dearest first. |
| **Deliver** | [List&lt;CollateralAllocationLine&gt;](CollateralAllocationLine.md) | Required | The free assets to post in their place, cheapest first. Together they cover at least the value recalled. |
| **PostedExcluded** | [List&lt;CollateralAllocationLine&gt;](CollateralAllocationLine.md) | Required | Posted assets the swap could not consider, each with the constraint it failed. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new CollateralSubstitution(
    runId: "...",  // required — The run whose allocation pass made the substitution. Filterable.
    outcome: "...",  // required — What the pass found: Swapped, NoPostedCollateral, NoFreeInventory, NoCheaperCollateral or BelowMinimum. Filterable.
    inventorySource: "...",  // required — Where the holdings were read from: RunStore for the proposal the run made.
    asAt: DateTimeOffset.Now,  // required — The asAt the holdings and terms were read at.
    agreementId: new ResourceId(...),  // optional
    item: "...",  // optional — The margin item the collateral is posted against. Filterable.
    counterparty: new CounterpartyIdentifier(...),  // optional
    businessDate: DateTimeOffset.Now,  // optional — The business date of the item&#39;s call, which a transaction for a line trades on.
    marginAccount: "...",  // optional — The code of the custodian account the item names for collateral we post, which a recall moves assets out of and a delivery moves them into. Null when the item names none.
    baseCurrency: "...",  // required — The agreement&#39;s base currency, which every amount is in.
    substitutedValue: 0.0d,  // required — The collateral value taken back, which the delivery replaces. Filterable.
    carryBeforePerDay: 0.0d,  // required — What the collateral posted under the item costs the fund a day before the swap, in the base currency. Filterable.
    carryAfterPerDay: 0.0d,  // required — What the collateral posted under the item costs a day after the swap, in the base currency. Filterable.
    savingPerDay: 0.0d,  // required — What the swap saves a day: the carry before less the carry after. Zero when there is no swap. Filterable.
    recall: new List<CollateralAllocationLine>(),  // required — The posted assets to take back from the margin account, dearest first.
    deliver: new List<CollateralAllocationLine>(),  // required — The free assets to post in their place, cheapest first. Together they cover at least the value recalled.
    postedExcluded: new List<CollateralAllocationLine>()  // required — Posted assets the swap could not consider, each with the constraint it failed.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<CollateralSubstitution>(json);
```

- [ResourceId](ResourceId.md)
- [CounterpartyIdentifier](CounterpartyIdentifier.md)
- [CollateralAllocationLine](CollateralAllocationLine.md) — used in `Recall`
- [CollateralAllocationLine](CollateralAllocationLine.md) — used in `Deliver`
- [CollateralAllocationLine](CollateralAllocationLine.md) — used in `PostedExcluded`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

