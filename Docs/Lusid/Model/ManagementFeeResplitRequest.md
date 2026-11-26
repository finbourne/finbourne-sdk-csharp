# Finbourne.Sdk.Lusid.Model.ManagementFeeResplitRequest

The request to re-split a partnership fund's prepaid management fee periods between the fee payable and the  receivable from the manager.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PeriodStart** | **DateTimeOffset?** | Optional | The start of the window to re-split, exclusive: every prepaid period whose window meets it is re-split. Defaults to the fund&#39;s earliest prepaid period. |
| **PeriodEnd** | **DateTimeOffset?** | Optional | The end of the window to re-split, inclusive. Defaults to the latest prepaid period. |
| **DryRun** | **bool** | Optional | When true, nothing is written and the response says which prepaid periods&#39; splits are out of date. Defaults to false. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ManagementFeeResplitRequest(
    periodStart: DateTimeOffset.Now,  // optional — The start of the window to re-split, exclusive: every prepaid period whose window meets it is re-split. Defaults to the fund&#39;s earliest prepaid period.
    periodEnd: DateTimeOffset.Now,  // optional — The end of the window to re-split, inclusive. Defaults to the latest prepaid period.
    dryRun: true  // optional — When true, nothing is written and the response says which prepaid periods&#39; splits are out of date. Defaults to false.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ManagementFeeResplitRequest>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

