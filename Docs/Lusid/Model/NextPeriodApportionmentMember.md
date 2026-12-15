# Finbourne.Sdk.Lusid.Model.NextPeriodApportionmentMember

One share class's factor, with the opening NAV and dealing it comes from where its method splits by them.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **ShareClassShortCode** | **string** | Required | The short code of the share class. |
| **OpeningNav** | **decimal?** | Optional | The share class&#39;s NAV at the valuation point, which opens the next period. Absent where the method does not split by it. |
| **Dealing** | **decimal?** | Optional | The share class&#39;s net dealing booked in the next period when the factors were recalculated: subscriptions, redemptions, switches and distribution reinvestments. Absent where the method does not split by it. |
| **BaseValue** | **decimal?** | Optional | The value the factor is the share class&#39;s part of: for prior NAV plus dealing, the opening NAV plus the dealing. Absent for a method that sets the factor directly. |
| **Factor** | **decimal** | Required | The share class&#39;s part of the next period&#39;s income for withholding tax. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new NextPeriodApportionmentMember(
    shareClassShortCode: "...",  // required — The short code of the share class.
    openingNav: 0.0d,  // optional — The share class&#39;s NAV at the valuation point, which opens the next period. Absent where the method does not split by it.
    dealing: 0.0d,  // optional — The share class&#39;s net dealing booked in the next period when the factors were recalculated: subscriptions, redemptions, switches and distribution reinvestments. Absent where the method does not split by it.
    baseValue: 0.0d,  // optional — The value the factor is the share class&#39;s part of: for prior NAV plus dealing, the opening NAV plus the dealing. Absent for a method that sets the factor directly.
    factor: 0.0d  // required — The share class&#39;s part of the next period&#39;s income for withholding tax.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<NextPeriodApportionmentMember>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

