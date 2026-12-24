# Finbourne.Sdk.Lusid.Model.WithholdingTaxClaimCorrections

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **ClaimId** | **string** | Required | The id of the claim: the id of the instrument event that booked its dividends, or the id of the dividend transaction when the dividend is not from an event. The claims of one event that differ in custodian account, currency, pay date or direction have the same id. |
| **LusidInstrumentId** | **string** | Required | The LUSID instrument id of the instrument that paid the dividend. |
| **CustodianAccountId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **Currency** | **string** | Required | The currency of the claim. |
| **PayDate** | **DateTimeOffset** | Required | The datetime at which the claim falls due: the contractual settlement date of its reclaim legs. |
| **ClaimAmount** | **decimal** | Required | The amount of tax to reclaim, in the claim currency: the total of the parts. |
| **Corrections** | [List&lt;WithholdingTaxClaimInstructionCorrection&gt;](WithholdingTaxClaimInstructionCorrection.md) | Required | The changes that later writes made to the receipts, write-offs and confirmations of held cash of the claim, in the order they were entered. One write can give more than one correction. A deleted instruction stays here, with the type Deleted. When the request sets includeYearEnd, a booking that is late for the last year-end of the portfolio&#39;s fund is here too, with the type BookedAfterYearEnd. Empty when the claim has none. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new WithholdingTaxClaimCorrections(
    claimId: "...",  // required — The id of the claim: the id of the instrument event that booked its dividends, or the id of the dividend transaction when the dividend is not from an event. The claims of one event that differ in custodian account, currency, pay date or direction have the same id.
    lusidInstrumentId: "...",  // required — The LUSID instrument id of the instrument that paid the dividend.
    custodianAccountId: new ResourceId(...),  // optional
    currency: "...",  // required — The currency of the claim.
    payDate: DateTimeOffset.Now,  // required — The datetime at which the claim falls due: the contractual settlement date of its reclaim legs.
    claimAmount: 0.0d,  // required — The amount of tax to reclaim, in the claim currency: the total of the parts.
    corrections: new List<WithholdingTaxClaimInstructionCorrection>()  // required — The changes that later writes made to the receipts, write-offs and confirmations of held cash of the claim, in the order they were entered. One write can give more than one correction. A deleted instruction stays here, with the type Deleted. When the request sets includeYearEnd, a booking that is late for the last year-end of the portfolio&#39;s fund is here too, with the type BookedAfterYearEnd. Empty when the claim has none.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<WithholdingTaxClaimCorrections>(json);
```

- [ResourceId](ResourceId.md)
- [WithholdingTaxClaimInstructionCorrection](WithholdingTaxClaimInstructionCorrection.md) — used in `Corrections`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

