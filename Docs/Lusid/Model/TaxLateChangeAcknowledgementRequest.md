# Finbourne.Sdk.Lusid.Model.TaxLateChangeAcknowledgementRequest

A request to acknowledge the late changes to a tax period: the period, the digest of the impact that was read and  the reason the changes are accepted.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **TaxPeriod** | **string** | Required | The tax period whose late changes are acknowledged: a calendar year as four digits. |
| **ImpactDigest** | **string** | Required | The impactDigest of the impact that was read with GetTaxLateChangeImpact. The request is refused when it is not the digest of the late changes as they stand now. |
| **Reason** | **string** | Required | The reason the late changes are accepted. It is kept on the acknowledgement. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxLateChangeAcknowledgementRequest(
    taxPeriod: "...",  // required — The tax period whose late changes are acknowledged: a calendar year as four digits.
    impactDigest: "...",  // required — The impactDigest of the impact that was read with GetTaxLateChangeImpact. The request is refused when it is not the digest of the late changes as they stand now.
    reason: "..."  // required — The reason the late changes are accepted. It is kept on the acknowledgement.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxLateChangeAcknowledgementRequest>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

