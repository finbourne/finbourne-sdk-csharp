# Finbourne.Sdk.Horizon.Model.TransactionResponse

Response containing details of a single transaction for a run. A transaction built twice in one batch appears once per build. FailureStage says whether a failed transaction failed while being built (Build) or while its file was being delivered (Delivery).
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **TransactionId** | **string** | Required | *No description available.* |
| **PublicationStatus** | **string** | Required | The outcome the screens show for this row: Sent, Skipped or Failed, or the element status for an element not yet built. |
| **PortfolioScope** | **string** | Optional | *No description available.* |
| **PortfolioCode** | **string** | Optional | *No description available.* |
| **InstrumentId** | **string** | Optional | *No description available.* |
| **InstrumentType** | **string** | Optional | *No description available.* |
| **InstrumentName** | **string** | Optional | *No description available.* |
| **TradeDate** | **DateTimeOffset?** | Optional | Trade date and time of the transaction, in UTC; for an instrument event, that of the transaction it belongs to. A generated term deposit leg (interest or principal) is a transaction of its own and carries the leg&#39;s own date, which for the principal leg is the maturity day. Null when the run read no transaction or the element was not built. Rows recorded before this release hold midnight UTC of the day the run then stored. |
| **SettlementDate** | **DateTimeOffset?** | Optional | Settlement date and time of the transaction, in UTC; null when it has none, the run read no transaction or the element was not built. Rows recorded before this release hold midnight UTC of the day stored. |
| **Status** | **string** | Required | The batch element&#39;s processing state as the worker left it, not the outcome; read PublicationStatus for that. |
| **SkipReason** | **string** | Optional | *No description available.* |
| **FailureReason** | **string** | Optional | *No description available.* |
| **OutputFileName** | **string** | Optional | *No description available.* |
| **SentAt** | **DateTimeOffset?** | Optional | *No description available.* |
| **Destinations** | [List&lt;DestinationResponse&gt;](DestinationResponse.md) | Required | *No description available.* |
| **FailureStage** | **string** | Optional | *No description available.* |
| **InstrumentScope** | **string** | Optional | The scope the build resolved the instrument in; null for rows built before it was recorded. |
| **Outcome** | **string** | Required | The same value as PublicationStatus under the name the screens use; PublicationStatus stays for existing clients. |
| **EventType** | **string** | Optional | The TPF event type that triggered this publication (New, Amended, Cancelled, ...); Queued for an element not yet built; null otherwise. |
| **LatestEntryTime** | **DateTimeOffset?** | Optional | When LUSID recorded the version of the transaction the run read (its cancel time once cancelled), rounded up to the microsecond to use as an As At; a generated leg carries its own, or its placement&#39;s cancel time. Not to be compared for equality with LUSID&#39;s entryDateTime. Null when the run read no transaction, for an element not built yet, and for older rows. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new TransactionResponse(
    transactionId: "...",  // required
    publicationStatus: "...",  // required — The outcome the screens show for this row: Sent, Skipped or Failed, or the element status for an element not yet built.
    portfolioScope: "...",  // optional
    portfolioCode: "...",  // optional
    instrumentId: "...",  // optional
    instrumentType: "...",  // optional
    instrumentName: "...",  // optional
    tradeDate: DateTimeOffset.Now,  // optional — Trade date and time of the transaction, in UTC; for an instrument event, that of the transaction it belongs to. A generated term deposit leg (interest or principal) is a transaction of its own and carries the leg&#39;s own date, which for the principal leg is the maturity day. Null when the run read no transaction or the element was not built. Rows recorded before this release hold midnight UTC of the day the run then stored.
    settlementDate: DateTimeOffset.Now,  // optional — Settlement date and time of the transaction, in UTC; null when it has none, the run read no transaction or the element was not built. Rows recorded before this release hold midnight UTC of the day stored.
    status: "...",  // required — The batch element&#39;s processing state as the worker left it, not the outcome; read PublicationStatus for that.
    skipReason: "...",  // optional
    failureReason: "...",  // optional
    outputFileName: "...",  // optional
    sentAt: DateTimeOffset.Now,  // optional
    destinations: new List<DestinationResponse>(),  // required
    failureStage: "...",  // optional
    instrumentScope: "...",  // optional — The scope the build resolved the instrument in; null for rows built before it was recorded.
    outcome: "...",  // required — The same value as PublicationStatus under the name the screens use; PublicationStatus stays for existing clients.
    eventType: "...",  // optional — The TPF event type that triggered this publication (New, Amended, Cancelled, ...); Queued for an element not yet built; null otherwise.
    latestEntryTime: DateTimeOffset.Now  // optional — When LUSID recorded the version of the transaction the run read (its cancel time once cancelled), rounded up to the microsecond to use as an As At; a generated leg carries its own, or its placement&#39;s cancel time. Not to be compared for equality with LUSID&#39;s entryDateTime. Null when the run read no transaction, for an element not built yet, and for older rows.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TransactionResponse>(json);
```

- [DestinationResponse](DestinationResponse.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

