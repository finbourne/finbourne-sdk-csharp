# Finbourne.Sdk.Lusid.Model.PackTypeContract

The register deltas a transaction type must carry for the partner register to read right.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Type** | **string** | Required | The transaction type the contract is for. |
| **RequiredDeltas** | [List&lt;PackRegisterDelta&gt;](PackRegisterDelta.md) | Required | The register balance deltas the type must carry, counted with repeats. |
| **OptionalDeltas** | [List&lt;PackRegisterDelta&gt;](PackRegisterDelta.md) | Required | The register balance deltas the type may carry, each at most once, in the direction given and from the source given. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PackTypeContract(
    type: "...",  // required — The transaction type the contract is for.
    requiredDeltas: new List<PackRegisterDelta>(),  // required — The register balance deltas the type must carry, counted with repeats.
    optionalDeltas: new List<PackRegisterDelta>()  // required — The register balance deltas the type may carry, each at most once, in the direction given and from the source given.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PackTypeContract>(json);
```

- [PackRegisterDelta](PackRegisterDelta.md) — used in `RequiredDeltas`
- [PackRegisterDelta](PackRegisterDelta.md) — used in `OptionalDeltas`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

