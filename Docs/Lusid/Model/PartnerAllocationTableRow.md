# Finbourne.Sdk.Lusid.Model.PartnerAllocationTableRow

One row of a partner allocation table: the amount of the period's profit and loss in one allocation bucket that  an investor record takes exactly.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InvestorRecordId** | **string** | Required | The investor record the amount is for. |
| **Bucket** | **string** | Required | The allocation bucket of the fund&#39;s allocation bucket set the amount is in. |
| **Amount** | **decimal** | Required | The amount the investor record takes exactly, in the fund&#39;s currency, signed as the partner&#39;s capital moves. |
| **LineId** | **string** | Optional | The register line the amount is for, where the row names one. |
| **Currency** | **string** | Optional | The currency of the amount, where the row states one. The amount is in the fund&#39;s currency, so a dry run refuses a row that states another. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PartnerAllocationTableRow(
    investorRecordId: "...",  // required — The investor record the amount is for.
    bucket: "...",  // required — The allocation bucket of the fund&#39;s allocation bucket set the amount is in.
    amount: 0.0d,  // required — The amount the investor record takes exactly, in the fund&#39;s currency, signed as the partner&#39;s capital moves.
    lineId: "...",  // optional — The register line the amount is for, where the row names one.
    currency: "..."  // optional — The currency of the amount, where the row states one. The amount is in the fund&#39;s currency, so a dry run refuses a row that states another.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PartnerAllocationTableRow>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

