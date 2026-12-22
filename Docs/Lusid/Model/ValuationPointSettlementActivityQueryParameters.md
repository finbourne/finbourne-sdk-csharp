# Finbourne.Sdk.Lusid.Model.ValuationPointSettlementActivityQueryParameters

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Start** | [DateOrDiaryEntry](DateOrDiaryEntry.md) | Optional | *No description available.* |
| **End** | [DateOrDiaryEntry](DateOrDiaryEntry.md) | Required | *No description available.* |
| **Variant** | **string** | Optional | The variant of the end valuation point, which can only be given when it is an Estimate. |
| **Filter** | **string** | Optional | Expression to filter the results. Every field returned can be filtered on, as can every property asked for, for example \&quot;settlementActivity.activityBasis eq &#39;Instruction&#39;\&quot;. |
| **TransactionPropertyKeys** | **List&lt;string&gt;** | Optional | Property keys from the &#39;Transaction&#39; domain to decorate onto each row&#39;s transaction. |
| **SettlementInstructionPropertyKeys** | **List&lt;string&gt;** | Optional | Property keys from the &#39;SettlementInstruction&#39; domain to decorate onto each row&#39;s settlement instruction. |
| **CustodianAccountPropertyKeys** | **List&lt;string&gt;** | Optional | Property keys from the &#39;CustodianAccount&#39; domain to decorate onto each row&#39;s custodian account. |
| **InstrumentPropertyKeys** | **List&lt;string&gt;** | Optional | Property keys from the &#39;Instrument&#39; domain to decorate onto each row, for the instrument it settles. |
| **PortfolioPropertyKeys** | **List&lt;string&gt;** | Optional | Property keys from the &#39;Portfolio&#39; domain to decorate onto each row, for its portfolio. |
| **Limit** | **int?** | Optional | When paginating, limit the number of returned results to this many. Defaults to 100 if not specified. |
| **Page** | **string** | Optional | The pagination token to use to continue listing settlement activity from a previous call. The other fields must be as they were in that call. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ValuationPointSettlementActivityQueryParameters(
    start: new DateOrDiaryEntry(...),  // optional
    end: new DateOrDiaryEntry(...),  // required
    variant: "...",  // optional — The variant of the end valuation point, which can only be given when it is an Estimate.
    filter: "...",  // optional — Expression to filter the results. Every field returned can be filtered on, as can every property asked for, for example \&quot;settlementActivity.activityBasis eq &#39;Instruction&#39;\&quot;.
    transactionPropertyKeys: ,  // optional — Property keys from the &#39;Transaction&#39; domain to decorate onto each row&#39;s transaction.
    settlementInstructionPropertyKeys: ,  // optional — Property keys from the &#39;SettlementInstruction&#39; domain to decorate onto each row&#39;s settlement instruction.
    custodianAccountPropertyKeys: ,  // optional — Property keys from the &#39;CustodianAccount&#39; domain to decorate onto each row&#39;s custodian account.
    instrumentPropertyKeys: ,  // optional — Property keys from the &#39;Instrument&#39; domain to decorate onto each row, for the instrument it settles.
    portfolioPropertyKeys: ,  // optional — Property keys from the &#39;Portfolio&#39; domain to decorate onto each row, for its portfolio.
    limit: 0,  // optional — When paginating, limit the number of returned results to this many. Defaults to 100 if not specified.
    page: "..."  // optional — The pagination token to use to continue listing settlement activity from a previous call. The other fields must be as they were in that call.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ValuationPointSettlementActivityQueryParameters>(json);
```


## Related Models

- [DateOrDiaryEntry](DateOrDiaryEntry.md)
- [DateOrDiaryEntry](DateOrDiaryEntry.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

