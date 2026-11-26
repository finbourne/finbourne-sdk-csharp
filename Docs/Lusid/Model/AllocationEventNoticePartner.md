# Finbourne.Sdk.Lusid.Model.AllocationEventNoticePartner

The partner a notice is addressed to.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InvestorRecordId** | **string** | Required | The investor record identifier of the partner. |
| **DisplayName** | **string** | Optional | The display name of the partner. |
| **Commitment** | **decimal** | Required | The partner&#39;s committed capital on the fund the event allocates over at the event date, summed over the lines the event allocates to there; for a partner looked through to, its line on the feeder. Never the partner&#39;s total across funds. |
| **Lines** | [List&lt;AllocationEventNoticePartnerLine&gt;](AllocationEventNoticePartnerLine.md) | Optional | The register lines the partner was allocated on, one per line, each with the fund whose register holds it, its commitment at the event date and the partner&#39;s share landing on it. The shares sum to the net amount due before tax withheld. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AllocationEventNoticePartner(
    investorRecordId: "...",  // required — The investor record identifier of the partner.
    displayName: "...",  // optional — The display name of the partner.
    commitment: 0.0d,  // required — The partner&#39;s committed capital on the fund the event allocates over at the event date, summed over the lines the event allocates to there; for a partner looked through to, its line on the feeder. Never the partner&#39;s total across funds.
    lines: new List<AllocationEventNoticePartnerLine>()  // optional — The register lines the partner was allocated on, one per line, each with the fund whose register holds it, its commitment at the event date and the partner&#39;s share landing on it. The shares sum to the net amount due before tax withheld.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AllocationEventNoticePartner>(json);
```

- [AllocationEventNoticePartnerLine](AllocationEventNoticePartnerLine.md) — used in `Lines`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

