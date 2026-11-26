# Finbourne.Sdk.Luminesce.Model.DownloadMultiQueryResultsRequest

How to download the results of a custom multi-query as one file: in what format, and each formatted as the grid shows it (as far as the format supports it), as a custom multi-query saved in Workspaces keeps it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Format** | **ExportType** | Optional | *No description available.* |
| **FileName** | **string** | Optional | Name of the file (without extension).  Defaults to &#x60;{executionId}&#x60;. May contain the placeholders &#x60;{executionId}&#x60;, &#x60;{date:format}&#x60; (when the queries started, UTC, e.g. &#x60;{date:yyyyMMdd}&#x60;) and &#x60;{param:name}&#x60; (the value of a scalar parameter). |
| **DateTimeFormat** | **string** | Optional | Format to apply for DateTime data not otherwise formatted, leaving blank gives the Luminesce Exporter default, currently &#x60;yyyy-MM-dd HH:mm:ss.fff&#x60; |
| **LoadWaitMilliseconds** | **int** | Optional | Optional maximum additional wait period for post execution platform processing. |
| **Timezone** | **string** | Optional | The IANA timezone the &#x60;dateTime&#x60; columns of every formatted result are shown in, e.g. &#x60;Europe/London&#x60;: UTC if not given |
| **Locale** | **string** | Optional | The BCP-47 locale the numbers of every formatted result are shown in (their decimal and thousands separators), and the &#x60;L&#x60; date format is of, e.g. &#x60;en-GB&#x60;: invariant if not given |
| **Queries** | [List&lt;CustomMultiQueryResultFormatting&gt;](CustomMultiQueryResultFormatting.md) | Optional | How the result of each query is exported, by its name: as the &#x60;queries&#x60; of a custom multi-query saved in Workspaces keep their &#x60;gridState&#x60;.  A query not given here is exported as it is, unless it is of a Saved Query, when it is shown as that is. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Luminesce.Model;

var instance = new DownloadMultiQueryResultsRequest(
    format: ,  // optional
    fileName: "...",  // optional — Name of the file (without extension).  Defaults to &#x60;{executionId}&#x60;. May contain the placeholders &#x60;{executionId}&#x60;, &#x60;{date:format}&#x60; (when the queries started, UTC, e.g. &#x60;{date:yyyyMMdd}&#x60;) and &#x60;{param:name}&#x60; (the value of a scalar parameter).
    dateTimeFormat: "...",  // optional — Format to apply for DateTime data not otherwise formatted, leaving blank gives the Luminesce Exporter default, currently &#x60;yyyy-MM-dd HH:mm:ss.fff&#x60;
    loadWaitMilliseconds: 0,  // optional — Optional maximum additional wait period for post execution platform processing.
    timezone: "...",  // optional — The IANA timezone the &#x60;dateTime&#x60; columns of every formatted result are shown in, e.g. &#x60;Europe/London&#x60;: UTC if not given
    locale: "...",  // optional — The BCP-47 locale the numbers of every formatted result are shown in (their decimal and thousands separators), and the &#x60;L&#x60; date format is of, e.g. &#x60;en-GB&#x60;: invariant if not given
    queries: new List<CustomMultiQueryResultFormatting>()  // optional — How the result of each query is exported, by its name: as the &#x60;queries&#x60; of a custom multi-query saved in Workspaces keep their &#x60;gridState&#x60;.  A query not given here is exported as it is, unless it is of a Saved Query, when it is shown as that is.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<DownloadMultiQueryResultsRequest>(json);
```

- [CustomMultiQueryResultFormatting](CustomMultiQueryResultFormatting.md) — used in `Queries`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

