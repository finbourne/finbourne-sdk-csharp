# Finbourne.Sdk.Lusid.Model.ChangeCompositePortfolioMembershipRequest

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PortfolioId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **FromDate** | **DateTimeOffset?** | Optional | The effective date from which the constituent is a member of the composite portfolio. Defaults to the constituent&#39;s creation date. A date later than the constituent&#39;s creation date is accepted only when the constituent has every sub-holding key of the composite portfolio. The date must not be earlier than the end of an earlier membership of the same constituent. Must not be supplied together with ToDate. |
| **ToDate** | **DateTimeOffset?** | Optional | The effective date at which the constituent&#39;s open membership of the composite portfolio ends. When supplied, FromDate must not be supplied. The constituent is a member up to but not including this date, which must be later than the date the membership starts and later than the creation date of the composite portfolio. An end is accepted only when the constituent has every sub-holding key of the composite portfolio. When not supplied, the constituent is added. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ChangeCompositePortfolioMembershipRequest(
    portfolioId: new ResourceId(...),  // required
    fromDate: DateTimeOffset.Now,  // optional — The effective date from which the constituent is a member of the composite portfolio. Defaults to the constituent&#39;s creation date. A date later than the constituent&#39;s creation date is accepted only when the constituent has every sub-holding key of the composite portfolio. The date must not be earlier than the end of an earlier membership of the same constituent. Must not be supplied together with ToDate.
    toDate: DateTimeOffset.Now  // optional — The effective date at which the constituent&#39;s open membership of the composite portfolio ends. When supplied, FromDate must not be supplied. The constituent is a member up to but not including this date, which must be later than the date the membership starts and later than the creation date of the composite portfolio. An end is accepted only when the constituent has every sub-holding key of the composite portfolio. When not supplied, the constituent is added.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ChangeCompositePortfolioMembershipRequest>(json);
```


## Related Models

- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

