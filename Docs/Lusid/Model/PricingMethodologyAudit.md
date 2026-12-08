# Finbourne.Sdk.Lusid.Model.PricingMethodologyAudit

The working behind a share class's dealing price: the net cashflow it was decided on, the spread applied and  what the methodology alone proposed, with how any Market swing triggers were evaluated.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **NetCashflow** | **decimal** | Required | The fund&#39;s net dealing cashflow for the valuation point, in the fund currency. An inflow is positive and an outflow negative. |
| **NetCashflowPctOfNav** | **decimal?** | Optional | The net cashflow as a percentage of the previous valuation point&#39;s NAV. Absent when there is no previous NAV to measure it against. |
| **SpreadsApplied** | [SwingSpreadApplied](SwingSpreadApplied.md) | Optional | *No description available.* |
| **EngineProposal** | [PricingMethodologyEngineProposal](PricingMethodologyEngineProposal.md) | Required | *No description available.* |
| **Override** | [PricingMethodologyOverride](PricingMethodologyOverride.md) | Optional | *No description available.* |
| **InflowTrigger** | [SwingTriggerEvaluation](SwingTriggerEvaluation.md) | Optional | *No description available.* |
| **OutflowTrigger** | [SwingTriggerEvaluation](SwingTriggerEvaluation.md) | Optional | *No description available.* |
| **DealingFlows** | [DealingFlowSummary](DealingFlowSummary.md) | Optional | *No description available.* |
| **EstimateValuation** | [EstimateValuation](EstimateValuation.md) | Optional | *No description available.* |
| **ApprovalStatus** | **string** | Optional | Where a manually approved swing decision stands. Pending until a manager approves or overrides the engine&#39;s proposal, or when the proposal has changed since the decision was taken; Approved when the decision equals the proposal; Overridden when it differs. Under an Instructed swing policy, Pending until an instruction is recorded and Instructed once it is. Absent when the swing policy approves automatically. |
| **DealingLinesNotValued** | [List&lt;DealingLineNotValued&gt;](DealingLineNotValued.md) | Optional | The dealing lines read for the swing decision that could not be valued into the share class currency: an amount in a currency that is neither the fund&#39;s nor any share class&#39;s, or a weight-only line. While any are present and no pricingMethodologyOverride has been submitted, no swing decision is taken, the dealing price is absent and the valuation point cannot be finalised; under an override the override&#39;s price stands and the lines remain listed here. Under an Instructed swing policy the lines are listed for information and withhold nothing, as no decision is taken from the net cashflow they are missing from. Absent when every line was valued or the methodology does not swing. |
| **Completeness** | [DealingBookCompleteness](DealingBookCompleteness.md) | Optional | *No description available.* |
| **DilutionOfNav** | [DilutionOfNavMeasurement](DilutionOfNavMeasurement.md) | Optional | *No description available.* |
| **DecisionBasis** | **string** | Optional | Instructed when the fund&#39;s swing policy is instructed, so the engine made no proposal and the dealing price moves only on a manager&#39;s instruction. Absent when the engine decides by the fund&#39;s rules. |
| **SideHoldingsNotPriced** | [List&lt;SideHoldingNotPriced&gt;](SideHoldingNotPriced.md) | Optional | The holdings the bid or offer side could not price, for each side the NAV type&#39;s recipe has its own market rules for. One unpriced holding leaves that side&#39;s price absent for every share class, so each entry names the holding, its units, the side, the recipe rules it was looked for in and the market data that was missing. A short position, which leaves both sides unpublished, is listed too. Absent when every holding was priced on both sides. |
| **SideHoldingsReadAtMid** | [List&lt;SideHoldingReadAtMid&gt;](SideHoldingReadAtMid.md) | Optional | The holdings whose own price the bid or offer side read at mid or derived from mid, for each side the NAV type&#39;s recipe has its own market rules for: the side&#39;s missing price policy took the mid price, a rule in the side&#39;s market rules itself reads the mid field, or a Spread rule derived the price from mid. Curves, volatility surfaces and yield quotes read at mid are listed in sideMarketDataReadAtMid, not here. Absent when no holding&#39;s price on a side was the mid price or derived from it. |
| **SideMarketDataReadAtMid** | [List&lt;SideMarketDataReadAtMid&gt;](SideMarketDataReadAtMid.md) | Optional | The curves, volatility surfaces and yield or rate quotes the bid or offer side read at their mid values, for each side the NAV type&#39;s recipe has its own market rules for. Each is listed once for the side, with how many holdings depend on it, however many those are. A holding that depends on one is valued on that side with mid market data behind its price, so its value there is not wholly a side value. Absent when neither side read any at mid. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PricingMethodologyAudit(
    netCashflow: 0.0d,  // required — The fund&#39;s net dealing cashflow for the valuation point, in the fund currency. An inflow is positive and an outflow negative.
    netCashflowPctOfNav: 0.0d,  // optional — The net cashflow as a percentage of the previous valuation point&#39;s NAV. Absent when there is no previous NAV to measure it against.
    spreadsApplied: new SwingSpreadApplied(...),  // optional
    engineProposal: new PricingMethodologyEngineProposal(...),  // required
    varOverride: new PricingMethodologyOverride(...),  // optional
    inflowTrigger: new SwingTriggerEvaluation(...),  // optional
    outflowTrigger: new SwingTriggerEvaluation(...),  // optional
    dealingFlows: new DealingFlowSummary(...),  // optional
    estimateValuation: new EstimateValuation(...),  // optional
    approvalStatus: "...",  // optional — Where a manually approved swing decision stands. Pending until a manager approves or overrides the engine&#39;s proposal, or when the proposal has changed since the decision was taken; Approved when the decision equals the proposal; Overridden when it differs. Under an Instructed swing policy, Pending until an instruction is recorded and Instructed once it is. Absent when the swing policy approves automatically.
    dealingLinesNotValued: new List<DealingLineNotValued>(),  // optional — The dealing lines read for the swing decision that could not be valued into the share class currency: an amount in a currency that is neither the fund&#39;s nor any share class&#39;s, or a weight-only line. While any are present and no pricingMethodologyOverride has been submitted, no swing decision is taken, the dealing price is absent and the valuation point cannot be finalised; under an override the override&#39;s price stands and the lines remain listed here. Under an Instructed swing policy the lines are listed for information and withhold nothing, as no decision is taken from the net cashflow they are missing from. Absent when every line was valued or the methodology does not swing.
    completeness: new DealingBookCompleteness(...),  // optional
    dilutionOfNav: new DilutionOfNavMeasurement(...),  // optional
    decisionBasis: "...",  // optional — Instructed when the fund&#39;s swing policy is instructed, so the engine made no proposal and the dealing price moves only on a manager&#39;s instruction. Absent when the engine decides by the fund&#39;s rules.
    sideHoldingsNotPriced: new List<SideHoldingNotPriced>(),  // optional — The holdings the bid or offer side could not price, for each side the NAV type&#39;s recipe has its own market rules for. One unpriced holding leaves that side&#39;s price absent for every share class, so each entry names the holding, its units, the side, the recipe rules it was looked for in and the market data that was missing. A short position, which leaves both sides unpublished, is listed too. Absent when every holding was priced on both sides.
    sideHoldingsReadAtMid: new List<SideHoldingReadAtMid>(),  // optional — The holdings whose own price the bid or offer side read at mid or derived from mid, for each side the NAV type&#39;s recipe has its own market rules for: the side&#39;s missing price policy took the mid price, a rule in the side&#39;s market rules itself reads the mid field, or a Spread rule derived the price from mid. Curves, volatility surfaces and yield quotes read at mid are listed in sideMarketDataReadAtMid, not here. Absent when no holding&#39;s price on a side was the mid price or derived from it.
    sideMarketDataReadAtMid: new List<SideMarketDataReadAtMid>()  // optional — The curves, volatility surfaces and yield or rate quotes the bid or offer side read at their mid values, for each side the NAV type&#39;s recipe has its own market rules for. Each is listed once for the side, with how many holdings depend on it, however many those are. A holding that depends on one is valued on that side with mid market data behind its price, so its value there is not wholly a side value. Absent when neither side read any at mid.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PricingMethodologyAudit>(json);
```

- [SwingSpreadApplied](SwingSpreadApplied.md)
- [PricingMethodologyEngineProposal](PricingMethodologyEngineProposal.md)
- [PricingMethodologyOverride](PricingMethodologyOverride.md)
- [SwingTriggerEvaluation](SwingTriggerEvaluation.md)
- [SwingTriggerEvaluation](SwingTriggerEvaluation.md)
- [DealingFlowSummary](DealingFlowSummary.md)
- [EstimateValuation](EstimateValuation.md)
- [DealingLineNotValued](DealingLineNotValued.md) — used in `DealingLinesNotValued`
- [DealingBookCompleteness](DealingBookCompleteness.md)
- [DilutionOfNavMeasurement](DilutionOfNavMeasurement.md)
- [SideHoldingNotPriced](SideHoldingNotPriced.md) — used in `SideHoldingsNotPriced`
- [SideHoldingReadAtMid](SideHoldingReadAtMid.md) — used in `SideHoldingsReadAtMid`
- [SideMarketDataReadAtMid](SideMarketDataReadAtMid.md) — used in `SideMarketDataReadAtMid`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

