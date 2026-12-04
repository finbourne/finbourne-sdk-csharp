# Finbourne.Sdk.Lusid.Model.EntitlementLegRequest

One child position or cash movement produced by a holding entitlement.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **LegId** | **string** | Required | The identifier of this leg, unique within the entitlement and included in the identifiers of the transactions it produces. It must not contain &#39;-&#39; |
| **InstrumentScope** | **string** | Optional | The scope of the instrument this leg receives. Given together with the instrument identifier |
| **InstrumentId** | **string** | Optional | The LUSID instrument identifier of the instrument this leg receives. Required for CarryCost, ReceiveAndSell, ReceiveInterestInKind and ReceiveDividendInKind, optional for RealiseAtAmount where its absence settles the proceeds to cash, and absent for every treatment that produces no position |
| **Units** | **decimal?** | Optional | The units this leg receives. Required where the leg names an instrument and absent where it does not |
| **CostFraction** | **decimal?** | Optional | The share of the parent&#39;s pre-event cost that this leg takes, from 0 to 1. Required for CarryCost and ReceiveAndSell and absent otherwise. The fractions across all legs must not sum to more than 1 |
| **CashPaid** | **decimal?** | Optional | The cash the holder pays to receive this leg. It adds to the leg&#39;s cost and is neither income nor expense. Must not be negative |
| **Price** | **decimal?** | Optional | The stated price of this leg. Must not be negative for RealiseAtAmount and ReceiveAndSell |
| **Amount** | **decimal?** | Optional | The stated amount of this leg. Required unless the treatment is CarryCost. For RealiseCash it is the signed cash moved; for ReceiveInterestInKind, ReceiveDividendInKind and for every other treatment that produces no position it must be positive. For RealiseAtAmount and ReceiveAndSell it must not be negative |
| **SettlementCurrency** | **string** | Optional | The currency of this leg&#39;s cash movement. Defaults to the currency of the holding, and must be that currency where given. The RealiseAtAmount legs of an entitlement must all settle in one currency |
| **Treatment** | **string** | Required | How this leg is booked: CarryCost, RealiseAtAmount, ReceiveAndSell, RealiseCash, ExpenseCash, ReturnOfCapital, ReceiveDividendIncome, ReceiveInterestIncome, ReceiveOtherIncome, PayWithholdingTax, PayFee, ReceiveInterestInKind, ReclassifyIncomeAsCapital or ReceiveDividendInKind. Available values: CarryCost, RealiseAtAmount, ReceiveAndSell, RealiseCash, ExpenseCash, ReturnOfCapital, ReceiveDividendIncome, ReceiveInterestIncome, ReceiveOtherIncome, PayWithholdingTax, PayFee, ReceiveInterestInKind, ReclassifyIncomeAsCapital, ReceiveDividendInKind. |
| **TransactionProperties** | [Dictionary&lt;string, PerpetualProperty&gt;](PerpetualProperty.md) | Optional | The transaction properties to set on every transaction this leg books, at most 100. Each must be in the Transaction domain. A value given here replaces the value the entitlement gives for the same property on this leg&#39;s transactions, and the value the transaction template gives |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new EntitlementLegRequest(
    legId: "...",  // required — The identifier of this leg, unique within the entitlement and included in the identifiers of the transactions it produces. It must not contain &#39;-&#39;
    instrumentScope: "...",  // optional — The scope of the instrument this leg receives. Given together with the instrument identifier
    instrumentId: "...",  // optional — The LUSID instrument identifier of the instrument this leg receives. Required for CarryCost, ReceiveAndSell, ReceiveInterestInKind and ReceiveDividendInKind, optional for RealiseAtAmount where its absence settles the proceeds to cash, and absent for every treatment that produces no position
    units: 0.0d,  // optional — The units this leg receives. Required where the leg names an instrument and absent where it does not
    costFraction: 0.0d,  // optional — The share of the parent&#39;s pre-event cost that this leg takes, from 0 to 1. Required for CarryCost and ReceiveAndSell and absent otherwise. The fractions across all legs must not sum to more than 1
    cashPaid: 0.0d,  // optional — The cash the holder pays to receive this leg. It adds to the leg&#39;s cost and is neither income nor expense. Must not be negative
    price: 0.0d,  // optional — The stated price of this leg. Must not be negative for RealiseAtAmount and ReceiveAndSell
    amount: 0.0d,  // optional — The stated amount of this leg. Required unless the treatment is CarryCost. For RealiseCash it is the signed cash moved; for ReceiveInterestInKind, ReceiveDividendInKind and for every other treatment that produces no position it must be positive. For RealiseAtAmount and ReceiveAndSell it must not be negative
    settlementCurrency: "...",  // optional — The currency of this leg&#39;s cash movement. Defaults to the currency of the holding, and must be that currency where given. The RealiseAtAmount legs of an entitlement must all settle in one currency
    treatment: "...",  // required — How this leg is booked: CarryCost, RealiseAtAmount, ReceiveAndSell, RealiseCash, ExpenseCash, ReturnOfCapital, ReceiveDividendIncome, ReceiveInterestIncome, ReceiveOtherIncome, PayWithholdingTax, PayFee, ReceiveInterestInKind, ReclassifyIncomeAsCapital or ReceiveDividendInKind. Available values: CarryCost, RealiseAtAmount, ReceiveAndSell, RealiseCash, ExpenseCash, ReturnOfCapital, ReceiveDividendIncome, ReceiveInterestIncome, ReceiveOtherIncome, PayWithholdingTax, PayFee, ReceiveInterestInKind, ReclassifyIncomeAsCapital, ReceiveDividendInKind.
    transactionProperties: new PerpetualProperty(...)  // optional — The transaction properties to set on every transaction this leg books, at most 100. Each must be in the Transaction domain. A value given here replaces the value the entitlement gives for the same property on this leg&#39;s transactions, and the value the transaction template gives
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<EntitlementLegRequest>(json);
```

- [PerpetualProperty](PerpetualProperty.md) — used in `TransactionProperties`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

