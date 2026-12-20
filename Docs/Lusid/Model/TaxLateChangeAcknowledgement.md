# Finbourne.Sdk.Lusid.Model.TaxLateChangeAcknowledgement

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **ImpactDigest** | **string** | Required | The digest of the late changes that were acknowledged. |
| **AcknowledgedAt** | **DateTimeOffset** | Required | The asAt the late changes were acknowledged at. |
| **UserId** | **string** | Required | The user who acknowledged the late changes. |
| **Reason** | **string** | Optional | The reason given for the acknowledgement. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxLateChangeAcknowledgement(
    impactDigest: "...",  // required — The digest of the late changes that were acknowledged.
    acknowledgedAt: DateTimeOffset.Now,  // required — The asAt the late changes were acknowledged at.
    userId: "...",  // required — The user who acknowledged the late changes.
    reason: "..."  // optional — The reason given for the acknowledgement.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxLateChangeAcknowledgement>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

