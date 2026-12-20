# Finbourne.Sdk.Lusid.Model.WithholdingTaxClaimInstructionPart

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **DividendTransactionId** | **string** | Required | The id of the dividend transaction whose reclaim leg the part is. |
| **SubHoldingKeys** | [Dictionary&lt;string, PerpetualProperty&gt;](PerpetualProperty.md) | Optional | The sub-holding key values of the part. |
| **AppliedAmount** | **decimal** | Required | The amount of the instruction that LUSID applied to the part, in the claim currency. |
| **HeldAmount** | **decimal** | Required | The part of the applied amount that the part of the claim holds beyond its amount, in the claim currency. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new WithholdingTaxClaimInstructionPart(
    dividendTransactionId: "...",  // required — The id of the dividend transaction whose reclaim leg the part is.
    subHoldingKeys: new PerpetualProperty(...),  // optional — The sub-holding key values of the part.
    appliedAmount: 0.0d,  // required — The amount of the instruction that LUSID applied to the part, in the claim currency.
    heldAmount: 0.0d  // required — The part of the applied amount that the part of the claim holds beyond its amount, in the claim currency.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<WithholdingTaxClaimInstructionPart>(json);
```

- [PerpetualProperty](PerpetualProperty.md) — used in `SubHoldingKeys`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

