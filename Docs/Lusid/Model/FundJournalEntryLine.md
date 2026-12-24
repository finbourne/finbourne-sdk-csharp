# Finbourne.Sdk.Lusid.Model.FundJournalEntryLine

A Journal Entry line entity specifically for fund valuation point lines.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **AccountingDate** | **DateTimeOffset** | Required | The Journal Entry Line accounting date. |
| **ActivityDate** | **DateTimeOffset** | Required | The actual date of the activity. Differs from the accounting date when creating journals that would occur in a closed period. |
| **PortfolioId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **InstrumentId** | **string** | Required | To indicate the instrument of the transaction that the Journal Entry Line posted for, if applicable. |
| **InstrumentScope** | **string** | Required | The scope in which the Journal Entry Line instrument is in. |
| **SubHoldingKeys** | [Dictionary&lt;string, PerpetualProperty&gt;](PerpetualProperty.md) | Optional | The sub-holding properties which are part of the AccountingKey. |
| **TaxLotId** | **string** | Optional | If the holding type is &#39;B&#39; (settled cash balance), this is 1. Otherwise, this is the ID of a tax lot if applicable, or the source ID of the original transaction if not. |
| **GeneralLedgerAccountCode** | **string** | Required | The code of the account in the general ledger the Journal Entry was posted to. |
| **Local** | [CurrencyAndAmount](CurrencyAndAmount.md) | Required | *No description available.* |
| **Base** | [CurrencyAndAmount](CurrencyAndAmount.md) | Required | *No description available.* |
| **Units** | **decimal** | Required | Units held for the Journal Entry Line. |
| **PostingModuleCode** | **string** | Optional | The code of the posting module where the posting rules derived the Journal Entry lines. |
| **PostingRule** | **string** | Required | The rule generating the Journal Entry Line. |
| **PostingRuleVersion** | **int?** | Optional | The version of the rule generating the Journal Entry Line. Null where no rule matched the line. |
| **AsAtDate** | **DateTimeOffset** | Required | The corresponding input date and time of the Transaction generating the Journal Entry Line. |
| **ActivitiesDescription** | **string** | Optional | This would be the description of the business activities this Journal Entry Line is for. |
| **SourceType** | **string** | Required | The type of source for the Journal Entry Line. Available values: LusidTransaction, LusidValuation, Manual, External. |
| **SourceId** | **string** | Required | For the Lusid Source Type this will be the txn Id. For the rest will be what the user populates. |
| **Properties** | [Dictionary&lt;string, Property&gt;](Property.md) | Optional | A set of properties for the Abor. |
| **MovementName** | **string** | Optional | If the JE Line is generated from a transaction, the name of the side in the transaction type&#39;s movement. If from a valuation, this is &#39;MarkToMarket&#39;. |
| **TxnType** | **string** | Optional | If the JE Line is generated from a transaction, the type of that transaction. Null where the line is not linked to a transaction, such as a valuation line. |
| **HoldingType** | **string** | Required | One of the LUSID holding types such as &#39;P&#39; for position or &#39;B&#39; for settled cash balance. |
| **EconomicBucket** | **string** | Required | LUSID automatically categorises a JE Line into a broad economic bucket such as &#39;NA_Cost&#39; or &#39;PL_RealPriceGL&#39;. |
| **EconomicBucketComponent** | **string** | Optional | Sub bucket of the economic bucket. Premium/OID/MarketDiscount/AcquisitionPremium: the element of amortised cost realised on the line. CoreMarket: the realised price gain/loss in the local currency. CrossGainLoss: the realised gain/loss from the interaction of the price and FX movements. TradedInterest: interest bought or sold with the position, with variant &#39;Bought&#39; or &#39;Sold&#39;. Income/Expense: the line is the income or expense declared on the movement that produced it. Fee/Tax: the kind of charge declared on the movement, where the charge is a slice of a wider bucket such as &#39;CA_Capital&#39;, or of the income named by variant &#39;Coupon&#39; or &#39;Dividend&#39; on &#39;PL_Carry&#39;. ChargeableGain/IndexationAllowance/Rebasing1982: the split of a realised price gain under the UK chargeable-gains rules into the chargeable gain, the indexation allowance taken against it and, for a holding held on 31 March 1982, the rebasing difference; for a holding not in sterling the statutory gain is ChargeableGain plus the disposal&#39;s CrossGainLoss and PL_RealFXGL lines. Dilution: the dilution adjustment of a deal split into price components, on the line of the movement that reads Transaction/system/PriceComponentDilution. WashSaleDeferral: a loss the US wash sale rule disallows, on the ledger of a portfolio that elects the rule; on the date the replacement shares take the loss, lines of the same amount on their tax lot debit &#39;NA_Cost&#39; and credit &#39;PL_RealPriceGL&#39;, and credit &#39;NA_UnrealPriceGL&#39; and debit &#39;PL_UnrealPriceGL&#39; so that net assets do not move, and the lines are reversed when the replacement shares are sold. The &#39;PL_RealPriceGL&#39; line carries the variant &#39;ShortTerm&#39; or &#39;LongTerm&#39; for the tax holding period of the shares sold, and the other lines carry none. Where the term of a sale for tax differs from its term on the books, a pair of lines that sums to nil, on &#39;PL_RealPriceGL&#39; and on &#39;PL_RealFXGL&#39;, moves the sale&#39;s book gain or loss from the one variant to the other. The term for tax counts days and includes the holding period carried over from shares sold at a deferred loss. A lot taken on already carrying a disallowed loss (&#39;washSaleTakeOn&#39;) has no line with this component on the date it is taken on yet, and its sale writes the lines of the reversal alone. The component is to appear on the take-on as well, on lines of the amount carried that debit &#39;NA_Cost&#39;, credit &#39;NA_UnrealPriceGL&#39;, debit &#39;PL_UnrealPriceGL&#39; and credit &#39;PL_Other&#39;, because that loss was realised before the lot was taken on; for such a lot the lines of this component then do not sum to nil in each economic bucket. Available values: Undefined, Premium, OID, MarketDiscount, AcquisitionPremium, CoreMarket, CrossGainLoss, TradedInterest, Income, Expense, Fee, Tax, ChargeableGain, IndexationAllowance, Rebasing1982, Dilution, WashSaleDeferral. |
| **EconomicBucketVariant** | **string** | Optional | Further categorisation of a journal entry line. LongTerm/ShortTerm: based on whether the ActivityDate is more than a year after the purchase trade date. Bought/Sold: the direction of traded interest. Rounding: a cost normalisation line that removes a rounding difference. TradeDateToSettlementDate: FX gain/loss between trade date and settlement date. InLieuSubstitution: FX gain/loss from settling in a different currency when the original settlement currency is the portfolio base currency. Coupon/Dividend: the kind of income declared on the movement that produced the line, for the gross income line and for a Fee or Tax taken out of that income. Fee/Tax: the kind of charge declared on the movement that produced the line, where the whole line is the charge (&#39;PL_Fees&#39;, or &#39;PL_Carry&#39; with component &#39;Expense&#39;). DeemedDisposal: realised gain from rebasing a holding&#39;s cost to its value at a valuation point, without disposing of any units. Available values: Undefined, ShortTerm, LongTerm, Bought, Sold, TradeDateToSettlementDate, Rounding, InLieuSubstitution, Coupon, Dividend, Fee, Tax, DeemedDisposal. |
| **Levels** | **List&lt;string&gt;** | Optional | Resolved data from the general ledger profile where the GeneralLedgerProfileCode is specified in the GetJournalEntryLines request body. |
| **SourceLevels** | **List&lt;string&gt;** | Optional | Source data from the general ledger profile where the GeneralLedgerProfileCode is specified in the GetJournalEntryLines request body. |
| **MovementSign** | **string** | Optional | Indicates if the Journal Entry Line corresponds to a Long or Short movement. Available values: NA, Long, Short. |
| **HoldingSign** | **string** | Optional | Indicates if the Journal Entry Line is operating against a Long or Short holding. Available values: NA, Long, Short. |
| **LedgerColumn** | **string** | Optional | Indicates if the Journal Entry Line is credit or debit. Available values: Debit, Credit. |
| **JournalEntryLineType** | **string** | Optional | Indicates the Journal Entry Line type. Available values: Default, Reversal, TrueUp. |
| **ShareClassBreakdowns** | [List&lt;JournalEntryLineShareClassBreakdown&gt;](JournalEntryLineShareClassBreakdown.md) | Optional | Share Class breakdown data for this Journal Entry Line. |
| **CustodianAccountId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **CustodianAccountType** | **string** | Optional | Indicates the Account Type of the resolved Custodian Account for this Journal Entry Line. |
| **BucketMemberships** | [List&lt;BucketMembership&gt;](BucketMembership.md) | Optional | The bucket this Journal Entry Line is assigned to in each of the Fund Configuration&#39;s bucket sets that covers the NAV type, in bucket set definition order. Each bucket set classifies the line independently, so a line normally carries one entry per bucket set. |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new FundJournalEntryLine(
    accountingDate: DateTimeOffset.Now,  // required — The Journal Entry Line accounting date.
    activityDate: DateTimeOffset.Now,  // required — The actual date of the activity. Differs from the accounting date when creating journals that would occur in a closed period.
    portfolioId: new ResourceId(...),  // required
    instrumentId: "...",  // required — To indicate the instrument of the transaction that the Journal Entry Line posted for, if applicable.
    instrumentScope: "...",  // required — The scope in which the Journal Entry Line instrument is in.
    subHoldingKeys: new PerpetualProperty(...),  // optional — The sub-holding properties which are part of the AccountingKey.
    taxLotId: "...",  // optional — If the holding type is &#39;B&#39; (settled cash balance), this is 1. Otherwise, this is the ID of a tax lot if applicable, or the source ID of the original transaction if not.
    generalLedgerAccountCode: "...",  // required — The code of the account in the general ledger the Journal Entry was posted to.
    local: new CurrencyAndAmount(...),  // required
    varBase: new CurrencyAndAmount(...),  // required
    units: 0.0d,  // required — Units held for the Journal Entry Line.
    postingModuleCode: "...",  // optional — The code of the posting module where the posting rules derived the Journal Entry lines.
    postingRule: "...",  // required — The rule generating the Journal Entry Line.
    postingRuleVersion: 0,  // optional — The version of the rule generating the Journal Entry Line. Null where no rule matched the line.
    asAtDate: DateTimeOffset.Now,  // required — The corresponding input date and time of the Transaction generating the Journal Entry Line.
    activitiesDescription: "...",  // optional — This would be the description of the business activities this Journal Entry Line is for.
    sourceType: "...",  // required — The type of source for the Journal Entry Line. Available values: LusidTransaction, LusidValuation, Manual, External.
    sourceId: "...",  // required — For the Lusid Source Type this will be the txn Id. For the rest will be what the user populates.
    properties: new Property(...),  // optional — A set of properties for the Abor.
    movementName: "...",  // optional — If the JE Line is generated from a transaction, the name of the side in the transaction type&#39;s movement. If from a valuation, this is &#39;MarkToMarket&#39;.
    txnType: "...",  // optional — If the JE Line is generated from a transaction, the type of that transaction. Null where the line is not linked to a transaction, such as a valuation line.
    holdingType: "...",  // required — One of the LUSID holding types such as &#39;P&#39; for position or &#39;B&#39; for settled cash balance.
    economicBucket: "...",  // required — LUSID automatically categorises a JE Line into a broad economic bucket such as &#39;NA_Cost&#39; or &#39;PL_RealPriceGL&#39;.
    economicBucketComponent: "...",  // optional — Sub bucket of the economic bucket. Premium/OID/MarketDiscount/AcquisitionPremium: the element of amortised cost realised on the line. CoreMarket: the realised price gain/loss in the local currency. CrossGainLoss: the realised gain/loss from the interaction of the price and FX movements. TradedInterest: interest bought or sold with the position, with variant &#39;Bought&#39; or &#39;Sold&#39;. Income/Expense: the line is the income or expense declared on the movement that produced it. Fee/Tax: the kind of charge declared on the movement, where the charge is a slice of a wider bucket such as &#39;CA_Capital&#39;, or of the income named by variant &#39;Coupon&#39; or &#39;Dividend&#39; on &#39;PL_Carry&#39;. ChargeableGain/IndexationAllowance/Rebasing1982: the split of a realised price gain under the UK chargeable-gains rules into the chargeable gain, the indexation allowance taken against it and, for a holding held on 31 March 1982, the rebasing difference; for a holding not in sterling the statutory gain is ChargeableGain plus the disposal&#39;s CrossGainLoss and PL_RealFXGL lines. Dilution: the dilution adjustment of a deal split into price components, on the line of the movement that reads Transaction/system/PriceComponentDilution. WashSaleDeferral: a loss the US wash sale rule disallows, on the ledger of a portfolio that elects the rule; on the date the replacement shares take the loss, lines of the same amount on their tax lot debit &#39;NA_Cost&#39; and credit &#39;PL_RealPriceGL&#39;, and credit &#39;NA_UnrealPriceGL&#39; and debit &#39;PL_UnrealPriceGL&#39; so that net assets do not move, and the lines are reversed when the replacement shares are sold. The &#39;PL_RealPriceGL&#39; line carries the variant &#39;ShortTerm&#39; or &#39;LongTerm&#39; for the tax holding period of the shares sold, and the other lines carry none. Where the term of a sale for tax differs from its term on the books, a pair of lines that sums to nil, on &#39;PL_RealPriceGL&#39; and on &#39;PL_RealFXGL&#39;, moves the sale&#39;s book gain or loss from the one variant to the other. The term for tax counts days and includes the holding period carried over from shares sold at a deferred loss. A lot taken on already carrying a disallowed loss (&#39;washSaleTakeOn&#39;) has no line with this component on the date it is taken on yet, and its sale writes the lines of the reversal alone. The component is to appear on the take-on as well, on lines of the amount carried that debit &#39;NA_Cost&#39;, credit &#39;NA_UnrealPriceGL&#39;, debit &#39;PL_UnrealPriceGL&#39; and credit &#39;PL_Other&#39;, because that loss was realised before the lot was taken on; for such a lot the lines of this component then do not sum to nil in each economic bucket. Available values: Undefined, Premium, OID, MarketDiscount, AcquisitionPremium, CoreMarket, CrossGainLoss, TradedInterest, Income, Expense, Fee, Tax, ChargeableGain, IndexationAllowance, Rebasing1982, Dilution, WashSaleDeferral.
    economicBucketVariant: "...",  // optional — Further categorisation of a journal entry line. LongTerm/ShortTerm: based on whether the ActivityDate is more than a year after the purchase trade date. Bought/Sold: the direction of traded interest. Rounding: a cost normalisation line that removes a rounding difference. TradeDateToSettlementDate: FX gain/loss between trade date and settlement date. InLieuSubstitution: FX gain/loss from settling in a different currency when the original settlement currency is the portfolio base currency. Coupon/Dividend: the kind of income declared on the movement that produced the line, for the gross income line and for a Fee or Tax taken out of that income. Fee/Tax: the kind of charge declared on the movement that produced the line, where the whole line is the charge (&#39;PL_Fees&#39;, or &#39;PL_Carry&#39; with component &#39;Expense&#39;). DeemedDisposal: realised gain from rebasing a holding&#39;s cost to its value at a valuation point, without disposing of any units. Available values: Undefined, ShortTerm, LongTerm, Bought, Sold, TradeDateToSettlementDate, Rounding, InLieuSubstitution, Coupon, Dividend, Fee, Tax, DeemedDisposal.
    levels: ,  // optional — Resolved data from the general ledger profile where the GeneralLedgerProfileCode is specified in the GetJournalEntryLines request body.
    sourceLevels: ,  // optional — Source data from the general ledger profile where the GeneralLedgerProfileCode is specified in the GetJournalEntryLines request body.
    movementSign: "...",  // optional — Indicates if the Journal Entry Line corresponds to a Long or Short movement. Available values: NA, Long, Short.
    holdingSign: "...",  // optional — Indicates if the Journal Entry Line is operating against a Long or Short holding. Available values: NA, Long, Short.
    ledgerColumn: "...",  // optional — Indicates if the Journal Entry Line is credit or debit. Available values: Debit, Credit.
    journalEntryLineType: "...",  // optional — Indicates the Journal Entry Line type. Available values: Default, Reversal, TrueUp.
    shareClassBreakdowns: new List<JournalEntryLineShareClassBreakdown>(),  // optional — Share Class breakdown data for this Journal Entry Line.
    custodianAccountId: new ResourceId(...),  // optional
    custodianAccountType: "...",  // optional — Indicates the Account Type of the resolved Custodian Account for this Journal Entry Line.
    bucketMemberships: new List<BucketMembership>(),  // optional — The bucket this Journal Entry Line is assigned to in each of the Fund Configuration&#39;s bucket sets that covers the NAV type, in bucket set definition order. Each bucket set classifies the line independently, so a line normally carries one entry per bucket set.
    links: new List<Link>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<FundJournalEntryLine>(json);
```

- [ResourceId](ResourceId.md)
- [PerpetualProperty](PerpetualProperty.md) — used in `SubHoldingKeys`
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [CurrencyAndAmount](CurrencyAndAmount.md)
- [Property](Property.md) — used in `Properties`
- [JournalEntryLineShareClassBreakdown](JournalEntryLineShareClassBreakdown.md) — used in `ShareClassBreakdowns`
- [ResourceId](ResourceId.md)
- [BucketMembership](BucketMembership.md) — used in `BucketMemberships`
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

