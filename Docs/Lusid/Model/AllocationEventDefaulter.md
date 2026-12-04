# Finbourne.Sdk.Lusid.Model.AllocationEventDefaulter

One line that defaulted on the call a Default names: what the request asked for and what moved to the defaulted state.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **CommitmentLineId** | **string** | Optional | The commitment line that defaulted. It must have been called on the defaulted call, have something outstanding on it, and not be defaulted on it already. |
| **Amount** | **decimal?** | Optional | The amount the line defaulted on, in the call currency: above zero and at most what the line still owes on the call. Absent means its whole outstanding. |
| **InvestorRecordId** | **string** | Optional | The investor record that holds the line, as the call shared it. |
| **DefaultedAmount** | **decimal?** | Optional | What moved to the defaulted state on the call&#39;s receivables: still owed by the investor, but no longer counted as capital the fund expects. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AllocationEventDefaulter(
    commitmentLineId: "...",  // optional — The commitment line that defaulted. It must have been called on the defaulted call, have something outstanding on it, and not be defaulted on it already.
    amount: 0.0d,  // optional — The amount the line defaulted on, in the call currency: above zero and at most what the line still owes on the call. Absent means its whole outstanding.
    investorRecordId: "...",  // optional — The investor record that holds the line, as the call shared it.
    defaultedAmount: 0.0d  // optional — What moved to the defaulted state on the call&#39;s receivables: still owed by the investor, but no longer counted as capital the fund expects.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AllocationEventDefaulter>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

