# Finbourne.Sdk.Lusid.Model.WithholdingTaxClaim

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **ClaimId** | **string** | Required | The id of the claim: the id of the dividend transaction that created it. A dividend with more than one reclaim leg has one claim for each sub-holding key. |
| **PortfolioId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **FundId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **LusidInstrumentId** | **string** | Required | The LUSID instrument id of the instrument that paid the dividend. |
| **SubHoldingKeys** | [Dictionary&lt;string, PerpetualProperty&gt;](PerpetualProperty.md) | Optional | The sub-holding keys of the claim. |
| **Currency** | **string** | Required | The currency of the claim. |
| **ClaimAmount** | **decimal** | Required | The amount of tax to reclaim, in the claim currency. |
| **BaseCurrency** | **string** | Required | The base currency of the portfolio. |
| **BaseAmountAtCreation** | **decimal?** | Optional | The claim amount in the base currency, at the exchange rate of the dividend&#39;s trade date. Null when the dividend recorded no rate. |
| **BaseOutstandingAtCreation** | **decimal?** | Optional | The amount still owed in the base currency, at the exchange rate of the dividend&#39;s trade date. Null when the dividend recorded no rate. |
| **TradeDate** | **DateTimeOffset** | Required | The trade date of the dividend that created the claim. |
| **PayDate** | **DateTimeOffset** | Required | The datetime at which the claim falls due: the contractual settlement date of its reclaim leg. |
| **Status** | **string** | Required | The status of the claim. Available values: Open, PartiallyReceived, FullyReceived, WrittenOff. |
| **Received** | **decimal** | Required | The amount received in cash, in the claim currency. |
| **WrittenOff** | **decimal** | Required | The amount written off, in the claim currency. |
| **Outstanding** | **decimal** | Required | The amount still owed, in the claim currency. |
| **AgeInDays** | **int** | Required | The age of the claim in whole days, from its pay date to the effective datetime of the query. It is negative before the pay date. |
| **InstructionIds** | **List&lt;string&gt;** | Required | The ids of the settlement instructions that settled or wrote off the claim, in settlement date order. |
| **CorrectedUpBy** | **decimal?** | Optional | The amount by which a correction raised the claim after a write-off that states the claim amount at booking, in the claim currency. Null when no such write-off shows a rise that the claim still owes. |
| **Held** | **decimal** | Optional | The cash that the claim holds beyond its amount, in the claim currency, with the sign of the claim amount. Zero when it holds none. |
| **OverreceivedBy** | **decimal?** | Optional | The part of the held cash that a correction caused, in the claim currency, with the sign of the claim amount: the amount by which the claim is now below the claim amount at booking that a receipt states, up to the held cash. It has no value when no correction caused held cash. |
| **Windfall** | **decimal** | Optional | The held cash that confirmations took as windfall, in the claim currency, with the sign of the claim amount. Zero when none is confirmed. |
| **TaxMarket** | **string** | Optional | The tax market of the claim: the country of the instrument that paid the dividend, as the withholding tax calculation read it. Null when it read none. |
| **Deadline** | **DateTimeOffset?** | Optional | The last day on which the claim is in time, at midnight UTC: the claim is in time for the whole of that UTC day. It comes from the claim deadline dataset of the withholding tax configuration of the portfolio, or of its fund when the portfolio has no withholding tax parameters of its own. Null when that configuration names no claim deadline dataset, or when no deadline applies to the claim. |
| **NoDeadlineReason** | **string** | Optional | Why a claim that still owes money has no deadline although its portfolio has a claim deadline dataset: NoDeadlineRow when no claim deadline was in force on the pay date for the tax market of the claim, or NoTaxMarket when the claim has no tax market. The rows of one claim id owe money together, so a row can show a reason when another row of its claim owes. Null for any other claim. Available values: NoDeadlineRow, NoTaxMarket. |
| **Flags** | **List&lt;string&gt;** | Optional | The reasons to look at the claim at the effective datetime of the list, in a fixed order: Expired when the claim still owes money after its deadline, NoDeadline when the claim still owes money and no claim deadline applies to it, CashHeld when a part of the claim holds cash beyond its amount, also when another part still owes money, Overreceived when a correction caused held cash, and CorrectedUp when a correction raised the claim after a write-off. A flag is for the whole claim, so every part of one dividend&#39;s claim shows the same flags. Empty when the claim has none. Available values: Expired, NoDeadline, CashHeld, Overreceived, CorrectedUp. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new WithholdingTaxClaim(
    claimId: "...",  // required — The id of the claim: the id of the dividend transaction that created it. A dividend with more than one reclaim leg has one claim for each sub-holding key.
    portfolioId: new ResourceId(...),  // required
    fundId: new ResourceId(...),  // optional
    lusidInstrumentId: "...",  // required — The LUSID instrument id of the instrument that paid the dividend.
    subHoldingKeys: new PerpetualProperty(...),  // optional — The sub-holding keys of the claim.
    currency: "...",  // required — The currency of the claim.
    claimAmount: 0.0d,  // required — The amount of tax to reclaim, in the claim currency.
    baseCurrency: "...",  // required — The base currency of the portfolio.
    baseAmountAtCreation: 0.0d,  // optional — The claim amount in the base currency, at the exchange rate of the dividend&#39;s trade date. Null when the dividend recorded no rate.
    baseOutstandingAtCreation: 0.0d,  // optional — The amount still owed in the base currency, at the exchange rate of the dividend&#39;s trade date. Null when the dividend recorded no rate.
    tradeDate: DateTimeOffset.Now,  // required — The trade date of the dividend that created the claim.
    payDate: DateTimeOffset.Now,  // required — The datetime at which the claim falls due: the contractual settlement date of its reclaim leg.
    status: "...",  // required — The status of the claim. Available values: Open, PartiallyReceived, FullyReceived, WrittenOff.
    received: 0.0d,  // required — The amount received in cash, in the claim currency.
    writtenOff: 0.0d,  // required — The amount written off, in the claim currency.
    outstanding: 0.0d,  // required — The amount still owed, in the claim currency.
    ageInDays: 0,  // required — The age of the claim in whole days, from its pay date to the effective datetime of the query. It is negative before the pay date.
    instructionIds: ,  // required — The ids of the settlement instructions that settled or wrote off the claim, in settlement date order.
    correctedUpBy: 0.0d,  // optional — The amount by which a correction raised the claim after a write-off that states the claim amount at booking, in the claim currency. Null when no such write-off shows a rise that the claim still owes.
    held: 0.0d,  // optional — The cash that the claim holds beyond its amount, in the claim currency, with the sign of the claim amount. Zero when it holds none.
    overreceivedBy: 0.0d,  // optional — The part of the held cash that a correction caused, in the claim currency, with the sign of the claim amount: the amount by which the claim is now below the claim amount at booking that a receipt states, up to the held cash. It has no value when no correction caused held cash.
    windfall: 0.0d,  // optional — The held cash that confirmations took as windfall, in the claim currency, with the sign of the claim amount. Zero when none is confirmed.
    taxMarket: "...",  // optional — The tax market of the claim: the country of the instrument that paid the dividend, as the withholding tax calculation read it. Null when it read none.
    deadline: DateTimeOffset.Now,  // optional — The last day on which the claim is in time, at midnight UTC: the claim is in time for the whole of that UTC day. It comes from the claim deadline dataset of the withholding tax configuration of the portfolio, or of its fund when the portfolio has no withholding tax parameters of its own. Null when that configuration names no claim deadline dataset, or when no deadline applies to the claim.
    noDeadlineReason: "...",  // optional — Why a claim that still owes money has no deadline although its portfolio has a claim deadline dataset: NoDeadlineRow when no claim deadline was in force on the pay date for the tax market of the claim, or NoTaxMarket when the claim has no tax market. The rows of one claim id owe money together, so a row can show a reason when another row of its claim owes. Null for any other claim. Available values: NoDeadlineRow, NoTaxMarket.
    flags:   // optional — The reasons to look at the claim at the effective datetime of the list, in a fixed order: Expired when the claim still owes money after its deadline, NoDeadline when the claim still owes money and no claim deadline applies to it, CashHeld when a part of the claim holds cash beyond its amount, also when another part still owes money, Overreceived when a correction caused held cash, and CorrectedUp when a correction raised the claim after a write-off. A flag is for the whole claim, so every part of one dividend&#39;s claim shows the same flags. Empty when the claim has none. Available values: Expired, NoDeadline, CashHeld, Overreceived, CorrectedUp.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<WithholdingTaxClaim>(json);
```

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [PerpetualProperty](PerpetualProperty.md) — used in `SubHoldingKeys`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

