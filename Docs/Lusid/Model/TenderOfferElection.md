# Finbourne.Sdk.Lusid.Model.TenderOfferElection

Election for events that result in cash via a merger or acquisition
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **TenderOfferCurrency** | **string** | Required | Currency of the cash offer |
| **TenderOfferPrice** | **decimal** | Required | Price per share of the cash offer |
| **ElectionKey** | **string** | Required | Unique key associated to this election. |
| **IsChosen** | **bool** | Optional | Is this the election that has been explicitly chosen from multiple options. |
| **IsDefault** | **bool** | Optional | Is this election automatically applied in the absence of an election having been made.  May only be true for one election if multiple are provided. |
| **PaymentDate** | **DateTimeOffset?** | Optional | Optional. The date this option pays. On RepurchaseOfferEvent it sets the settlement date of this  option&#39;s transactions; when omitted, the event-level date applies. Not supported on other events. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TenderOfferElection(
    tenderOfferCurrency: "...",  // required — Currency of the cash offer
    tenderOfferPrice: 0.0d,  // required — Price per share of the cash offer
    electionKey: "...",  // required — Unique key associated to this election.
    isChosen: true,  // optional — Is this the election that has been explicitly chosen from multiple options.
    isDefault: true,  // optional — Is this election automatically applied in the absence of an election having been made.  May only be true for one election if multiple are provided.
    paymentDate: DateTimeOffset.Now  // optional — Optional. The date this option pays. On RepurchaseOfferEvent it sets the settlement date of this  option&#39;s transactions; when omitted, the event-level date applies. Not supported on other events.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TenderOfferElection>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

