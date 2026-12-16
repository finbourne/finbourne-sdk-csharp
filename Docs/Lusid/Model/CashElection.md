# Finbourne.Sdk.Lusid.Model.CashElection

Cash election for Events that result in a cash payment.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **ElectionKey** | **string** | Required | Unique key used to identify this election. |
| **ExchangeRate** | **decimal?** | Optional | The exchange rate if this is not the declared CashElection.  Defaults to 1 if Election is Declared. |
| **DividendRate** | **decimal?** | Optional | The payment rate for this CashElection. |
| **IsChosen** | **bool** | Optional | Has this election been chosen.  Only one Election may be Chosen per Event. |
| **IsDeclared** | **bool** | Optional | Is this the declared CashElection.  Only one Election may be Declared per Event. |
| **IsDefault** | **bool** | Optional | Is this election the default.  Only one Election may be Default per Event |
| **DividendCurrency** | **string** | Required | The payment currency for this CashElection. |
| **PaymentDate** | **DateTimeOffset?** | Optional | Optional option-level payment date. When set, it takes precedence over the event-level payment date; when omitted, the event-level payment date applies. |
| **RateBreakdown** | [List&lt;RateBreakdownComponent&gt;](RateBreakdownComponent.md) | Optional | Optional tax-characterised payout lines for this election (CashDividendEvent only). When absent or empty, the election produces a single standard payment. |
| **Instalments** | [List&lt;CashDividendInstalment&gt;](CashDividendInstalment.md) | Optional | Optional instalments for this election (CashDividendEvent only). Each pays its part of the dividend rate on its own payment date, as its own transaction. The instalment rates must sum to the election&#39;s dividendRate, the event&#39;s paymentDate must be the latest instalment paymentDate, and at least one instalment must be dated. An instalment without a paymentDate books nothing until the date is added. When absent or empty, the election pays once on its payment date. Not combined with rateBreakdown or with an election-level paymentDate. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new CashElection(
    electionKey: "...",  // required — Unique key used to identify this election.
    exchangeRate: 0.0d,  // optional — The exchange rate if this is not the declared CashElection.  Defaults to 1 if Election is Declared.
    dividendRate: 0.0d,  // optional — The payment rate for this CashElection.
    isChosen: true,  // optional — Has this election been chosen.  Only one Election may be Chosen per Event.
    isDeclared: true,  // optional — Is this the declared CashElection.  Only one Election may be Declared per Event.
    isDefault: true,  // optional — Is this election the default.  Only one Election may be Default per Event
    dividendCurrency: "...",  // required — The payment currency for this CashElection.
    paymentDate: DateTimeOffset.Now,  // optional — Optional option-level payment date. When set, it takes precedence over the event-level payment date; when omitted, the event-level payment date applies.
    rateBreakdown: new List<RateBreakdownComponent>(),  // optional — Optional tax-characterised payout lines for this election (CashDividendEvent only). When absent or empty, the election produces a single standard payment.
    instalments: new List<CashDividendInstalment>()  // optional — Optional instalments for this election (CashDividendEvent only). Each pays its part of the dividend rate on its own payment date, as its own transaction. The instalment rates must sum to the election&#39;s dividendRate, the event&#39;s paymentDate must be the latest instalment paymentDate, and at least one instalment must be dated. An instalment without a paymentDate books nothing until the date is added. When absent or empty, the election pays once on its payment date. Not combined with rateBreakdown or with an election-level paymentDate.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<CashElection>(json);
```

- [RateBreakdownComponent](RateBreakdownComponent.md) — used in `RateBreakdown`
- [CashDividendInstalment](CashDividendInstalment.md) — used in `Instalments`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

