# Finbourne.Sdk.Lusid.Model.AllocationEventTransferee

A transferee a Transfer's booking gives a line: the line, and the investment account it is opened under.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InvestorRecordId** | **string** | Optional | The transferee&#39;s investor record, as the leg names it. |
| **FundId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **LineId** | **string** | Optional | The commitment line opened for the transferee. |
| **Line** | **string** | Optional | What happens to the line: Open when a booking would open it, Opened when this booking opened it. |
| **InvestmentAccountScope** | **string** | Optional | The scope of the investment account the line is opened under: the fund&#39;s. |
| **InvestmentAccountIdentifierType** | **string** | Optional | The type of the investment account&#39;s identifier, as a property key. An account a transfer opens is identified by InvestmentAccount/system/TransfereeAccountId. |
| **InvestmentAccountIdentifierValue** | **string** | Optional | The value of the investment account&#39;s identifier. An account a transfer opens has the value &#39;{fundCode}-{investor record LUID}&#39;, so a retry or a concurrent transfer finds the same account. |
| **InvestmentAccount** | **string** | Optional | What happens to the investment account: Existing when the transferee already holds it, Create when a booking would open it, Created when this booking opened it. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AllocationEventTransferee(
    investorRecordId: "...",  // optional — The transferee&#39;s investor record, as the leg names it.
    fundId: new ResourceId(...),  // optional
    lineId: "...",  // optional — The commitment line opened for the transferee.
    line: "...",  // optional — What happens to the line: Open when a booking would open it, Opened when this booking opened it.
    investmentAccountScope: "...",  // optional — The scope of the investment account the line is opened under: the fund&#39;s.
    investmentAccountIdentifierType: "...",  // optional — The type of the investment account&#39;s identifier, as a property key. An account a transfer opens is identified by InvestmentAccount/system/TransfereeAccountId.
    investmentAccountIdentifierValue: "...",  // optional — The value of the investment account&#39;s identifier. An account a transfer opens has the value &#39;{fundCode}-{investor record LUID}&#39;, so a retry or a concurrent transfer finds the same account.
    investmentAccount: "..."  // optional — What happens to the investment account: Existing when the transferee already holds it, Create when a booking would open it, Created when this booking opened it.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AllocationEventTransferee>(json);
```

- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

