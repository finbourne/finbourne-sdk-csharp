# Finbourne.Sdk.Lusid.Model.AllocationEventDealReset

What an Equalisation event moved of one commitment line's paid-in in one deal, or at fund level, so that after the close the line holds its paid-in share there.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InvestorRecordId** | **string** | Optional | The investor record that holds the line. |
| **CommitmentLineId** | **string** | Optional | The commitment line whose paid-in moved. |
| **OriginMemberShortCode** | **string** | Optional | The deal the paid-in moved in. Absent means fund level: paid-in that no call named a deal for. |
| **Amount** | **decimal** | Optional | What the line gained in the deal or at fund level, in the event currency; negative where it gave up. |
| **UnroundedShare** | **decimal** | Optional | What the line holds in the deal or at fund level after the close, before rounding to the currency&#39;s minor unit. Later events that weight on paid-in for a deal use this figure. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AllocationEventDealReset(
    investorRecordId: "...",  // optional — The investor record that holds the line.
    commitmentLineId: "...",  // optional — The commitment line whose paid-in moved.
    originMemberShortCode: "...",  // optional — The deal the paid-in moved in. Absent means fund level: paid-in that no call named a deal for.
    amount: 0.0d,  // optional — What the line gained in the deal or at fund level, in the event currency; negative where it gave up.
    unroundedShare: 0.0d  // optional — What the line holds in the deal or at fund level after the close, before rounding to the currency&#39;s minor unit. Later events that weight on paid-in for a deal use this figure.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AllocationEventDealReset>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

