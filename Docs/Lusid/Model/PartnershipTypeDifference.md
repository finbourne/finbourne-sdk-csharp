# Finbourne.Sdk.Lusid.Model.PartnershipTypeDifference

A transaction type a fund's portfolios resolve whose register deltas are not its contract, whose sides its scope does not define, or whose line legs lack the option that books them into the registry.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Source** | **string** | Required | The source the transaction type is defined in. |
| **Type** | **string** | Required | The transaction type. |
| **Scope** | **string** | Required | The transaction type scope the fund&#39;s portfolio resolves the type in. |
| **Expected** | [List&lt;PackRegisterDelta&gt;](PackRegisterDelta.md) | Required | The register balance deltas the pack&#39;s contract expects of the type. |
| **Actual** | [List&lt;RegisterDeltaMovement&gt;](RegisterDeltaMovement.md) | Required | The register balance deltas the type&#39;s movements carry, each named by its movement. |
| **MissingSides** | **List&lt;string&gt;** | Required | The sides the type&#39;s movements book through that the fund&#39;s transaction type scope does not define, so the type cannot be booked there; empty when every side is defined. |
| **MissingOptions** | [List&lt;MissingMovementOption&gt;](MissingMovementOption.md) | Required | The movement options the type&#39;s line legs must carry to book the register and do not, each named by its movement. A leg that moves a register balance, or books the line&#39;s units and cost, without the &#39;Registry&#39; option books into the portfolio&#39;s holdings, where the register never looks; empty when every line leg carries it. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PartnershipTypeDifference(
    source: "...",  // required — The source the transaction type is defined in.
    type: "...",  // required — The transaction type.
    scope: "...",  // required — The transaction type scope the fund&#39;s portfolio resolves the type in.
    expected: new List<PackRegisterDelta>(),  // required — The register balance deltas the pack&#39;s contract expects of the type.
    actual: new List<RegisterDeltaMovement>(),  // required — The register balance deltas the type&#39;s movements carry, each named by its movement.
    missingSides: ,  // required — The sides the type&#39;s movements book through that the fund&#39;s transaction type scope does not define, so the type cannot be booked there; empty when every side is defined.
    missingOptions: new List<MissingMovementOption>()  // required — The movement options the type&#39;s line legs must carry to book the register and do not, each named by its movement. A leg that moves a register balance, or books the line&#39;s units and cost, without the &#39;Registry&#39; option books into the portfolio&#39;s holdings, where the register never looks; empty when every line leg carries it.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PartnershipTypeDifference>(json);
```

- [PackRegisterDelta](PackRegisterDelta.md) — used in `Expected`
- [RegisterDeltaMovement](RegisterDeltaMovement.md) — used in `Actual`
- [MissingMovementOption](MissingMovementOption.md) — used in `MissingOptions`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

