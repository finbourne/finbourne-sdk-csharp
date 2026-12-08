# Finbourne.Sdk.Lusid.Model.GetCustodianAccountsByPortfolioIdsResponse

The response from getting Custodian Accounts by portfolio id.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Values** | **Dictionary&lt;string, List&lt;CustodianAccount&gt;&gt;** | Optional | The Custodian Accounts of each requested portfolio that has at least one, keyed by the portfolio&#39;s {scope}/{code}. |
| **Failed** | [Dictionary&lt;string, ErrorDetail&gt;](ErrorDetail.md) | Optional | The requested portfolios for which no Custodian Accounts are returned, keyed by the portfolio&#39;s {scope}/{code}, along with the nature of the failure. |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new GetCustodianAccountsByPortfolioIdsResponse(
    values: ,  // optional — The Custodian Accounts of each requested portfolio that has at least one, keyed by the portfolio&#39;s {scope}/{code}.
    failed: new ErrorDetail(...),  // optional — The requested portfolios for which no Custodian Accounts are returned, keyed by the portfolio&#39;s {scope}/{code}, along with the nature of the failure.
    links: new List<Link>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<GetCustodianAccountsByPortfolioIdsResponse>(json);
```

- [ErrorDetail](ErrorDetail.md) — used in `Failed`
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

