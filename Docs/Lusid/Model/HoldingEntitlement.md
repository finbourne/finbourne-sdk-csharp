# Finbourne.Sdk.Lusid.Model.HoldingEntitlement

What one holding receives under a corporate action, in the client's own figures.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **HoldingEntitlementId** | **string** | Optional | The unique identifier of the entitlement within the portfolio. It is included in the identifiers of the transactions the entitlement produces and must not contain &#39;-&#39; |
| **PortfolioId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **HoldingId** | **long** | Optional | The id of the holding the entitlement is for, as the holdings endpoints report it |
| **InstrumentScope** | **string** | Optional | The scope of the holding&#39;s instrument |
| **InstrumentId** | **string** | Optional | The LUSID instrument identifier of the holding&#39;s instrument |
| **ExDate** | **DateTimeOffset** | Optional | The date the entitlement is booked at. Must be in UTC |
| **PaymentDate** | **DateTimeOffset** | Optional | The date the entitlement&#39;s transactions settle. Must be in UTC and not before the ex date |
| **AnnouncementDate** | **DateTimeOffset?** | Optional | The date the corporate action was announced. Optional; must be in UTC and not after the ex date |
| **RecordDate** | **DateTimeOffset?** | Optional | The date on which holders are recorded as entitled. Optional; must be in UTC and not after the payment date |
| **Description** | **string** | Optional | A description of the entitlement |
| **ParentUnitsRetained** | **decimal?** | Optional | The units of the parent holding that the holder keeps. The remainder of the holding leaves the parent. Cannot be given with ParentUnitsDelivered |
| **ParentUnitsDelivered** | **decimal?** | Optional | The units of the parent holding that leave it. The alternative to ParentUnitsRetained. Where neither is given, no units leave the parent |
| **ParentCostAdjustment** | **decimal?** | Optional | A signed adjustment to the parent holding&#39;s cost, apportioned across its tax lots. Used where cost moves with no child position and no cash |
| **ParentLotSelection** | **string** | Optional | How the parent&#39;s units leave its tax lots when they are realised. ProRata takes units from every lot in proportion to its units. PortfolioSalesRule takes them by the portfolio&#39;s accounting method. A departure at book value is always pro rata. Where PortfolioSalesRule is given with a leg that realises at an amount and a relief of the parent&#39;s cost, through a carried cost fraction or a parent cost adjustment, no transactions are booked for a holding whose lots carry their cost at different rates to the portfolio currency. The default is ProRata |
| **ChildLotTreatment** | **string** | Optional | The tax lots of a position that carries the parent&#39;s cost, from a CarryCost or ReceiveAndSell leg. RetainLots gives one lot for each parent lot, with that lot&#39;s purchase date. NewLot gives one lot with the ex date as its purchase date. The default is RetainLots. A ParentLotSelection of PortfolioSalesRule requires NewLot |
| **CapitalAdjustmentSpread** | **string** | Optional | How a return of capital and income reclassified as capital are spread across the parent&#39;s tax lots. ByCost spreads by each lot&#39;s cost, and ByUnits by each lot&#39;s units. The default is ByCost |
| **TransactionProperties** | [Dictionary&lt;string, PerpetualProperty&gt;](PerpetualProperty.md) | Optional | The transaction properties to set on every transaction the entitlement books, at most 100. Each must be in the Transaction domain. A value given here replaces the value the transaction template gives for the same property, and a leg&#39;s value replaces it on the transactions of that leg. A property that is a sub-holding key of the portfolio cannot be given |
| **Legs** | [List&lt;EntitlementLeg&gt;](EntitlementLeg.md) | Optional | The child positions and cash movements the corporate action produces for this holding, at most 100. May be empty where the entitlement only adjusts the parent&#39;s cost |
| **VarVersion** | [ModelVersion](ModelVersion.md) | Optional | *No description available.* |
| **Href** | **string** | Optional | The uri for this version of this entitlement |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new HoldingEntitlement(
    holdingEntitlementId: "...",  // optional — The unique identifier of the entitlement within the portfolio. It is included in the identifiers of the transactions the entitlement produces and must not contain &#39;-&#39;
    portfolioId: new ResourceId(...),  // optional
    holdingId: 0L,  // optional — The id of the holding the entitlement is for, as the holdings endpoints report it
    instrumentScope: "...",  // optional — The scope of the holding&#39;s instrument
    instrumentId: "...",  // optional — The LUSID instrument identifier of the holding&#39;s instrument
    exDate: DateTimeOffset.Now,  // optional — The date the entitlement is booked at. Must be in UTC
    paymentDate: DateTimeOffset.Now,  // optional — The date the entitlement&#39;s transactions settle. Must be in UTC and not before the ex date
    announcementDate: DateTimeOffset.Now,  // optional — The date the corporate action was announced. Optional; must be in UTC and not after the ex date
    recordDate: DateTimeOffset.Now,  // optional — The date on which holders are recorded as entitled. Optional; must be in UTC and not after the payment date
    description: "...",  // optional — A description of the entitlement
    parentUnitsRetained: 0.0d,  // optional — The units of the parent holding that the holder keeps. The remainder of the holding leaves the parent. Cannot be given with ParentUnitsDelivered
    parentUnitsDelivered: 0.0d,  // optional — The units of the parent holding that leave it. The alternative to ParentUnitsRetained. Where neither is given, no units leave the parent
    parentCostAdjustment: 0.0d,  // optional — A signed adjustment to the parent holding&#39;s cost, apportioned across its tax lots. Used where cost moves with no child position and no cash
    parentLotSelection: "...",  // optional — How the parent&#39;s units leave its tax lots when they are realised. ProRata takes units from every lot in proportion to its units. PortfolioSalesRule takes them by the portfolio&#39;s accounting method. A departure at book value is always pro rata. Where PortfolioSalesRule is given with a leg that realises at an amount and a relief of the parent&#39;s cost, through a carried cost fraction or a parent cost adjustment, no transactions are booked for a holding whose lots carry their cost at different rates to the portfolio currency. The default is ProRata
    childLotTreatment: "...",  // optional — The tax lots of a position that carries the parent&#39;s cost, from a CarryCost or ReceiveAndSell leg. RetainLots gives one lot for each parent lot, with that lot&#39;s purchase date. NewLot gives one lot with the ex date as its purchase date. The default is RetainLots. A ParentLotSelection of PortfolioSalesRule requires NewLot
    capitalAdjustmentSpread: "...",  // optional — How a return of capital and income reclassified as capital are spread across the parent&#39;s tax lots. ByCost spreads by each lot&#39;s cost, and ByUnits by each lot&#39;s units. The default is ByCost
    transactionProperties: new PerpetualProperty(...),  // optional — The transaction properties to set on every transaction the entitlement books, at most 100. Each must be in the Transaction domain. A value given here replaces the value the transaction template gives for the same property, and a leg&#39;s value replaces it on the transactions of that leg. A property that is a sub-holding key of the portfolio cannot be given
    legs: new List<EntitlementLeg>(),  // optional — The child positions and cash movements the corporate action produces for this holding, at most 100. May be empty where the entitlement only adjusts the parent&#39;s cost
    varVersion: new ModelVersion(...),  // optional
    href: "...",  // optional — The uri for this version of this entitlement
    links: new List<Link>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<HoldingEntitlement>(json);
```

- [ResourceId](ResourceId.md)
- [PerpetualProperty](PerpetualProperty.md) — used in `TransactionProperties`
- [EntitlementLeg](EntitlementLeg.md) — used in `Legs`
- [ModelVersion](ModelVersion.md)
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

