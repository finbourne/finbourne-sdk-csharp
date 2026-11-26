# Finbourne.Sdk.Lusid.Model.PartnershipTypeCheckResult

The outcome of checking a fund's transaction types against the type contract of its partnership configuration  pack: the pack checked against and every type whose register balance deltas are not its contract.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Pack** | [PartnershipConfigPack](PartnershipConfigPack.md) | Required | *No description available.* |
| **Status** | **string** | Required | The outcome of the check. Available values: Ok, Differences. |
| **Differences** | [List&lt;PartnershipTypeDifference&gt;](PartnershipTypeDifference.md) | Required | The transaction types whose register balance deltas are not their contract in the pack, whose movements book through a side the fund&#39;s transaction type scope does not define, or whose line legs lack the &#39;Registry&#39; movement option that books them into the registry; empty when the status is Ok. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PartnershipTypeCheckResult(
    pack: new PartnershipConfigPack(...),  // required
    status: "...",  // required — The outcome of the check. Available values: Ok, Differences.
    differences: new List<PartnershipTypeDifference>()  // required — The transaction types whose register balance deltas are not their contract in the pack, whose movements book through a side the fund&#39;s transaction type scope does not define, or whose line legs lack the &#39;Registry&#39; movement option that books them into the registry; empty when the status is Ok.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PartnershipTypeCheckResult>(json);
```


## Related Models

- [PartnershipConfigPack](PartnershipConfigPack.md)
- [PartnershipTypeDifference](PartnershipTypeDifference.md) — used in `Differences`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

