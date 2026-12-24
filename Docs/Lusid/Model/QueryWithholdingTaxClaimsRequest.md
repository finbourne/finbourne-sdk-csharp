# Finbourne.Sdk.Lusid.Model.QueryWithholdingTaxClaimsRequest

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **PortfolioEntityIds** | [List&lt;PortfolioEntityId&gt;](PortfolioEntityId.md) | Required | The portfolios and portfolio groups to list claims for. The request is refused if the caller may not read one of them, or one of their sub-holding keys. |
| **TradeDateFrom** | [DateTimeOrCutLabel](DateTimeOrCutLabel.md) | Optional | The earliest dividend trade date to list closed claims for, as a datetime or cut label. A claim that still owes money or holds cash at the effective datetime is listed even when its trade date is earlier. Defaults to the claims of every dividend up to tradeDateTo. |
| **TradeDateTo** | [DateTimeOrCutLabel](DateTimeOrCutLabel.md) | Optional | The latest dividend trade date to list claims for, as a datetime or cut label. Defaults to the effective datetime, and a later date also lists up to the effective datetime. A claim is listed by the earliest trade date of its dividends, so a listed claim also shows its dividends that trade after this date. |
| **EffectiveAt** | [DateTimeOrCutLabel](DateTimeOrCutLabel.md) | Optional | The effective datetime or cut label of the list. Each claim shows what was received and written off up to this datetime, and its age at this datetime. Defaults to the current LUSID system datetime. |
| **IncludeYearEnd** | **bool** | Optional | Whether each claim gets its yearEnd block: the claim as the last year-end of the portfolio&#39;s fund reported it. The block makes the list read each portfolio that has a fund year-end two more times, so ask for it only when it is shown. Defaults to false. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new QueryWithholdingTaxClaimsRequest(
    portfolioEntityIds: new List<PortfolioEntityId>(),  // required — The portfolios and portfolio groups to list claims for. The request is refused if the caller may not read one of them, or one of their sub-holding keys.
    tradeDateFrom: new DateTimeOrCutLabel(...),  // optional — The earliest dividend trade date to list closed claims for, as a datetime or cut label. A claim that still owes money or holds cash at the effective datetime is listed even when its trade date is earlier. Defaults to the claims of every dividend up to tradeDateTo.
    tradeDateTo: new DateTimeOrCutLabel(...),  // optional — The latest dividend trade date to list claims for, as a datetime or cut label. Defaults to the effective datetime, and a later date also lists up to the effective datetime. A claim is listed by the earliest trade date of its dividends, so a listed claim also shows its dividends that trade after this date.
    effectiveAt: new DateTimeOrCutLabel(...),  // optional — The effective datetime or cut label of the list. Each claim shows what was received and written off up to this datetime, and its age at this datetime. Defaults to the current LUSID system datetime.
    includeYearEnd: true  // optional — Whether each claim gets its yearEnd block: the claim as the last year-end of the portfolio&#39;s fund reported it. The block makes the list read each portfolio that has a fund year-end two more times, so ask for it only when it is shown. Defaults to false.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<QueryWithholdingTaxClaimsRequest>(json);
```


## Related Models

- [PortfolioEntityId](PortfolioEntityId.md) — used in `PortfolioEntityIds`
- [DateTimeOrCutLabel](DateTimeOrCutLabel.md) — used in `TradeDateFrom`
- [DateTimeOrCutLabel](DateTimeOrCutLabel.md) — used in `TradeDateTo`
- [DateTimeOrCutLabel](DateTimeOrCutLabel.md) — used in `EffectiveAt`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

