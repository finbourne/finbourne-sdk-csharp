# Finbourne.Sdk.Workflow.Model.LuminesceMultiQuery

Configuration for a Worker that runs a Luminesce custom multi-query saved in Workspaces, saving its results to Drive as one file. Its parameters are the multi-query's scalar parameters, and the export settings below, which a task may override through the worker's `export-*` parameters.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Type** | **string** | Required | The type of worker |
| **WorkspaceKey** | **string** | Required | The Workspaces key of the multi-query, e.g. &#x60;shared/SomeWorkspace/items/sets/SomeSet&#x60;, read as each run starts. An item of a personal workspace can only be read by the user who saved it, so only runs as that user can use it. |
| **DriveLocationAndFileName** | **string** | Required | Where in Drive to save the results. May contain the placeholders &#x60;{executionId}&#x60;, &#x60;{date:format}&#x60; (when the queries started, UTC) and &#x60;{param:name}&#x60; (a scalar parameter&#39;s value); the extension comes from the format. |
| **Format** | **string** | Optional | The format to save in: csv (the default), pipe, excel, json, jsonProper, jsonProperWithLineage, jsonProperByTable, xml, parquet, sqlite or pdf. Several results are one worksheet each for excel, one table each for sqlite, one key each for jsonProperByTable, and otherwise one file each within a zip. |
| **MayOverwrite** | **bool?** | Optional | Whether an existing file of the same name may be overwritten, rather than the run failing. False by default. |
| **DriveTemplateLocation** | **string** | Optional | The Drive path and file name of a template to save with. Only excel and pdf support templates. |
| **DateTimeFormat** | **string** | Optional | The format to write DateTime values in, Luminesce&#39;s default (&#x60;yyyy-MM-dd HH:mm:ss.fff&#x60;) when not given. |
| **WhenSomeFail** | **bool?** | Optional | Whether the results of the queries that succeeded are still saved when others did not, the worker then completing with the status PartiallyCompleted. False by default, the worker then failing with nothing saved. |
| **KeepForSeconds** | **int?** | Optional | How long Luminesce keeps the results once done, e.g. to look into a run or save them again: 2 hours by default, at most 31 days. |
| **IgnoreLastSavedValues** | **bool?** | Optional | Whether the values saved with the multi-query when it was last used are ignored: its scalar parameter values, so that one a task does not give takes its default in the SQL, and its export settings, so that one not set here takes Luminesce&#39;s default. False by default, when what a task or this configuration does not give is taken from those saved values. |
| **IncludeFormatting** | **bool?** | Optional | Whether each result is saved formatted as the grid shows it: as its query&#39;s &#x60;gridState&#x60; says, else as that of its Saved Query. False by default. An excel export may not both be formatted and start from a &#x60;driveTemplateLocation&#x60;. |
| **Features** | **string** | Optional | Which ways each formatted result is shaped, separated by commas: none, sort, filter, links, textAndNumeric, fullColumnAggregations, grouping, columnProperties or colors. Luminesce applies only those the format supports, and shapes it as it always has when not given. Only used with &#x60;includeFormatting&#x60;. |
| **Timezone** | **string** | Optional | The IANA time zone the date and time columns of each formatted result are shown in, e.g. &#x60;Europe/London&#x60;: UTC when not given. Only used with &#x60;includeFormatting&#x60;. |
| **Locale** | **string** | Optional | The BCP-47 locale the numbers of each formatted result are shown in, e.g. &#x60;en-GB&#x60;: invariant when not given. Only used with &#x60;includeFormatting&#x60;. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Workflow.Model;

var instance = new LuminesceMultiQuery(
    type: "...",  // required — The type of worker
    workspaceKey: "...",  // required — The Workspaces key of the multi-query, e.g. &#x60;shared/SomeWorkspace/items/sets/SomeSet&#x60;, read as each run starts. An item of a personal workspace can only be read by the user who saved it, so only runs as that user can use it.
    driveLocationAndFileName: "...",  // required — Where in Drive to save the results. May contain the placeholders &#x60;{executionId}&#x60;, &#x60;{date:format}&#x60; (when the queries started, UTC) and &#x60;{param:name}&#x60; (a scalar parameter&#39;s value); the extension comes from the format.
    format: "...",  // optional — The format to save in: csv (the default), pipe, excel, json, jsonProper, jsonProperWithLineage, jsonProperByTable, xml, parquet, sqlite or pdf. Several results are one worksheet each for excel, one table each for sqlite, one key each for jsonProperByTable, and otherwise one file each within a zip.
    mayOverwrite: true,  // optional — Whether an existing file of the same name may be overwritten, rather than the run failing. False by default.
    driveTemplateLocation: "...",  // optional — The Drive path and file name of a template to save with. Only excel and pdf support templates.
    dateTimeFormat: "...",  // optional — The format to write DateTime values in, Luminesce&#39;s default (&#x60;yyyy-MM-dd HH:mm:ss.fff&#x60;) when not given.
    whenSomeFail: true,  // optional — Whether the results of the queries that succeeded are still saved when others did not, the worker then completing with the status PartiallyCompleted. False by default, the worker then failing with nothing saved.
    keepForSeconds: 0,  // optional — How long Luminesce keeps the results once done, e.g. to look into a run or save them again: 2 hours by default, at most 31 days.
    ignoreLastSavedValues: true,  // optional — Whether the values saved with the multi-query when it was last used are ignored: its scalar parameter values, so that one a task does not give takes its default in the SQL, and its export settings, so that one not set here takes Luminesce&#39;s default. False by default, when what a task or this configuration does not give is taken from those saved values.
    includeFormatting: true,  // optional — Whether each result is saved formatted as the grid shows it: as its query&#39;s &#x60;gridState&#x60; says, else as that of its Saved Query. False by default. An excel export may not both be formatted and start from a &#x60;driveTemplateLocation&#x60;.
    features: "...",  // optional — Which ways each formatted result is shaped, separated by commas: none, sort, filter, links, textAndNumeric, fullColumnAggregations, grouping, columnProperties or colors. Luminesce applies only those the format supports, and shapes it as it always has when not given. Only used with &#x60;includeFormatting&#x60;.
    timezone: "...",  // optional — The IANA time zone the date and time columns of each formatted result are shown in, e.g. &#x60;Europe/London&#x60;: UTC when not given. Only used with &#x60;includeFormatting&#x60;.
    locale: "..."  // optional — The BCP-47 locale the numbers of each formatted result are shown in, e.g. &#x60;en-GB&#x60;: invariant when not given. Only used with &#x60;includeFormatting&#x60;.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<LuminesceMultiQuery>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

