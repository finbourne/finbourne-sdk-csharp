# Finbourne.Sdk.Lusid.Model.AllocationEventNoticePartnerLine

One register line a notice's partner was allocated on: the line, the fund whose register holds it, the line's  commitment at the event date and the partner's share landing on it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **CommitmentLineId** | **string** | Required | The identifier of the register line. |
| **FundId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **Commitment** | **decimal** | Required | The line&#39;s committed capital at the event date. |
| **Amount** | **decimal** | Required | The partner&#39;s share of the event landing on the line, signed as the net amount due is. On a transfer, the committed capital moving on the line. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AllocationEventNoticePartnerLine(
    commitmentLineId: "...",  // required — The identifier of the register line.
    fundId: new ResourceId(...),  // required
    commitment: 0.0d,  // required — The line&#39;s committed capital at the event date.
    amount: 0.0d  // required — The partner&#39;s share of the event landing on the line, signed as the net amount due is. On a transfer, the committed capital moving on the line.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AllocationEventNoticePartnerLine>(json);
```

- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

