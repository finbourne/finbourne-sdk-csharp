# Finbourne.Sdk.Lusid.Model.AllocationEventNoticeCumulative

Cumulative balances to date for a partner on a notice.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Contributions** | **decimal** | Required | Cumulative contributions after the event. |
| **Distributions** | **decimal** | Required | Cumulative distributions after the event, tax withheld on the partner&#39;s behalf included, as the capital account&#39;s distributions row counts them. |
| **Recallable** | **decimal** | Required | Cumulative recallable distributions after the event. |
| **TaxWithheld** | **decimal** | Required | Tax withheld from the partner&#39;s distributions to date and paid to the tax authority on its behalf: counted in the cumulative distributions, so the cash the partner actually received is distributions less this. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AllocationEventNoticeCumulative(
    contributions: 0.0d,  // required — Cumulative contributions after the event.
    distributions: 0.0d,  // required — Cumulative distributions after the event, tax withheld on the partner&#39;s behalf included, as the capital account&#39;s distributions row counts them.
    recallable: 0.0d,  // required — Cumulative recallable distributions after the event.
    taxWithheld: 0.0d  // required — Tax withheld from the partner&#39;s distributions to date and paid to the tax authority on its behalf: counted in the cumulative distributions, so the cash the partner actually received is distributions less this.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AllocationEventNoticeCumulative>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

