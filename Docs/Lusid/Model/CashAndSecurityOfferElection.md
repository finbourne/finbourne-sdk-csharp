# Finbourne.Sdk.Lusid.Model.CashAndSecurityOfferElection

Election for events that result in both cash and equity via a merger or acquisition
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **CashOfferCurrency** | **string** | Required | Currency of the cash offer |
| **CashOfferPrice** | **decimal** | Required | Price per share of the cash offer |
| **CostFactor** | **decimal?** | Optional | Optional. The fraction of cost that is transferred from the existing shares to the new shares. |
| **ElectionKey** | **string** | Required | Unique key associated to this election. |
| **IsChosen** | **bool** | Optional | Is this the election that has been explicitly chosen from multiple options. |
| **IsDefault** | **bool** | Optional | Is this election automatically applied in the absence of an election having been made.  May only be true for one election if multiple are provided. |
| **UnitsRatio** | [UnitsRatio](UnitsRatio.md) | Required | *No description available.* |
| **ConsentFeePrice** | **decimal?** | Optional | Optional. The consent fee paid to holders who consent, on top of the exchange consideration. Quoted per 1,000 of face for bonds, using the current notional at the effective date of the event, and per unit for other instruments. Must be greater than 0. Required together with ConsentFeeCurrency, and only supported on an ExchangeOfferEvent. |
| **ConsentFeeCurrency** | **string** | Optional | Optional. Currency of the consent fee. Required if a consent fee price is provided, and only supported on an ExchangeOfferEvent. |
| **PaymentDate** | **DateTimeOffset?** | Optional | Optional. The date this option pays, for both its cash and its security. On MergerEvent,  RepurchaseOfferEvent and ExchangeOfferEvent it sets the settlement date of this option&#39;s transactions;  when omitted, the event-level date applies. Not supported on other events. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new CashAndSecurityOfferElection(
    cashOfferCurrency: "...",  // required — Currency of the cash offer
    cashOfferPrice: 0.0d,  // required — Price per share of the cash offer
    costFactor: 0.0d,  // optional — Optional. The fraction of cost that is transferred from the existing shares to the new shares.
    electionKey: "...",  // required — Unique key associated to this election.
    isChosen: true,  // optional — Is this the election that has been explicitly chosen from multiple options.
    isDefault: true,  // optional — Is this election automatically applied in the absence of an election having been made.  May only be true for one election if multiple are provided.
    unitsRatio: new UnitsRatio(...),  // required
    consentFeePrice: 0.0d,  // optional — Optional. The consent fee paid to holders who consent, on top of the exchange consideration. Quoted per 1,000 of face for bonds, using the current notional at the effective date of the event, and per unit for other instruments. Must be greater than 0. Required together with ConsentFeeCurrency, and only supported on an ExchangeOfferEvent.
    consentFeeCurrency: "...",  // optional — Optional. Currency of the consent fee. Required if a consent fee price is provided, and only supported on an ExchangeOfferEvent.
    paymentDate: DateTimeOffset.Now  // optional — Optional. The date this option pays, for both its cash and its security. On MergerEvent,  RepurchaseOfferEvent and ExchangeOfferEvent it sets the settlement date of this option&#39;s transactions;  when omitted, the event-level date applies. Not supported on other events.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<CashAndSecurityOfferElection>(json);
```

- [UnitsRatio](UnitsRatio.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

