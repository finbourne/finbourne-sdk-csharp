# Finbourne.Sdk.Lusid.Model.CashDividendInstalment

One instalment of a CashElection on a CashDividendEvent: a part of the election's dividend rate that pays on  its own date. An instalment whose payment date is not yet announced stays on the event and counts toward the  election's rate, but books nothing until the date is added.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InstalmentKey** | **string** | Required | Identity of the instalment within its election, unique per election. Carried into the generated transaction id, so amending one instalment leaves the others&#39; transactions unchanged. |
| **DividendRate** | **decimal** | Required | Per-unit amount of this instalment, in the parent election&#39;s dividend currency. |
| **PaymentDate** | **DateTimeOffset?** | Optional | The date this instalment pays, on or after the event&#39;s exDate. Omit it while the date is not yet announced: the instalment then books nothing until the event is upserted again with the date. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new CashDividendInstalment(
    instalmentKey: "...",  // required — Identity of the instalment within its election, unique per election. Carried into the generated transaction id, so amending one instalment leaves the others&#39; transactions unchanged.
    dividendRate: 0.0d,  // required — Per-unit amount of this instalment, in the parent election&#39;s dividend currency.
    paymentDate: DateTimeOffset.Now  // optional — The date this instalment pays, on or after the event&#39;s exDate. Omit it while the date is not yet announced: the instalment then books nothing until the event is upserted again with the date.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<CashDividendInstalment>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

