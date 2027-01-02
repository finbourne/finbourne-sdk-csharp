# Finbourne.Sdk.Lusid.Api.FundsApi


All URIs are relative to *http://localhost*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**AcceptEstimateValuationPoint**](#acceptestimatevaluationpoint) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/$acceptestimate` | [EARLY ACCESS] AcceptEstimateValuationPoint: Accepts an Estimate Valuation Point. |
| [**AccrueCarry**](#accruecarry) | **POST** `/api/api/funds/{scope}/{code}/carry/$accrue` | [EARLY ACCESS] AccrueCarry: [EXPERIMENTAL] AccrueCarry: Accrue carried interest to the Fund&#39;s partners. |
| [**AcknowledgeTaxLateChanges**](#acknowledgetaxlatechanges) | **POST** `/api/api/funds/{scope}/{code}/tax/late-changes/$acknowledge` | [EARLY ACCESS] AcknowledgeTaxLateChanges: [EARLY ACCESS] AcknowledgeTaxLateChanges: Acknowledge the changes made to a tax period after its tax return went Final. |
| [**AddAllocationGroups**](#addallocationgroups) | **POST** `/api/api/funds/{scope}/{code}/allocationgroups` | [EARLY ACCESS] AddAllocationGroups: Add Allocation Groups to a Fund. |
| [**AddSeries**](#addseries) | **POST** `/api/api/funds/{scope}/{code}/series` | [EARLY ACCESS] AddSeries: Add Series to a Fund. |
| [**AddShareClasses**](#addshareclasses) | **POST** `/api/api/funds/{scope}/{code}/shareclasses` | [EXPERIMENTAL] AddShareClasses: Add ShareClasses to a Fund. |
| [**AdvanceTaxReturn**](#advancetaxreturn) | **POST** `/api/api/funds/{scope}/{code}/tax/return/$advance` | [EARLY ACCESS] AdvanceTaxReturn: [EARLY ACCESS] AdvanceTaxReturn: Advance the tax return one workflow step. |
| [**ApproveTaxProvision**](#approvetaxprovision) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/{diaryEntryCode}/tax/provision/$approve` | [EARLY ACCESS] ApproveTaxProvision: [EARLY ACCESS] ApproveTaxProvision: Approve the deferred-tax provision of a Valuation Point. |
| [**CalculateManagementFees**](#calculatemanagementfees) | **POST** `/api/api/funds/{scope}/{code}/fees/$calculate` | [EARLY ACCESS] CalculateManagementFees: [EXPERIMENTAL] CalculateManagementFees: Calculate the management fee per partner for a period. |
| [**CancelAdjustHoldingsForFund**](#canceladjustholdingsforfund) | **DELETE** `/api/api/funds/{scope}/{code}/holdings` | [EXPERIMENTAL] CancelAdjustHoldingsForFund: Cancel adjust holdings for Fund |
| [**CheckPartnershipTransactionTypes**](#checkpartnershiptransactiontypes) | **GET** `/api/api/funds/{scope}/{code}/partnershipaccounting/typecheck` | [EARLY ACCESS] CheckPartnershipTransactionTypes: [EXPERIMENTAL] CheckPartnershipTransactionTypes: Check the Fund&#39;s transaction types against its partnership configuration pack. |
| [**CreateFacility**](#createfacility) | **POST** `/api/api/funds/{scope}/{code}/facilities` | [EARLY ACCESS] CreateFacility: [EARLY ACCESS] CreateFacility: Create a Facility. |
| [**CreateFee**](#createfee) | **POST** `/api/api/funds/{scope}/{code}/fees` | [EARLY ACCESS] CreateFee: Create a Fee. |
| [**CreateFund**](#createfund) | **POST** `/api/api/funds/{scope}` | [EARLY ACCESS] CreateFund: Create a Fund. |
| [**CreateFundV2**](#createfundv2) | **POST** `/api/api/funds/v2/{scope}` | [EARLY ACCESS] CreateFundV2: Create a Fund V2 (Preview). |
| [**CreatePartnerAllocationTable**](#createpartnerallocationtable) | **POST** `/api/api/funds/{scope}/{code}/partnerallocationtables` | [EARLY ACCESS] CreatePartnerAllocationTable: [EXPERIMENTAL] CreatePartnerAllocationTable: Supply a partner allocation table for a period of the Fund. |
| [**CreateValuationPoint**](#createvaluationpoint) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/$create` | [EARLY ACCESS] CreateValuationPoint: Create a Valuation Point. |
| [**DeactivateNavTypes**](#deactivatenavtypes) | **POST** `/api/api/funds/{scope}/{code}/deactivateNavTypes` | [EARLY ACCESS] DeactivateNavTypes: Deactivate NAV types on a Fund. |
| [**DeleteBookmark**](#deletebookmark) | **DELETE** `/api/api/funds/{scope}/{code}/bookmarks/{bookmarkCode}` | [EARLY ACCESS] DeleteBookmark: Delete a Bookmark. |
| [**DeleteFacility**](#deletefacility) | **DELETE** `/api/api/funds/{scope}/{code}/facilities/{facilityCode}` | [EARLY ACCESS] DeleteFacility: [EARLY ACCESS] DeleteFacility: Delete a Facility. |
| [**DeleteFee**](#deletefee) | **DELETE** `/api/api/funds/{scope}/{code}/fees/{feeCode}` | [EARLY ACCESS] DeleteFee: Delete a Fee. |
| [**DeleteFund**](#deletefund) | **DELETE** `/api/api/funds/{scope}/{code}` | [EARLY ACCESS] DeleteFund: Delete a Fund. |
| [**DeleteNavActivityAdjustments**](#deletenavactivityadjustments) | **POST** `/api/api/funds/{scope}/{code}/navAdjustment/$delete` | [EARLY ACCESS] DeleteNavActivityAdjustments: Delete Nav activity adjustments. |
| [**DeletePartnerAllocationTable**](#deletepartnerallocationtable) | **DELETE** `/api/api/funds/{scope}/{code}/partnerallocationtables/{tableCode}` | [EARLY ACCESS] DeletePartnerAllocationTable: [EXPERIMENTAL] DeletePartnerAllocationTable: Delete a partner allocation table. |
| [**DeleteSeries**](#deleteseries) | **DELETE** `/api/api/funds/{scope}/{code}/shareclasses/{shareClassCode}/series/{seriesIdentifier}` | [EARLY ACCESS] DeleteSeries: [EARLY ACCESS] DeleteSeries: Remove a Series from a Share Class of a Fund. |
| [**DeleteTaxCostRecord**](#deletetaxcostrecord) | **DELETE** `/api/api/funds/{scope}/{code}/taxcostrecords/{taxCostRecordCode}` | [EXPERIMENTAL] DeleteTaxCostRecord: [EXPERIMENTAL] DeleteTaxCostRecord: Delete a Tax Cost Record. |
| [**DeleteValuationPoint**](#deletevaluationpoint) | **DELETE** `/api/api/funds/{scope}/{code}/valuationpoints/{diaryEntryCode}` | [EARLY ACCESS] DeleteValuationPoint: Delete a Valuation Point. |
| [**DiffPartnerStatement**](#diffpartnerstatement) | **GET** `/api/api/funds/{scope}/{code}/partners/{investorRecordId}/statements/{statementId}/$diff` | [EARLY ACCESS] DiffPartnerStatement: [EXPERIMENTAL] DiffPartnerStatement: Compare two of a partner&#39;s statements. |
| [**DryRunPartnerAllocationTable**](#dryrunpartnerallocationtable) | **POST** `/api/api/funds/{scope}/{code}/partnerallocationtables/{tableCode}/$dryrun` | [EARLY ACCESS] DryRunPartnerAllocationTable: [EXPERIMENTAL] DryRunPartnerAllocationTable: Dry-run a partner allocation table. |
| [**FinaliseCandidateValuationPoint**](#finalisecandidatevaluationpoint) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/$finalisecandidate` | [EARLY ACCESS] FinaliseCandidateValuationPoint: Finalise a Candidate Valuation Point. |
| [**GetA2BDataForFund**](#geta2bdataforfund) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/a2b/$query` | [EARLY ACCESS] GetA2BDataForFund: Get A2B data for a Fund. |
| [**GetA2BMovementsForFund**](#geta2bmovementsforfund) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/a2bmovements/$query` | [EARLY ACCESS] GetA2BMovementsForFund: Get A2B movements for transaction portfolios in a Fund. |
| [**GetFacility**](#getfacility) | **GET** `/api/api/funds/{scope}/{code}/facilities/{facilityCode}` | [EARLY ACCESS] GetFacility: [EARLY ACCESS] GetFacility: Get a Facility for a specified Fund. |
| [**GetFee**](#getfee) | **GET** `/api/api/funds/{scope}/{code}/fees/{feeCode}` | [EARLY ACCESS] GetFee: Get a Fee for a specified Fund. |
| [**GetFeeProperties**](#getfeeproperties) | **GET** `/api/api/funds/{scope}/{code}/fees/{feeCode}/properties` | [EARLY ACCESS] GetFeeProperties: Get Fee properties. |
| [**GetFund**](#getfund) | **GET** `/api/api/funds/{scope}/{code}` | [EARLY ACCESS] GetFund: Get a Fund. |
| [**GetFundPerformance**](#getfundperformance) | **GET** `/api/api/funds/{scope}/{code}/performance` | [EARLY ACCESS] GetFundPerformance: [EARLY ACCESS] GetFundPerformance: Get a fund&#39;s performance measures over all its partners. |
| [**GetFundProperties**](#getfundproperties) | **GET** `/api/api/funds/{scope}/{code}/properties` | [EARLY ACCESS] GetFundProperties: Get Fund properties. |
| [**GetFundTaxScope**](#getfundtaxscope) | **GET** `/api/api/funds/{scope}/{code}/tax/scope` | [EARLY ACCESS] GetFundTaxScope: [EARLY ACCESS] GetFundTaxScope: Get the UK chargeable-gains tax scope of a fund. |
| [**GetHoldingContributorsForFund**](#getholdingcontributorsforfund) | **POST** `/api/api/funds/{scope}/{code}/holdings/{holdingId}/contributors` | [EARLY ACCESS] GetHoldingContributorsForFund: Get holdings contributors for transaction portfolios in a Fund. |
| [**GetHoldingsForFund**](#getholdingsforfund) | **POST** `/api/api/funds/{scope}/{code}/$holdings` | [EARLY ACCESS] GetHoldingsForFund: Get holdings for transaction portfolios in a Fund. |
| [**GetOpenCloseMovementReportForFund**](#getopenclosemovementreportforfund) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/openclose/$query` | [EARLY ACCESS] GetOpenCloseMovementReportForFund: Get the open, close and movement report for a Fund. |
| [**GetPartnerAllocationTable**](#getpartnerallocationtable) | **GET** `/api/api/funds/{scope}/{code}/partnerallocationtables/{tableCode}` | [EARLY ACCESS] GetPartnerAllocationTable: [EXPERIMENTAL] GetPartnerAllocationTable: Get a partner allocation table of the Fund. |
| [**GetPartnerCapitalAccount**](#getpartnercapitalaccount) | **GET** `/api/api/funds/{scope}/{code}/partners/{irScope}/{irCode}/capitalaccount` | [EARLY ACCESS] GetPartnerCapitalAccount: [EARLY ACCESS] GetPartnerCapitalAccount: Get a partner&#39;s capital account statement. |
| [**GetPartnerPerformance**](#getpartnerperformance) | **GET** `/api/api/funds/{scope}/{code}/partners/{irScope}/{irCode}/performance` | [EARLY ACCESS] GetPartnerPerformance: [EARLY ACCESS] GetPartnerPerformance: Get a partner&#39;s performance measures. |
| [**GetPartnerUnfundedReconciliation**](#getpartnerunfundedreconciliation) | **GET** `/api/api/funds/{scope}/{code}/partners/{investorRecordId}/unfundedreconciliation` | [EARLY ACCESS] GetPartnerUnfundedReconciliation: [EARLY ACCESS] GetPartnerUnfundedReconciliation: Get a partner&#39;s unfunded commitment statement. |
| [**GetPartners**](#getpartners) | **GET** `/api/api/funds/{scope}/{code}/partners` | [EARLY ACCESS] GetPartners: [EARLY ACCESS] GetPartners: Get the partners of a partnership fund. |
| [**GetPartnershipConfigPack**](#getpartnershipconfigpack) | **GET** `/api/api/funds/{scope}/{code}/partnershipaccounting/configpack` | [EARLY ACCESS] GetPartnershipConfigPack: [EXPERIMENTAL] GetPartnershipConfigPack: Get the partnership configuration pack of a Fund. |
| [**GetRegistryForFund**](#getregistryforfund) | **GET** `/api/api/funds/{scope}/{code}/registry` | [EARLY ACCESS] GetRegistryForFund: [EARLY ACCESS] GetRegistryForFund: Get the registry of a Fund. |
| [**GetSeries**](#getseries) | **GET** `/api/api/funds/{scope}/{code}/series` | [EARLY ACCESS] GetSeries: [EARLY ACCESS] GetSeries: List the Series of a Fund. |
| [**GetTaxDeemedDisposal**](#gettaxdeemeddisposal) | **GET** `/api/api/funds/{scope}/{code}/tax/deemed-disposals/{holdingId}/{date}` | [EARLY ACCESS] GetTaxDeemedDisposal: [EARLY ACCESS] GetTaxDeemedDisposal: Get one deemed disposal. |
| [**GetTaxDeemedDisposals**](#gettaxdeemeddisposals) | **GET** `/api/api/funds/{scope}/{code}/tax/deemed-disposals` | [EARLY ACCESS] GetTaxDeemedDisposals: [EARLY ACCESS] GetTaxDeemedDisposals: List the deemed disposals of a Fund or company. |
| [**GetTaxFundReconciliation**](#gettaxfundreconciliation) | **GET** `/api/api/funds/{scope}/{code}/tax/fund-reconciliation` | [EARLY ACCESS] GetTaxFundReconciliation: [EARLY ACCESS] GetTaxFundReconciliation: Reconcile a company&#39;s tax figures to its member funds. |
| [**GetTaxFundReconciliationHolding**](#gettaxfundreconciliationholding) | **GET** `/api/api/funds/{scope}/{code}/tax/fund-reconciliation/holdings/{holdingId}` | [EARLY ACCESS] GetTaxFundReconciliationHolding: [EARLY ACCESS] GetTaxFundReconciliationHolding: Drill into one holding of the company-to-funds reconciliation. |
| [**GetTaxLateChangeImpact**](#gettaxlatechangeimpact) | **GET** `/api/api/funds/{scope}/{code}/tax/late-changes/impact` | [EARLY ACCESS] GetTaxLateChangeImpact: [EARLY ACCESS] GetTaxLateChangeImpact: Get the impact of the changes made to a tax period after its tax return went Final. |
| [**GetTaxLedgerReconciliation**](#gettaxledgerreconciliation) | **GET** `/api/api/funds/{scope}/{code}/tax/ledger-reconciliation` | [EARLY ACCESS] GetTaxLedgerReconciliation: [EARLY ACCESS] GetTaxLedgerReconciliation: Reconcile the tax figures of a Fund or company to its ledger. |
| [**GetTaxLedgerReconciliationHolding**](#gettaxledgerreconciliationholding) | **GET** `/api/api/funds/{scope}/{code}/tax/ledger-reconciliation/holdings/{holdingId}` | [EARLY ACCESS] GetTaxLedgerReconciliationHolding: [EARLY ACCESS] GetTaxLedgerReconciliationHolding: Drill into one holding of the tax-to-ledger reconciliation. |
| [**GetTaxProvision**](#gettaxprovision) | **GET** `/api/api/funds/{scope}/{code}/tax/provision` | [EARLY ACCESS] GetTaxProvision: [EARLY ACCESS] GetTaxProvision: Get the deferred-tax provision of a Valuation Point. |
| [**GetTaxReturn**](#gettaxreturn) | **GET** `/api/api/funds/{scope}/{code}/tax/return` | [EARLY ACCESS] GetTaxReturn: [EARLY ACCESS] GetTaxReturn: Get the year-end tax return of a Fund or company. |
| [**GetTaxSyncStatus**](#gettaxsyncstatus) | **GET** `/api/api/funds/{scope}/{code}/tax/sync` | [EARLY ACCESS] GetTaxSyncStatus: [EARLY ACCESS] GetTaxSyncStatus: Get the tax sync position of each portfolio in a Fund. |
| [**GetTaxTakeOnReconciliation**](#gettaxtakeonreconciliation) | **GET** `/api/api/funds/{scope}/{code}/tax/take-on/reconciliation` | [EARLY ACCESS] GetTaxTakeOnReconciliation: [EARLY ACCESS] GetTaxTakeOnReconciliation: Reconcile the chargeable gains take-on of a Fund or company. |
| [**GetTaxTakeOnReconciliationCheck**](#gettaxtakeonreconciliationcheck) | **GET** `/api/api/funds/{scope}/{code}/tax/take-on/reconciliation/checks/{checkId}` | [EARLY ACCESS] GetTaxTakeOnReconciliationCheck: [EARLY ACCESS] GetTaxTakeOnReconciliationCheck: Drill into one check of the take-on reconciliation. |
| [**GetTaxTakeOnStatus**](#gettaxtakeonstatus) | **GET** `/api/api/funds/{scope}/{code}/tax/take-on/status` | [EARLY ACCESS] GetTaxTakeOnStatus: [EARLY ACCESS] GetTaxTakeOnStatus: Get how far the chargeable gains take-on of a Fund or company has got. |
| [**GetValuationForFund**](#getvaluationforfund) | **POST** `/api/api/funds/{scope}/{code}/$valuation` | [EARLY ACCESS] GetValuationForFund: Perform valuation for a Fund. |
| [**GetValuationPointData**](#getvaluationpointdata) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/$query` | [EARLY ACCESS] GetValuationPointData: Get Valuation Point Data for a Fund. |
| [**GetValuationPointJournalEntryLines**](#getvaluationpointjournalentrylines) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/journalentrylines/$query` | [EARLY ACCESS] GetValuationPointJournalEntryLines: Get the Journal Entry Lines for the given Fund. |
| [**GetValuationPointPnlSummary**](#getvaluationpointpnlsummary) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/pnlsummary/$query` | [EARLY ACCESS] GetValuationPointPnlSummary: Get a PnL summary for the given Valuation Point in the Fund. |
| [**GetValuationPointQuotes**](#getvaluationpointquotes) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/quotes/$query` | [EARLY ACCESS] GetValuationPointQuotes: Get the Quotes for the given Fund and Valuation Point. |
| [**GetValuationPointSettlementActivity**](#getvaluationpointsettlementactivity) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/settlementactivity/$query` | [EARLY ACCESS] GetValuationPointSettlementActivity: Get the Settlement Activity for the given Fund. |
| [**GetValuationPointTransactions**](#getvaluationpointtransactions) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/transactions/$query` | [EARLY ACCESS] GetValuationPointTransactions: Get the Transactions for the given Fund. |
| [**GetValuationPointTrialBalance**](#getvaluationpointtrialbalance) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/trialbalance/$query` | [EARLY ACCESS] GetValuationPointTrialBalance: Get Trial Balance for the given Fund. |
| [**GetValuationPointUnsettledTransactions**](#getvaluationpointunsettledtransactions) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/unsettledtransactions/$query` | [EARLY ACCESS] GetValuationPointUnsettledTransactions: Get Unsettled Transactions for the given Fund. |
| [**ListFacilities**](#listfacilities) | **GET** `/api/api/funds/{scope}/{code}/facilities` | [EARLY ACCESS] ListFacilities: [EARLY ACCESS] ListFacilities: List Facilities for a specified Fund. |
| [**ListFeeCalculationBaseKeys**](#listfeecalculationbasekeys) | **GET** `/api/api/funds/{scope}/{code}/fees/$calculationbasekeys` | [EARLY ACCESS] ListFeeCalculationBaseKeys: List the keys the calculation base of a Fee can use. |
| [**ListFees**](#listfees) | **GET** `/api/api/funds/{scope}/{code}/fees` | [EARLY ACCESS] ListFees: List Fees for a specified Fund. |
| [**ListFundCalendar**](#listfundcalendar) | **GET** `/api/api/funds/{scope}/{code}/calendar` | [EARLY ACCESS] ListFundCalendar: List Fund Calendar. |
| [**ListFundCalendarEntries**](#listfundcalendarentries) | **GET** `/api/api/funds/{scope}/{code}/calendars` | [EARLY ACCESS] ListFundCalendarEntries: List Fund Calendar Entries. |
| [**ListFunds**](#listfunds) | **GET** `/api/api/funds` | [EARLY ACCESS] ListFunds: List Funds. |
| [**ListNavActivityAdjustments**](#listnavactivityadjustments) | **GET** `/api/api/funds/{scope}/{code}/navAdjustment` | [EARLY ACCESS] ListNavActivityAdjustments: List NAV adjustment activities applied to a valuation point |
| [**ListPartnerAllocationTables**](#listpartnerallocationtables) | **GET** `/api/api/funds/{scope}/{code}/partnerallocationtables` | [EARLY ACCESS] ListPartnerAllocationTables: [EXPERIMENTAL] ListPartnerAllocationTables: List the partner allocation tables of the Fund. |
| [**ListPartnerCapitalAccounts**](#listpartnercapitalaccounts) | **GET** `/api/api/funds/{scope}/{code}/capitalaccounts` | [EARLY ACCESS] ListPartnerCapitalAccounts: [EARLY ACCESS] ListPartnerCapitalAccounts: List the capital account statements of a fund&#39;s partners. |
| [**ListPartnerStatements**](#listpartnerstatements) | **GET** `/api/api/funds/{scope}/{code}/partners/{investorRecordId}/statements` | [EARLY ACCESS] ListPartnerStatements: [EXPERIMENTAL] ListPartnerStatements: List the statements produced for a partner. |
| [**ListTaxChanges**](#listtaxchanges) | **GET** `/api/api/funds/{scope}/{code}/tax/changes` | [EARLY ACCESS] ListTaxChanges: [EARLY ACCESS] ListTaxChanges: List what changed in the tax records of a Fund between two asAt times. |
| [**ListTaxClients**](#listtaxclients) | **GET** `/api/api/tax/clients` | [EARLY ACCESS] ListTaxClients: [EARLY ACCESS] ListTaxClients: List the clients of the tax area. |
| [**ListTaxCostRecords**](#listtaxcostrecords) | **GET** `/api/api/funds/{scope}/{code}/taxcostrecords` | [EXPERIMENTAL] ListTaxCostRecords: [EXPERIMENTAL] ListTaxCostRecords: List Tax Cost Records for a specified Fund. |
| [**ListTaxExceptions**](#listtaxexceptions) | **GET** `/api/api/funds/{scope}/{code}/tax/exceptions` | [EARLY ACCESS] ListTaxExceptions: [EARLY ACCESS] ListTaxExceptions: List the open tax exceptions of a Fund. |
| [**ListTaxExceptionsAcrossFunds**](#listtaxexceptionsacrossfunds) | **GET** `/api/api/tax/exceptions` | [EARLY ACCESS] ListTaxExceptionsAcrossFunds: [EARLY ACCESS] ListTaxExceptionsAcrossFunds: List the open tax exceptions across every Fund. |
| [**ListTaxLateChanges**](#listtaxlatechanges) | **GET** `/api/api/funds/{scope}/{code}/tax/late-changes` | [EARLY ACCESS] ListTaxLateChanges: [EARLY ACCESS] ListTaxLateChanges: List the items of a tax period that changed after its tax return went Final. |
| [**ListTaxProvisions**](#listtaxprovisions) | **GET** `/api/api/funds/{scope}/{code}/tax/provisions` | [EARLY ACCESS] ListTaxProvisions: [EARLY ACCESS] ListTaxProvisions: List the deferred-tax provisions of a Fund. |
| [**ListTaxTakeOnRecords**](#listtaxtakeonrecords) | **GET** `/api/api/funds/{scope}/{code}/tax/take-on/records` | [EARLY ACCESS] ListTaxTakeOnRecords: [EARLY ACCESS] ListTaxTakeOnRecords: List the chargeable gains take-on of a Fund or company as it was loaded. |
| [**ListValuationPointComplexMarketData**](#listvaluationpointcomplexmarketdata) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/complexmarketdata/$query` | [EARLY ACCESS] ListValuationPointComplexMarketData: List the Complex Market Data for the given Fund and Valuation Point. |
| [**ListValuationPointInstrumentEvents**](#listvaluationpointinstrumentevents) | **GET** `/api/api/funds/{scope}/{code}/valuationpoints/instrumentevents/$query` | [EARLY ACCESS] ListValuationPointInstrumentEvents: List the instrument events of a valuation point |
| [**ListValuationPointInstruments**](#listvaluationpointinstruments) | **GET** `/api/api/funds/{scope}/{code}/valuationpoints/instruments/$query` | [EARLY ACCESS] ListValuationPointInstruments: List Instruments inside a valuation point |
| [**ListValuationPointOverview**](#listvaluationpointoverview) | **GET** `/api/api/funds/{scope}/{code}/valuationPointOverview` | [EARLY ACCESS] ListValuationPointOverview: List Valuation Points Overview for a given Fund. |
| [**PatchFee**](#patchfee) | **PATCH** `/api/api/funds/{scope}/{code}/fees/{feeCode}` | [EARLY ACCESS] PatchFee: Patch Fee. |
| [**PatchFund**](#patchfund) | **PATCH** `/api/api/funds/{scope}/{code}` | [EARLY ACCESS] PatchFund: Patch a Fund. |
| [**PatchNavType**](#patchnavtype) | **PATCH** `/api/api/funds/{scope}/{code}/navtypes/{navTypeCode}` | [EXPERIMENTAL] PatchNavType: Patch a NAV type of a Fund. |
| [**ProducePartnerStatement**](#producepartnerstatement) | **POST** `/api/api/funds/{scope}/{code}/partners/{investorRecordId}/statements` | [EARLY ACCESS] ProducePartnerStatement: [EXPERIMENTAL] ProducePartnerStatement: Produce a partner&#39;s capital statement for a period. |
| [**QueryCashStatement**](#querycashstatement) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/cashstatement/$query` | [DEPRECATED] QueryCashStatement: [DEPRECATED] QueryCashStatement: Query cash statement for a Fund valuation point. |
| [**QueryCashStatementLocalCurrency**](#querycashstatementlocalcurrency) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/cashstatementlocalcurrency/$query` | [EARLY ACCESS] QueryCashStatementLocalCurrency: [EXPERIMENTAL] QueryCashStatementLocalCurrency: Query the local-currency cash statement for a Fund valuation point. |
| [**ReactivateNavTypes**](#reactivatenavtypes) | **POST** `/api/api/funds/{scope}/{code}/reactivateNavTypes` | [EXPERIMENTAL] ReactivateNavTypes: [EXPERIMENTAL] ReactivateNavTypes: Reactivate previously deactivated NAV types on a Fund. |
| [**RecalculateApportionmentFactors**](#recalculateapportionmentfactors) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/{valuationPointCode}/$recalculateapportionmentfactors` | [EXPERIMENTAL] RecalculateApportionmentFactors: Recalculates the apportionment factors for the period after the Fund&#39;s last Final Valuation Point. |
| [**ReopenTaxTakeOn**](#reopentaxtakeon) | **POST** `/api/api/funds/{scope}/{code}/tax/take-on/reopen` | [EARLY ACCESS] ReopenTaxTakeOn: [EARLY ACCESS] ReopenTaxTakeOn: Reopen a signed-off chargeable gains take-on. |
| [**ReplacePartnerAllocationTable**](#replacepartnerallocationtable) | **PUT** `/api/api/funds/{scope}/{code}/partnerallocationtables/{tableCode}` | [EARLY ACCESS] ReplacePartnerAllocationTable: [EXPERIMENTAL] ReplacePartnerAllocationTable: Replace the content of a partner allocation table. |
| [**ReseedFacilityBalance**](#reseedfacilitybalance) | **POST** `/api/api/funds/{scope}/{code}/facilities/{facilityCode}/$reseed` | [EARLY ACCESS] ReseedFacilityBalance: [EARLY ACCESS] ReseedFacilityBalance: Re-seed a Facility&#39;s balance from its booked draws and repayments. |
| [**ResplitPrepaidManagementFees**](#resplitprepaidmanagementfees) | **POST** `/api/api/funds/{scope}/{code}/fees/$resplit` | [EARLY ACCESS] ResplitPrepaidManagementFees: [EXPERIMENTAL] ResplitPrepaidManagementFees: Re-split the Fund&#39;s prepaid management fee periods. |
| [**RevertValuationPointToEstimate**](#revertvaluationpointtoestimate) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints/$reverttoestimate` | [EARLY ACCESS] RevertValuationPointToEstimate: Reverts a Final Valuation Point to Estimate. |
| [**RunPartnerAllocations**](#runpartnerallocations) | **POST** `/api/api/funds/{scope}/{code}/partnerallocations/$run` | [EARLY ACCESS] RunPartnerAllocations: [EXPERIMENTAL] RunPartnerAllocations: Allocate a period&#39;s income to the Fund&#39;s partners. |
| [**SendBackTaxReturn**](#sendbacktaxreturn) | **POST** `/api/api/funds/{scope}/{code}/tax/return/$sendback` | [EARLY ACCESS] SendBackTaxReturn: [EARLY ACCESS] SendBackTaxReturn: Send the tax return back one workflow step. |
| [**SetExternalDealingEstimatesCompleteness**](#setexternaldealingestimatescompleteness) | **POST** `/api/api/funds/{scope}/{code}/dealingestimates/$external/completeness` | [EARLY ACCESS] SetExternalDealingEstimatesCompleteness: [EARLY ACCESS] SetExternalDealingEstimatesCompleteness: Declare a dealing point&#39;s external dealing estimates complete or not |
| [**SetHoldingsForFund**](#setholdingsforfund) | **PUT** `/api/api/funds/{scope}/{code}/holdings` | [EXPERIMENTAL] SetHoldingsForFund: Set holdings for a Fund. |
| [**SetHoldingsForNavTypesForFund**](#setholdingsfornavtypesforfund) | **PUT** `/api/api/funds/{scope}/{code}/navtypes/holdings` | [EXPERIMENTAL] SetHoldingsForNavTypesForFund: [EXPERIMENTAL] SetHoldingsForNavTypesForFund: Set holdings for multiple NAV types of a Fund. |
| [**SetShareClassInstruments**](#setshareclassinstruments) | **PUT** `/api/api/funds/{scope}/{code}/shareclasses` | [EARLY ACCESS] SetShareClassInstruments: Set the ShareClass Instruments on a Fund. |
| [**SignOffTaxTakeOn**](#signofftaxtakeon) | **POST** `/api/api/funds/{scope}/{code}/tax/take-on/sign-off` | [EARLY ACCESS] SignOffTaxTakeOn: [EARLY ACCESS] SignOffTaxTakeOn: Sign off the chargeable gains take-on of a Fund or company. |
| [**UpdateFacility**](#updatefacility) | **PUT** `/api/api/funds/{scope}/{code}/facilities/{facilityCode}` | [EARLY ACCESS] UpdateFacility: [EARLY ACCESS] UpdateFacility: Update a Facility. |
| [**UpdateValuationPoint**](#updatevaluationpoint) | **PUT** `/api/api/funds/{scope}/{code}/valuationpoints` | [EARLY ACCESS] UpdateValuationPoint: Update a Valuation Point. |
| [**UpsertBookmark**](#upsertbookmark) | **POST** `/api/api/funds/{scope}/{code}/bookmarks` | [EARLY ACCESS] UpsertBookmark: Upsert a bookmark. |
| [**UpsertDiaryEntryTypeValuationPoint**](#upsertdiaryentrytypevaluationpoint) | **POST** `/api/api/funds/{scope}/{code}/valuationpoints` | [EARLY ACCESS] UpsertDiaryEntryTypeValuationPoint: Upsert a Valuation Point. |
| [**UpsertExternalDealingEstimates**](#upsertexternaldealingestimates) | **POST** `/api/api/funds/{scope}/{code}/dealingestimates/$external` | [EARLY ACCESS] UpsertExternalDealingEstimates: Load dealing estimates sent by an external transfer agent |
| [**UpsertFeeProperties**](#upsertfeeproperties) | **POST** `/api/api/funds/{scope}/{code}/fees/{feeCode}/properties/$upsert` | [EARLY ACCESS] UpsertFeeProperties: Upsert Fee properties. |
| [**UpsertFundProperties**](#upsertfundproperties) | **POST** `/api/api/funds/{scope}/{code}/properties/$upsert` | [EARLY ACCESS] UpsertFundProperties: Upsert Fund properties. |
| [**UpsertNavActivityAdjustments**](#upsertnavactivityadjustments) | **POST** `/api/api/funds/{scope}/{code}/navAdjustment` | [EARLY ACCESS] UpsertNavActivityAdjustments: Upsert NAV adjustment activities to a valuation point |
| [**UpsertShareClassProperties**](#upsertshareclassproperties) | **POST** `/api/api/funds/{scope}/{code}/shareclasses/{shareClassShortCode}/properties/$upsert` | [EARLY ACCESS] UpsertShareClassProperties: Upsert Share Class properties. |
| [**UpsertTaxCostRecords**](#upserttaxcostrecords) | **POST** `/api/api/funds/{scope}/{code}/taxcostrecords` | [EXPERIMENTAL] UpsertTaxCostRecords: [EXPERIMENTAL] UpsertTaxCostRecords: Upsert Tax Cost Records for a specified Fund. |

### Example

```csharp
using System.Collections.Generic;
using Finbourne.Sdk.Services.Lusid.Api;
using Finbourne.Sdk.Lusid.Client;
using Finbourne.Sdk.Lusid.Extensions;
using Finbourne.Sdk.Services.Lusid.Model;
using Newtonsoft.Json;

// Use the ApiFactoryBuilder to build an instance of the API class.
// Credentials are loaded from the secrets.json file by default.
// See https://support.lusid.com/knowledgebase/article/KA-01667 for details.

var secretsFilename = "secrets.json";
var path = Path.Combine(Directory.GetCurrentDirectory(), secretsFilename);
// Replace with the relevant values
File.WriteAllText(
    path,
    @"{
        ""api"": {
            ""tokenUrl"": ""<your-token-url>"",
            ""baseUrl"": ""https://<your-domain>.lusid.com"",
            ""username"": ""<your-username>"",
            ""password"": ""<your-password>"",
            ""clientId"": ""<your-client-id>"",
            ""clientSecret"": ""<your-client-secret>""
        }
    }");

// uncomment the below to use configuration overrides
// var opts = new ConfigurationOptions();
// opts.TimeoutMs = 30_000;

// uncomment the below to use an api factory with overrides
// var apiInstance = ApiFactoryBuilder.Build(secretsFilename, opts: opts).Api<FundsApi>();

var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
```

---

<a id="acceptestimatevaluationpoint"></a>
## AcceptEstimateValuationPoint

> AcceptEstimateValuationPointResponse AcceptEstimateValuationPoint(string scope, string code, ValuationPointDataRequest valuationPointDataRequest, string? navTypeCode = null)

[EARLY ACCESS] AcceptEstimateValuationPoint: Accepts an Estimate Valuation Point.

Accepts the specified estimate Valuation Point.  Should the Valuation Point differ since the Valuation Point was last run, both Valuation Points will be returned and status will be marked as 'Candidate',  otherwise it will be marked as 'Final'.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointDataRequest = new ValuationPointDataRequest(); // ValuationPointDataRequest
var navTypeCode = "navTypeCode_example";  // string? (optional)
AcceptEstimateValuationPointResponse result = apiInstance.AcceptEstimateValuationPoint(scope, code, valuationPointDataRequest, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **valuationPointDataRequest** | [ValuationPointDataRequest](../Model/ValuationPointDataRequest.md) | body | **required** | The valuationPointDataRequest which contains the Diary Entry code for the Estimate Valuation Point to move to Candidate or Final state. |
| **navTypeCode** | **string?** | query | optional | When provided, accepts the Valuation Point of the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[AcceptEstimateValuationPointResponse](../Model/AcceptEstimateValuationPointResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The Accepted Estimate point and status after being Accepted |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the AcceptEstimateValuationPointWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<AcceptEstimateValuationPointResponse> response = apiInstance.AcceptEstimateValuationPointWithHttpInfo(scope, code, valuationPointDataRequest, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="accruecarry"></a>
## AccrueCarry

> CarryAccrualResult AccrueCarry(string scope, string code, CarryAccrualRequest carryAccrualRequest, DateTimeOffset? asAt = null)

[EARLY ACCESS] AccrueCarry: [EXPERIMENTAL] AccrueCarry: Accrue carried interest to the Fund's partners.

Take the carry each partner has earned to the period end, as the waterfall states it, and book the movement  against what is already accrued on the books.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var carryAccrualRequest = new CarryAccrualRequest(); // CarryAccrualRequest
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
CarryAccrualResult result = apiInstance.AccrueCarry(scope, code, carryAccrualRequest, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **carryAccrualRequest** | [CarryAccrualRequest](../Model/CarryAccrualRequest.md) | body | **required** | The carry to accrue. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the Fund. Defaults to return the latest version if not specified. |

### Return type

[CarryAccrualResult](../Model/CarryAccrualResult.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The carry accrual movement per partner. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the AccrueCarryWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<CarryAccrualResult> response = apiInstance.AccrueCarryWithHttpInfo(scope, code, carryAccrualRequest, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="acknowledgetaxlatechanges"></a>
## AcknowledgeTaxLateChanges

> TaxLateChangeImpact AcknowledgeTaxLateChanges(string scope, string code, TaxLateChangeAcknowledgementRequest taxLateChangeAcknowledgementRequest)

[EARLY ACCESS] AcknowledgeTaxLateChanges: [EARLY ACCESS] AcknowledgeTaxLateChanges: Acknowledge the changes made to a tax period after its tax return went Final.

Records that the user of the request has seen and accepts the late changes to a tax period as they stand now, with the reason given. Nothing is posted or held: the ledger of the Tax NAV type books its corrections whether or not the late changes are acknowledged. The request carries the impactDigest of the impact that was read with GetTaxLateChangeImpact. It is refused when the return is not Final, when the period has no late changes, and when the impactDigest is not that of the late changes as they stand now, because the period's records have changed since the impact was read: read the impact again and acknowledge what it shows. The impact is returned with acknowledged true and the acknowledgement added to its acknowledgements. Acknowledging the same late changes again, as the same user and for the same reason, records nothing more. When the period's records change again the digest changes, acknowledged goes back to false and the earlier acknowledgements stay on the record. Each acknowledgement is also a row of ListTaxLateChanges and of ListTaxChanges, at the level Acknowledgement.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var taxLateChangeAcknowledgementRequest = new TaxLateChangeAcknowledgementRequest(); // TaxLateChangeAcknowledgementRequest
TaxLateChangeImpact result = apiInstance.AcknowledgeTaxLateChanges(scope, code, taxLateChangeAcknowledgementRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **taxLateChangeAcknowledgementRequest** | [TaxLateChangeAcknowledgementRequest](../Model/TaxLateChangeAcknowledgementRequest.md) | body | **required** | The tax period, the digest of the impact that was read and the reason the late changes are accepted. |

### Return type

[TaxLateChangeImpact](../Model/TaxLateChangeImpact.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The impact of the late changes to the tax period, with the acknowledgement on it. |  -  |
| **400** | The details of the input related failure |  -  |
| **409** | The impactDigest is not that of the late changes as they stand now. |  -  |
| **422** | The acknowledgements stored for the tax period cannot be read. |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the AcknowledgeTaxLateChangesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxLateChangeImpact> response = apiInstance.AcknowledgeTaxLateChangesWithHttpInfo(scope, code, taxLateChangeAcknowledgementRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="addallocationgroups"></a>
## AddAllocationGroups

> Fund AddAllocationGroups(string scope, string code, List<AllocationGroupDefinition> allocationGroupDefinition)

[EARLY ACCESS] AddAllocationGroups: Add Allocation Groups to a Fund.

Add the given Allocation Group definitions to the Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var allocationGroupDefinition = new List<AllocationGroupDefinition>(); // List<AllocationGroupDefinition>
Fund result = apiInstance.AddAllocationGroups(scope, code, allocationGroupDefinition);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **allocationGroupDefinition** | [List&lt;AllocationGroupDefinition&gt;](../Model/AllocationGroupDefinition.md) | body | **required** | The definitions of the Allocation Groups to add to the Fund. |

### Return type

[Fund](../Model/Fund.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated Fund with the added Allocation Groups. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the AddAllocationGroupsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Fund> response = apiInstance.AddAllocationGroupsWithHttpInfo(scope, code, allocationGroupDefinition);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="addseries"></a>
## AddSeries

> Fund AddSeries(string scope, string code, List<SeriesDefinitionRequest> seriesDefinitionRequest)

[EARLY ACCESS] AddSeries: Add Series to a Fund.

Add the given Series definitions to the specified Share Classes of the Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var seriesDefinitionRequest = new List<SeriesDefinitionRequest>(); // List<SeriesDefinitionRequest>
Fund result = apiInstance.AddSeries(scope, code, seriesDefinitionRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **seriesDefinitionRequest** | [List&lt;SeriesDefinitionRequest&gt;](../Model/SeriesDefinitionRequest.md) | body | **required** | The definitions of the Series to add. |

### Return type

[Fund](../Model/Fund.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated Fund with the added Series. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the AddSeriesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Fund> response = apiInstance.AddSeriesWithHttpInfo(scope, code, seriesDefinitionRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="addshareclasses"></a>
## AddShareClasses

> Fund AddShareClasses(string scope, string code, List<ShareClassDefinition> shareClassDefinition)

[EXPERIMENTAL] AddShareClasses: Add ShareClasses to a Fund.

Add new ShareClass definitions to the Fund. All requested ShareClassShortCodes must be new;  to update existing share classes use PatchFund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var shareClassDefinition = new List<ShareClassDefinition>(); // List<ShareClassDefinition>
Fund result = apiInstance.AddShareClasses(scope, code, shareClassDefinition);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **shareClassDefinition** | [List&lt;ShareClassDefinition&gt;](../Model/ShareClassDefinition.md) | body | **required** | The definitions of the ShareClasses to add to the Fund. |

### Return type

[Fund](../Model/Fund.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated Fund with the added ShareClasses. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the AddShareClassesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Fund> response = apiInstance.AddShareClassesWithHttpInfo(scope, code, shareClassDefinition);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="advancetaxreturn"></a>
## AdvanceTaxReturn

> TaxReturnResponse AdvanceTaxReturn(string scope, string code, TaxReturnTransitionRequest taxReturnTransitionRequest, DateTimeOrCutLabel? effectiveAt = null, string? taxPeriod = null)

[EARLY ACCESS] AdvanceTaxReturn: [EARLY ACCESS] AdvanceTaxReturn: Advance the tax return one workflow step.

Moves the return from Draft to Prepared, Prepared to Reviewed, Reviewed to SignedOff or SignedOff to Final. Advancing past Reviewed requires the tax records to be in sync with the ledger. Each step is recorded with the supplied reason.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var taxReturnTransitionRequest = new TaxReturnTransitionRequest(); // TaxReturnTransitionRequest
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var taxPeriod = "taxPeriod_example";  // string? (optional)
TaxReturnResponse result = apiInstance.AdvanceTaxReturn(scope, code, taxReturnTransitionRequest, effectiveAt, taxPeriod);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **taxReturnTransitionRequest** | [TaxReturnTransitionRequest](../Model/TaxReturnTransitionRequest.md) | body | **required** | The reason for advancing the return. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label that selects the accounting period. Defaults to the current LUSID system datetime if not specified. |
| **taxPeriod** | **string?** | query | optional | An optional accounting period label that overrides the period selected by effectiveAt. |

### Return type

[TaxReturnResponse](../Model/TaxReturnResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The tax return after the transition. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the AdvanceTaxReturnWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxReturnResponse> response = apiInstance.AdvanceTaxReturnWithHttpInfo(scope, code, taxReturnTransitionRequest, effectiveAt, taxPeriod);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="approvetaxprovision"></a>
## ApproveTaxProvision

> TaxProvision ApproveTaxProvision(string scope, string code, string diaryEntryCode, string? navTypeCode = null)

[EARLY ACCESS] ApproveTaxProvision: [EARLY ACCESS] ApproveTaxProvision: Approve the deferred-tax provision of a Valuation Point.

Moves the Valuation Point's deferred-tax provision from Estimate to Approved, stores it as the official  document and books the movement since the previous approved Valuation Point as an accrual on the Fund.  Approving an already approved provision fails. Until tax elections can be configured on the Fund every  provision is struck under the default elections: a 20% rate, indexation allowance applied and losses carried  forward.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var diaryEntryCode = "diaryEntryCode_example";  // string
var navTypeCode = "navTypeCode_example";  // string? (optional)
TaxProvision result = apiInstance.ApproveTaxProvision(scope, code, diaryEntryCode, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **diaryEntryCode** | **string** | path | **required** | The Diary Entry code of the Valuation Point whose provision is approved. |
| **navTypeCode** | **string?** | query | optional | When provided, approves the provision of the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[TaxProvision](../Model/TaxProvision.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The approved deferred-tax provision |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ApproveTaxProvisionWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxProvision> response = apiInstance.ApproveTaxProvisionWithHttpInfo(scope, code, diaryEntryCode, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="calculatemanagementfees"></a>
## CalculateManagementFees

> ManagementFeeResult CalculateManagementFees(string scope, string code, ManagementFeeRequest managementFeeRequest, DateTimeOffset? asAt = null)

[EARLY ACCESS] CalculateManagementFees: [EXPERIMENTAL] CalculateManagementFees: Calculate the management fee per partner for a period.

Charge the Fund's management fee on each partner's capital base for the period, net of any fee income offsets,  and book the net fee unless the request asks only for the calculation.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var managementFeeRequest = new ManagementFeeRequest(); // ManagementFeeRequest
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
ManagementFeeResult result = apiInstance.CalculateManagementFees(scope, code, managementFeeRequest, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **managementFeeRequest** | [ManagementFeeRequest](../Model/ManagementFeeRequest.md) | body | **required** | The fee period, basis and offsets. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the Fund. Defaults to return the latest version if not specified. |

### Return type

[ManagementFeeResult](../Model/ManagementFeeResult.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The management fee per partner. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the CalculateManagementFeesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ManagementFeeResult> response = apiInstance.CalculateManagementFeesWithHttpInfo(scope, code, managementFeeRequest, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="canceladjustholdingsforfund"></a>
## CancelAdjustHoldingsForFund

> DeletedEntityResponse CancelAdjustHoldingsForFund(string scope, string code, DateTimeOrCutLabel effectiveAt, string? navTypeCode = null)

[EXPERIMENTAL] CancelAdjustHoldingsForFund: Cancel adjust holdings for Fund

Cancel all previous holding adjustments made on the derived portfolio a Fund maintains for a NAV type  at a specified effective datetime.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel
var navTypeCode = "navTypeCode_example";  // string? (optional)
DeletedEntityResponse result = apiInstance.CancelAdjustHoldingsForFund(scope, code, effectiveAt, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel** | query | **required** | The effective datetime or cut label at which the holding adjustments should be undone. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[DeletedEntityResponse](../Model/DeletedEntityResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The datetime that the holding adjustments were cancelled |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the CancelAdjustHoldingsForFundWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DeletedEntityResponse> response = apiInstance.CancelAdjustHoldingsForFundWithHttpInfo(scope, code, effectiveAt, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="checkpartnershiptransactiontypes"></a>
## CheckPartnershipTransactionTypes

> PartnershipTypeCheckResult CheckPartnershipTransactionTypes(string scope, string code, DateTimeOffset? asAt = null)

[EARLY ACCESS] CheckPartnershipTransactionTypes: [EXPERIMENTAL] CheckPartnershipTransactionTypes: Check the Fund's transaction types against its partnership configuration pack.

Resolve every transaction type the Fund's portfolios book with, through their transaction type scope and each  source in it, and compare the register balance deltas each type's movements carry against the type contract of  the Fund's partnership configuration pack. A type whose deltas are not its contract, counted with repeats, is  returned as a difference with the deltas expected and the deltas carried; a Fund whose types all match has the  status Ok and no differences. A type the contract names, or that moves a register balance, whose movements book  through a side the Fund's transaction type scope does not define is a difference too, naming the missing sides.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
PartnershipTypeCheckResult result = apiInstance.CheckPartnershipTransactionTypes(scope, code, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the Fund and its transaction types. Defaults to return the latest version if not specified. |

### Return type

[PartnershipTypeCheckResult](../Model/PartnershipTypeCheckResult.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The outcome of checking the Fund&#39;s transaction types against its pack. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the CheckPartnershipTransactionTypesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PartnershipTypeCheckResult> response = apiInstance.CheckPartnershipTransactionTypesWithHttpInfo(scope, code, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="createfacility"></a>
## CreateFacility

> Facility CreateFacility(string scope, string code, FacilityRequest facilityRequest)

[EARLY ACCESS] CreateFacility: [EARLY ACCESS] CreateFacility: Create a Facility.

Create the given Facility against a Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var facilityRequest = new FacilityRequest(); // FacilityRequest
Facility result = apiInstance.CreateFacility(scope, code, facilityRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **facilityRequest** | [FacilityRequest](../Model/FacilityRequest.md) | body | **required** | The Facility to create. |

### Return type

[Facility](../Model/Facility.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | The newly created Facility. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the CreateFacilityWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Facility> response = apiInstance.CreateFacilityWithHttpInfo(scope, code, facilityRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="createfee"></a>
## CreateFee

> Fee CreateFee(string scope, string code, FeeRequest feeRequest, string? navTypeCode = null)

[EARLY ACCESS] CreateFee: Create a Fee.

Create the given Fee.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var feeRequest = new FeeRequest(); // FeeRequest
var navTypeCode = "navTypeCode_example";  // string? (optional)
Fee result = apiInstance.CreateFee(scope, code, feeRequest, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **feeRequest** | [FeeRequest](../Model/FeeRequest.md) | body | **required** | The Fee to create. |
| **navTypeCode** | **string?** | query | optional | When provided, creates the Fee against the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[Fee](../Model/Fee.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | The newly created Fee. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the CreateFeeWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Fee> response = apiInstance.CreateFeeWithHttpInfo(scope, code, feeRequest, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="createfund"></a>
## CreateFund

> Fund CreateFund(string scope, FundRequest fundRequest)

[EARLY ACCESS] CreateFund: Create a Fund.

Create the given Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var fundRequest = new FundRequest(); // FundRequest
Fund result = apiInstance.CreateFund(scope, fundRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **fundRequest** | [FundRequest](../Model/FundRequest.md) | body | **required** | The definition of the Fund. |

### Return type

[Fund](../Model/Fund.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | The newly created Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the CreateFundWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Fund> response = apiInstance.CreateFundWithHttpInfo(scope, fundRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="createfundv2"></a>
## CreateFundV2

> Fund CreateFundV2(string scope, FundDefinitionRequest fundDefinitionRequest)

[EARLY ACCESS] CreateFundV2: Create a Fund V2 (Preview).

Create the given V2 Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var fundDefinitionRequest = new FundDefinitionRequest(); // FundDefinitionRequest
Fund result = apiInstance.CreateFundV2(scope, fundDefinitionRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **fundDefinitionRequest** | [FundDefinitionRequest](../Model/FundDefinitionRequest.md) | body | **required** | The definition of the Fund. |

### Return type

[Fund](../Model/Fund.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | The newly created Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the CreateFundV2WithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Fund> response = apiInstance.CreateFundV2WithHttpInfo(scope, fundDefinitionRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="createpartnerallocationtable"></a>
## CreatePartnerAllocationTable

> PartnerAllocationTable CreatePartnerAllocationTable(string scope, string code, PartnerAllocationTableRequest partnerAllocationTableRequest)

[EARLY ACCESS] CreatePartnerAllocationTable: [EXPERIMENTAL] CreatePartnerAllocationTable: Supply a partner allocation table for a period of the Fund.

Store the amounts of one period's profit and loss that each investor record takes exactly, bucket by bucket.  The table is created a Draft at version 1, and is identified by the scope of the Fund and the code in the  request. A Fund has one table for a period, so a second table for the same period is refused. Nothing is  allocated or booked.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var partnerAllocationTableRequest = new PartnerAllocationTableRequest(); // PartnerAllocationTableRequest
PartnerAllocationTable result = apiInstance.CreatePartnerAllocationTable(scope, code, partnerAllocationTableRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **partnerAllocationTableRequest** | [PartnerAllocationTableRequest](../Model/PartnerAllocationTableRequest.md) | body | **required** | The table: its code, its period, its declarations of completeness and its rows. |

### Return type

[PartnerAllocationTable](../Model/PartnerAllocationTable.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | The newly created partner allocation table. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the CreatePartnerAllocationTableWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PartnerAllocationTable> response = apiInstance.CreatePartnerAllocationTableWithHttpInfo(scope, code, partnerAllocationTableRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="createvaluationpoint"></a>
## CreateValuationPoint

> ValuationPoint CreateValuationPoint(string scope, string code, CreateValuationPointRequest createValuationPointRequest, string? navTypeCode = null)

[EARLY ACCESS] CreateValuationPoint: Create a Valuation Point.

Insert the estimate Valuation Point.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var createValuationPointRequest = new CreateValuationPointRequest(); // CreateValuationPointRequest
var navTypeCode = "navTypeCode_example";  // string? (optional)
ValuationPoint result = apiInstance.CreateValuationPoint(scope, code, createValuationPointRequest, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **createValuationPointRequest** | [CreateValuationPointRequest](../Model/CreateValuationPointRequest.md) | body | **required** | The Valuation Point Estimate definition to create. |
| **navTypeCode** | **string?** | query | optional | When provided, creates the Valuation Point against the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[ValuationPoint](../Model/ValuationPoint.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The created estimated Valuation Point |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the CreateValuationPointWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ValuationPoint> response = apiInstance.CreateValuationPointWithHttpInfo(scope, code, createValuationPointRequest, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="deactivatenavtypes"></a>
## DeactivateNavTypes

> Fund DeactivateNavTypes(string scope, string code, List<string> requestBody, string? deleteMode = null)

[EARLY ACCESS] DeactivateNavTypes: Deactivate NAV types on a Fund.

Deactivate the given NAV types on the Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var requestBody = new List<string>(); // List<string>
var deleteMode = "Soft";  // string? (optional)
Fund result = apiInstance.DeactivateNavTypes(scope, code, requestBody, deleteMode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **requestBody** | [List&lt;string&gt;](../Model/string.md) | body | **required** | The codes of the nav types to be deactivated. |
| **deleteMode** | **string?** | query | optional | The delete mode to use. Default value: Soft. Available values: Soft, Hard. |

### Return type

[Fund](../Model/Fund.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated Fund with the specified NAV types deactivated. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DeactivateNavTypesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Fund> response = apiInstance.DeactivateNavTypesWithHttpInfo(scope, code, requestBody, deleteMode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="deletebookmark"></a>
## DeleteBookmark

> DeletedEntityResponse DeleteBookmark(string scope, string code, string bookmarkCode, string? navTypeCode = null)

[EARLY ACCESS] DeleteBookmark: Delete a Bookmark.

Deletes the given Bookmark.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var bookmarkCode = "bookmarkCode_example";  // string
var navTypeCode = "navTypeCode_example";  // string? (optional)
DeletedEntityResponse result = apiInstance.DeleteBookmark(scope, code, bookmarkCode, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **bookmarkCode** | **string** | path | **required** | The bookmark code for the bookmark to be deleted. |
| **navTypeCode** | **string?** | query | optional | When provided, deletes the Bookmark against the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[DeletedEntityResponse](../Model/DeletedEntityResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The datetime that the Bookmark was deleted |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DeleteBookmarkWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DeletedEntityResponse> response = apiInstance.DeleteBookmarkWithHttpInfo(scope, code, bookmarkCode, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="deletefacility"></a>
## DeleteFacility

> DeletedEntityResponse DeleteFacility(string scope, string code, string facilityCode)

[EARLY ACCESS] DeleteFacility: [EARLY ACCESS] DeleteFacility: Delete a Facility.

Delete the given Facility.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var facilityCode = "facilityCode_example";  // string
DeletedEntityResponse result = apiInstance.DeleteFacility(scope, code, facilityCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **facilityCode** | **string** | path | **required** | The code of the Facility to be deleted. |

### Return type

[DeletedEntityResponse](../Model/DeletedEntityResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The datetime that the Facility was deleted |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DeleteFacilityWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DeletedEntityResponse> response = apiInstance.DeleteFacilityWithHttpInfo(scope, code, facilityCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="deletefee"></a>
## DeleteFee

> DeletedEntityResponse DeleteFee(string scope, string code, string feeCode)

[EARLY ACCESS] DeleteFee: Delete a Fee.

Delete the given Fee.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var feeCode = "feeCode_example";  // string
DeletedEntityResponse result = apiInstance.DeleteFee(scope, code, feeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **feeCode** | **string** | path | **required** | The code of the Fee to be deleted. |

### Return type

[DeletedEntityResponse](../Model/DeletedEntityResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The datetime that the Fee was deleted |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DeleteFeeWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DeletedEntityResponse> response = apiInstance.DeleteFeeWithHttpInfo(scope, code, feeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="deletefund"></a>
## DeleteFund

> DeletedEntityResponse DeleteFund(string scope, string code)

[EARLY ACCESS] DeleteFund: Delete a Fund.

Delete the given Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
DeletedEntityResponse result = apiInstance.DeleteFund(scope, code);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund to be deleted. |
| **code** | **string** | path | **required** | The code of the Fund to be deleted. Together with the scope this uniquely identifies the Fund. |

### Return type

[DeletedEntityResponse](../Model/DeletedEntityResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The datetime that the Fund was deleted |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DeleteFundWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DeletedEntityResponse> response = apiInstance.DeleteFundWithHttpInfo(scope, code);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="deletenavactivityadjustments"></a>
## DeleteNavActivityAdjustments

> DeletedEntityResponse DeleteNavActivityAdjustments(string scope, string code, string valuationPointCode, List<NavActivityAdjustmentResponse> navActivityAdjustmentResponse, string? navTypeCode = null, string? valuationPointCodeVariant = null)

[EARLY ACCESS] DeleteNavActivityAdjustments: Delete Nav activity adjustments.

Delete Nav activity adjustments on a Valuation Point.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointCode = "valuationPointCode_example";  // string
var navActivityAdjustmentResponse = new List<NavActivityAdjustmentResponse>(); // List<NavActivityAdjustmentResponse>
var navTypeCode = "navTypeCode_example";  // string? (optional)
var valuationPointCodeVariant = "valuationPointCodeVariant_example";  // string? (optional)
DeletedEntityResponse result = apiInstance.DeleteNavActivityAdjustments(scope, code, valuationPointCode, navActivityAdjustmentResponse, navTypeCode, valuationPointCodeVariant);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope is the unique identifier for the given Fund. |
| **valuationPointCode** | **string** | query | **required** | The valuation point Code to delete the adjustment from |
| **navActivityAdjustmentResponse** | [List&lt;NavActivityAdjustmentResponse&gt;](../Model/NavActivityAdjustmentResponse.md) | body | **required** | The request describing the Nav activity adjustments to delete from a specific valuation point and nav type |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **valuationPointCodeVariant** | **string?** | query | optional | The variant of the valuation point used in the request. Together with the valuation point code marks the unique branch for the NavType. |

### Return type

[DeletedEntityResponse](../Model/DeletedEntityResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The datetime that the Nav activity adjustments were deleted |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DeleteNavActivityAdjustmentsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DeletedEntityResponse> response = apiInstance.DeleteNavActivityAdjustmentsWithHttpInfo(scope, code, valuationPointCode, navActivityAdjustmentResponse, navTypeCode, valuationPointCodeVariant);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="deletepartnerallocationtable"></a>
## DeletePartnerAllocationTable

> DeletedEntityResponse DeletePartnerAllocationTable(string scope, string code, string tableCode)

[EARLY ACCESS] DeletePartnerAllocationTable: [EXPERIMENTAL] DeletePartnerAllocationTable: Delete a partner allocation table.

Delete a table that is a Draft, Computed or Reversed. A table that is booked is not deleted.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var tableCode = "tableCode_example";  // string
DeletedEntityResponse result = apiInstance.DeletePartnerAllocationTable(scope, code, tableCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **tableCode** | **string** | path | **required** | The code of the partner allocation table. |

### Return type

[DeletedEntityResponse](../Model/DeletedEntityResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The datetime that the partner allocation table was deleted. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DeletePartnerAllocationTableWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DeletedEntityResponse> response = apiInstance.DeletePartnerAllocationTableWithHttpInfo(scope, code, tableCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="deleteseries"></a>
## DeleteSeries

> DeletedEntityResponse DeleteSeries(string scope, string code, string shareClassCode, string seriesIdentifier)

[EARLY ACCESS] DeleteSeries: [EARLY ACCESS] DeleteSeries: Remove a Series from a Share Class of a Fund.

Removes the Series from the Share Class. A Series that still has units in issue cannot be removed.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var shareClassCode = "shareClassCode_example";  // string
var seriesIdentifier = "seriesIdentifier_example";  // string
DeletedEntityResponse result = apiInstance.DeleteSeries(scope, code, shareClassCode, seriesIdentifier);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **shareClassCode** | **string** | path | **required** | The short code of the Share Class the Series belongs to. |
| **seriesIdentifier** | **string** | path | **required** | The identifier of the Series to remove. |

### Return type

[DeletedEntityResponse](../Model/DeletedEntityResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The datetime that the Series was removed. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DeleteSeriesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DeletedEntityResponse> response = apiInstance.DeleteSeriesWithHttpInfo(scope, code, shareClassCode, seriesIdentifier);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="deletetaxcostrecord"></a>
## DeleteTaxCostRecord

> DeletedEntityResponse DeleteTaxCostRecord(string scope, string code, string taxCostRecordCode)

[EXPERIMENTAL] DeleteTaxCostRecord: [EXPERIMENTAL] DeleteTaxCostRecord: Delete a Tax Cost Record.

Delete the given Tax Cost Record.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var taxCostRecordCode = "taxCostRecordCode_example";  // string
DeletedEntityResponse result = apiInstance.DeleteTaxCostRecord(scope, code, taxCostRecordCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **taxCostRecordCode** | **string** | path | **required** | The code of the Tax Cost Record to be deleted. |

### Return type

[DeletedEntityResponse](../Model/DeletedEntityResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The datetime that the Tax Cost Record was deleted |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DeleteTaxCostRecordWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DeletedEntityResponse> response = apiInstance.DeleteTaxCostRecordWithHttpInfo(scope, code, taxCostRecordCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="deletevaluationpoint"></a>
## DeleteValuationPoint

> DeletedEntityResponse DeleteValuationPoint(string scope, string code, string diaryEntryCode, string? diaryEntryCodeVariant = null, string? navTypeCode = null)

[EARLY ACCESS] DeleteValuationPoint: Delete a Valuation Point.

Deletes the given Valuation Point.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var diaryEntryCode = "diaryEntryCode_example";  // string
var diaryEntryCodeVariant = "diaryEntryCodeVariant_example";  // string? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
DeletedEntityResponse result = apiInstance.DeleteValuationPoint(scope, code, diaryEntryCode, diaryEntryCodeVariant, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **diaryEntryCode** | **string** | path | **required** | The diary entry code for the valuation Point to be deleted. |
| **diaryEntryCodeVariant** | **string?** | query | optional | The variant of the valuation point used in the request. Together with the valuation point code marks the unique branch for the NavType. This is working only for the Estimates. |
| **navTypeCode** | **string?** | query | optional | When provided, deletes the Valuation Point against the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[DeletedEntityResponse](../Model/DeletedEntityResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The datetime that the Valuation Point was deleted |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DeleteValuationPointWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DeletedEntityResponse> response = apiInstance.DeleteValuationPointWithHttpInfo(scope, code, diaryEntryCode, diaryEntryCodeVariant, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="diffpartnerstatement"></a>
## DiffPartnerStatement

> PartnerStatementDiff DiffPartnerStatement(string scope, string code, string investorRecordId, string statementId, string against)

[EARLY ACCESS] DiffPartnerStatement: [EXPERIMENTAL] DiffPartnerStatement: Compare two of a partner's statements.

Compare a partner's statement against another produced for the same partner, figure by figure.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var investorRecordId = "investorRecordId_example";  // string
var statementId = "statementId_example";  // string
var against = "against_example";  // string
PartnerStatementDiff result = apiInstance.DiffPartnerStatement(scope, code, investorRecordId, statementId, against);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **investorRecordId** | **string** | path | **required** | The investor record the statements are for. |
| **statementId** | **string** | path | **required** | The identifier of the statement to compare. |
| **against** | **string** | query | **required** | The identifier of the statement to compare against. |

### Return type

[PartnerStatementDiff](../Model/PartnerStatementDiff.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The figures that differ between the two statements. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DiffPartnerStatementWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PartnerStatementDiff> response = apiInstance.DiffPartnerStatementWithHttpInfo(scope, code, investorRecordId, statementId, against);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="dryrunpartnerallocationtable"></a>
## DryRunPartnerAllocationTable

> PartnerAllocationTableDryRunResult DryRunPartnerAllocationTable(string scope, string code, string tableCode, string? navTypeCode = null)

[EARLY ACCESS] DryRunPartnerAllocationTable: [EXPERIMENTAL] DryRunPartnerAllocationTable: Dry-run a partner allocation table.

Allocate the table's period with each of its rows taken exactly and the rest of each pool shared across the  other partners, and say what became of each bucket the table holds. Nothing is booked. A table whose dry run  passes is marked Computed; a dry run that is refused leaves the table as it is.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var tableCode = "tableCode_example";  // string
var navTypeCode = "navTypeCode_example";  // string? (optional)
PartnerAllocationTableDryRunResult result = apiInstance.DryRunPartnerAllocationTable(scope, code, tableCode, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **tableCode** | **string** | path | **required** | The code of the partner allocation table. |
| **navTypeCode** | **string?** | query | optional | The NAV type to allocate under. Defaults to the Fund&#39;s primary NAV type. |

### Return type

[PartnerAllocationTableDryRunResult](../Model/PartnerAllocationTableDryRunResult.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The dry run of the partner allocation table. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the DryRunPartnerAllocationTableWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PartnerAllocationTableDryRunResult> response = apiInstance.DryRunPartnerAllocationTableWithHttpInfo(scope, code, tableCode, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="finalisecandidatevaluationpoint"></a>
## FinaliseCandidateValuationPoint

> ValuationPointDataResponse FinaliseCandidateValuationPoint(string scope, string code, ValuationPointDataRequest valuationPointDataRequest, string? navTypeCode = null)

[EARLY ACCESS] FinaliseCandidateValuationPoint: Finalise a Candidate Valuation Point.

Moves a 'Candidate' status Valuation Point to status 'Final'.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointDataRequest = new ValuationPointDataRequest(); // ValuationPointDataRequest
var navTypeCode = "navTypeCode_example";  // string? (optional)
ValuationPointDataResponse result = apiInstance.FinaliseCandidateValuationPoint(scope, code, valuationPointDataRequest, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **valuationPointDataRequest** | [ValuationPointDataRequest](../Model/ValuationPointDataRequest.md) | body | **required** | The details of the Valuation Point to mark as final. |
| **navTypeCode** | **string?** | query | optional | When provided, finalises the Valuation Point of the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[ValuationPointDataResponse](../Model/ValuationPointDataResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated Valuation Point response as a result of it be marked as Final. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the FinaliseCandidateValuationPointWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ValuationPointDataResponse> response = apiInstance.FinaliseCandidateValuationPointWithHttpInfo(scope, code, valuationPointDataRequest, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="geta2bdataforfund"></a>
## GetA2BDataForFund

> VersionedResourceListOfFundA2BDataRecord GetA2BDataForFund(string scope, string code, ValuationPointDataQueryParameters valuationPointDataQueryParameters, string? navTypeCode = null, DateTimeOffset? asAt = null, string? filter = null, List<string>? propertyKeys = null)

[EARLY ACCESS] GetA2BDataForFund: Get A2B data for a Fund.

Get the A2B data for transaction portfolios in a specified Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointDataQueryParameters = new ValuationPointDataQueryParameters(); // ValuationPointDataQueryParameters
var navTypeCode = "navTypeCode_example";  // string? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var filter = "filter_example";  // string? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
VersionedResourceListOfFundA2BDataRecord result = apiInstance.GetA2BDataForFund(scope, code, valuationPointDataQueryParameters, navTypeCode, asAt, filter, propertyKeys);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **valuationPointDataQueryParameters** | [ValuationPointDataQueryParameters](../Model/ValuationPointDataQueryParameters.md) | body | **required** | The arguments to use for querying the A2B data. This includes start and end dates. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to resolve the fund and the timeline. Defaults              to return the latest version if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the result set. Read more about filtering results from LUSID here https://support.lusid.com/filtering-results-from-lusid. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the \&quot;Instrument\&quot; domain to decorate onto              the A2B data. These take the format {domain}/{scope}/{code} e.g. \&quot;Instrument/system/Name\&quot;. |

### Return type

[VersionedResourceListOfFundA2BDataRecord](../Model/VersionedResourceListOfFundA2BDataRecord.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The A2B data for transaction portfolios in a Fund |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetA2BDataForFundWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<VersionedResourceListOfFundA2BDataRecord> response = apiInstance.GetA2BDataForFundWithHttpInfo(scope, code, valuationPointDataQueryParameters, navTypeCode, asAt, filter, propertyKeys);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="geta2bmovementsforfund"></a>
## GetA2BMovementsForFund

> VersionedResourceListOfFundA2BMovementRecord GetA2BMovementsForFund(string scope, string code, ValuationPointDataQueryParameters valuationPointDataQueryParameters, string? navTypeCode = null, DateTimeOffset? asAt = null, string? filter = null, List<string>? propertyKeys = null)

[EARLY ACCESS] GetA2BMovementsForFund: Get A2B movements for transaction portfolios in a Fund.

Get the A2B movement records of transaction portfolios in a specified Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointDataQueryParameters = new ValuationPointDataQueryParameters(); // ValuationPointDataQueryParameters
var navTypeCode = "navTypeCode_example";  // string? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var filter = "filter_example";  // string? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
VersionedResourceListOfFundA2BMovementRecord result = apiInstance.GetA2BMovementsForFund(scope, code, valuationPointDataQueryParameters, navTypeCode, asAt, filter, propertyKeys);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **valuationPointDataQueryParameters** | [ValuationPointDataQueryParameters](../Model/ValuationPointDataQueryParameters.md) | body | **required** | The arguments to use for querying the A2B movements. This includes start and end dates. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to resolve the fund and the timeline. Defaults              to return the latest version if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the result set. Read more about filtering results from LUSID here https://support.lusid.com/filtering-results-from-lusid. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the \&quot;Instrument\&quot; domain to decorate onto              the A2B movements. These take the format {domain}/{scope}/{code} e.g. \&quot;Instrument/system/Name\&quot;. |

### Return type

[VersionedResourceListOfFundA2BMovementRecord](../Model/VersionedResourceListOfFundA2BMovementRecord.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The A2B movement records of transaction portfolios for a Fund |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetA2BMovementsForFundWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<VersionedResourceListOfFundA2BMovementRecord> response = apiInstance.GetA2BMovementsForFundWithHttpInfo(scope, code, valuationPointDataQueryParameters, navTypeCode, asAt, filter, propertyKeys);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getfacility"></a>
## GetFacility

> Facility GetFacility(string scope, string code, string facilityCode, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetFacility: [EARLY ACCESS] GetFacility: Get a Facility for a specified Fund.

Retrieve a Facility for a specified Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var facilityCode = "facilityCode_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
Facility result = apiInstance.GetFacility(scope, code, facilityCode, effectiveAt, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **facilityCode** | **string** | path | **required** | The code of the Facility. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to retrieve the Facility. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the Facility. Defaults to returning the latest version of the Facility if not specified. |

### Return type

[Facility](../Model/Facility.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested Facility definition. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetFacilityWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Facility> response = apiInstance.GetFacilityWithHttpInfo(scope, code, facilityCode, effectiveAt, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getfee"></a>
## GetFee

> Fee GetFee(string scope, string code, string feeCode, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, List<string>? propertyKeys = null)

[EARLY ACCESS] GetFee: Get a Fee for a specified Fund.

Retrieve a fee for a specified Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var feeCode = "feeCode_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
Fee result = apiInstance.GetFee(scope, code, feeCode, effectiveAt, asAt, propertyKeys);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **feeCode** | **string** | path | **required** | The code of the Fee. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to retrieve the Fee properties. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the Fee. Defaults to returning the latest version of the Fee if not specified. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the &#39;Fee&#39; domain to decorate onto the Fee.              These must take the format {domain}/{scope}/{code}, for example &#39;Fee/Account/Id&#39;. If no properties are specified, then no properties will be returned. |

### Return type

[Fee](../Model/Fee.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested Fee definition. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetFeeWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Fee> response = apiInstance.GetFeeWithHttpInfo(scope, code, feeCode, effectiveAt, asAt, propertyKeys);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getfeeproperties"></a>
## GetFeeProperties

> FeeProperties GetFeeProperties(string scope, string code, string feeCode, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetFeeProperties: Get Fee properties.

Get all the properties of a single fee.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var feeCode = "feeCode_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
FeeProperties result = apiInstance.GetFeeProperties(scope, code, feeCode, effectiveAt, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **feeCode** | **string** | path | **required** | The code of the Fee to get the properties for. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to list the Fee&#39;s properties. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to list the Fee&#39;s properties. Defaults to return the latest version of each property if not specified. |

### Return type

[FeeProperties](../Model/FeeProperties.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The properties of the specified fee |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetFeePropertiesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<FeeProperties> response = apiInstance.GetFeePropertiesWithHttpInfo(scope, code, feeCode, effectiveAt, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getfund"></a>
## GetFund

> Fund GetFund(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, List<string>? propertyKeys = null)

[EARLY ACCESS] GetFund: Get a Fund.

Retrieve the definition of a particular Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
Fund result = apiInstance.GetFund(scope, code, effectiveAt, asAt, propertyKeys);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to retrieve the Fund properties. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the Fund definition. Defaults to returning the latest version of the Fund definition if not specified. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the &#39;Fund&#39; domain to decorate onto the Fund.              These must take the format {domain}/{scope}/{code}, for example &#39;Fund/Manager/Id&#39;. If no properties are specified, then no properties will be returned. |

### Return type

[Fund](../Model/Fund.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested Fund definition. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetFundWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Fund> response = apiInstance.GetFundWithHttpInfo(scope, code, effectiveAt, asAt, propertyKeys);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getfundperformance"></a>
## GetFundPerformance

> PartnerPerformance GetFundPerformance(string scope, string code, string? navTypeCode = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetFundPerformance: [EARLY ACCESS] GetFundPerformance: Get a fund's performance measures over all its partners.

The fund's PIC, DPI, RVPI, TVPI and net IRR built from the capital activity of every partner on the  register, open or closed, with the same optional with- and without-facility views as the partner read.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var navTypeCode = "navTypeCode_example";  // string? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
PartnerPerformance result = apiInstance.GetFundPerformance(scope, code, navTypeCode, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **navTypeCode** | **string?** | query | optional | The NAV type to read the register and ledger under. Defaults to the fund&#39;s primary NAV type. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the fund. Defaults to returning the latest version if not specified. |

### Return type

[PartnerPerformance](../Model/PartnerPerformance.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The fund&#39;s performance measures over all its partners. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetFundPerformanceWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PartnerPerformance> response = apiInstance.GetFundPerformanceWithHttpInfo(scope, code, navTypeCode, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getfundproperties"></a>
## GetFundProperties

> FundProperties GetFundProperties(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetFundProperties: Get Fund properties.

Get all the properties of a single fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
FundProperties result = apiInstance.GetFundProperties(scope, code, effectiveAt, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund to list the properties for. |
| **code** | **string** | path | **required** | The code of the Fund to list the properties for. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to list the Fund&#39;s properties. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to list the Fund&#39;s properties. Defaults to return the latest version of each property if not specified. |

### Return type

[FundProperties](../Model/FundProperties.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The properties of the specified fund |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetFundPropertiesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<FundProperties> response = apiInstance.GetFundPropertiesWithHttpInfo(scope, code, effectiveAt, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getfundtaxscope"></a>
## GetFundTaxScope

> FundTaxScope GetFundTaxScope(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetFundTaxScope: [EARLY ACCESS] GetFundTaxScope: Get the UK chargeable-gains tax scope of a fund.

Returns the fund's portfolios within the UK chargeable-gains regime and the exclusions the regime's figures  apply. A fund portfolio is in scope when its own details elect the regime. A NAV type that elects the regime  puts its derived portfolio for each fund portfolio in scope, since that is where the fund accounts for the  holdings under the election.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
FundTaxScope result = apiInstance.GetFundTaxScope(scope, code, effectiveAt, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to read the tax scope. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the tax scope. Defaults to returning the latest version if not specified. |

### Return type

[FundTaxScope](../Model/FundTaxScope.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The tax scope of the requested Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetFundTaxScopeWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<FundTaxScope> response = apiInstance.GetFundTaxScopeWithHttpInfo(scope, code, effectiveAt, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getholdingcontributorsforfund"></a>
## GetHoldingContributorsForFund

> VersionedResourceListOfHoldingContributor GetHoldingContributorsForFund(string scope, string code, long holdingId, ValuationPointDataQueryParameters valuationPointDataQueryParameters, string? navTypeCode = null, bool? includeHistoric = null, string? taxLotId = null, bool? includeUnsettledMovements = null, int? limit = null, DateTimeOffset? asAt = null, string? page = null)

[EARLY ACCESS] GetHoldingContributorsForFund: Get holdings contributors for transaction portfolios in a Fund.

Get the holdings of transaction portfolios in a specified Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var holdingId = 789L;  // long
var valuationPointDataQueryParameters = new ValuationPointDataQueryParameters(); // ValuationPointDataQueryParameters
var navTypeCode = "navTypeCode_example";  // string? (optional)
var includeHistoric = false;  // bool? (optional)
var taxLotId = "taxLotId_example";  // string? (optional)
var includeUnsettledMovements = false;  // bool? (optional)
var limit = 56;  // int? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
VersionedResourceListOfHoldingContributor result = apiInstance.GetHoldingContributorsForFund(scope, code, holdingId, valuationPointDataQueryParameters, navTypeCode, includeHistoric, taxLotId, includeUnsettledMovements, limit, asAt, page);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **holdingId** | **long** | path | **required** | The unique holding identifier |
| **valuationPointDataQueryParameters** | [ValuationPointDataQueryParameters](../Model/ValuationPointDataQueryParameters.md) | body | **required** | The arguments to use for querying the holdings.This can be a date, valuationPoint or a bookmark. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **includeHistoric** | **bool?** | query | optional | If true, transactions from previously closed holdings are returned.              If false, only transactions from last time position is opened. Default: `false` |
| **taxLotId** | **string?** | query | optional | Constrains the Holding Contributors to those which contributed to the specified tax lot. |
| **includeUnsettledMovements** | **bool?** | query | optional | If true, contributing transaction which have not settled yet will also be returned. False by default Default: `false` |
| **limit** | **int?** | query | optional | When paginating, limit the number of returned results to this many. Defaults to 100 if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to build the transactions. Defaults to return the latest              version of each transaction if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing transactions from a previous call to GetHoldingContributors. |

### Return type

[VersionedResourceListOfHoldingContributor](../Model/VersionedResourceListOfHoldingContributor.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested holding contributors from the specified Fund and NavType. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetHoldingContributorsForFundWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<VersionedResourceListOfHoldingContributor> response = apiInstance.GetHoldingContributorsForFundWithHttpInfo(scope, code, holdingId, valuationPointDataQueryParameters, navTypeCode, includeHistoric, taxLotId, includeUnsettledMovements, limit, asAt, page);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getholdingsforfund"></a>
## GetHoldingsForFund

> VersionedResourceListOfPortfolioHolding GetHoldingsForFund(string scope, string code, SingleValuationPointQueryParameters singleValuationPointQueryParameters, string? navTypeCode = null, DateTimeOffset? asAt = null, string? filter = null, List<string>? propertyKeys = null, bool? byTaxlots = null, int? includeSettlementEventsAfterDays = null)

[EARLY ACCESS] GetHoldingsForFund: Get holdings for transaction portfolios in a Fund.

Get the holdings of transaction portfolios in a specified Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var singleValuationPointQueryParameters = new SingleValuationPointQueryParameters(); // SingleValuationPointQueryParameters
var navTypeCode = "navTypeCode_example";  // string? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var filter = "filter_example";  // string? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
var byTaxlots = true;  // bool? (optional)
var includeSettlementEventsAfterDays = 56;  // int? (optional)
VersionedResourceListOfPortfolioHolding result = apiInstance.GetHoldingsForFund(scope, code, singleValuationPointQueryParameters, navTypeCode, asAt, filter, propertyKeys, byTaxlots, includeSettlementEventsAfterDays);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **singleValuationPointQueryParameters** | [SingleValuationPointQueryParameters](../Model/SingleValuationPointQueryParameters.md) | body | **required** | The arguments to use for querying the holdings. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the holdings of transaction portfolios in the Fund. Defaults              to return the latest version of the holdings if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the result set. Read more about filtering results from LUSID here https://support.lusid.com/filtering-results-from-lusid. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the \&quot;Instrument\&quot;, \&quot;Holding\&quot; or \&quot;Portfolio\&quot;,\&quot;CustodianAccount\&quot; or \&quot;LegalEntity\&quot; domain to decorate onto domain to decorate onto              the holdings. These take the format {domain}/{scope}/{code} e.g. \&quot;Instrument/system/Name\&quot; or \&quot;Holding/system/Cost\&quot;. |
| **byTaxlots** | **bool?** | query | optional | Whether to expand the holdings to return the underlying tax-lots. Defaults to False. |
| **includeSettlementEventsAfterDays** | **int?** | query | optional | Number of days ahead to bring back settlements from, in relation to the specified effectiveAt. |

### Return type

[VersionedResourceListOfPortfolioHolding](../Model/VersionedResourceListOfPortfolioHolding.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The holdings of transaction portfolios for a Fund |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetHoldingsForFundWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<VersionedResourceListOfPortfolioHolding> response = apiInstance.GetHoldingsForFundWithHttpInfo(scope, code, singleValuationPointQueryParameters, navTypeCode, asAt, filter, propertyKeys, byTaxlots, includeSettlementEventsAfterDays);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getopenclosemovementreportforfund"></a>
## GetOpenCloseMovementReportForFund

> VersionedResourceListOfOpenCloseMovementRecord GetOpenCloseMovementReportForFund(string scope, string code, OpenCloseMovementQueryParameters openCloseMovementQueryParameters, string? navTypeCode = null, DateTimeOffset? asAt = null, string? filter = null)

[EARLY ACCESS] GetOpenCloseMovementReportForFund: Get the open, close and movement report for a Fund.

Get, for each instrument held by the transaction portfolios of a Fund (or each kept sub-holding key), the  net asset economic buckets at the opening and closing of a valuation point window, the period's movements  by economic bucket classified as the journal entry lines classify them, and the requested valuation  metrics and instrument properties. Signs follow the journal entry line convention.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var openCloseMovementQueryParameters = new OpenCloseMovementQueryParameters(); // OpenCloseMovementQueryParameters
var navTypeCode = "navTypeCode_example";  // string? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var filter = "filter_example";  // string? (optional)
VersionedResourceListOfOpenCloseMovementRecord result = apiInstance.GetOpenCloseMovementReportForFund(scope, code, openCloseMovementQueryParameters, navTypeCode, asAt, filter);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **openCloseMovementQueryParameters** | [OpenCloseMovementQueryParameters](../Model/OpenCloseMovementQueryParameters.md) | body | **required** | The window, the sub-holding keys to keep separate, the instrument property keys and the valuation metrics to report. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to resolve the fund and the timeline. Defaults              to return the latest version if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the result set. Read more about filtering results from LUSID here https://support.lusid.com/filtering-results-from-lusid. |

### Return type

[VersionedResourceListOfOpenCloseMovementRecord](../Model/VersionedResourceListOfOpenCloseMovementRecord.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The open, close and movement report for transaction portfolios in a Fund |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetOpenCloseMovementReportForFundWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<VersionedResourceListOfOpenCloseMovementRecord> response = apiInstance.GetOpenCloseMovementReportForFundWithHttpInfo(scope, code, openCloseMovementQueryParameters, navTypeCode, asAt, filter);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getpartnerallocationtable"></a>
## GetPartnerAllocationTable

> PartnerAllocationTable GetPartnerAllocationTable(string scope, string code, string tableCode, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetPartnerAllocationTable: [EXPERIMENTAL] GetPartnerAllocationTable: Get a partner allocation table of the Fund.

Retrieve the table with its rows, its status and its version.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var tableCode = "tableCode_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
PartnerAllocationTable result = apiInstance.GetPartnerAllocationTable(scope, code, tableCode, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **tableCode** | **string** | path | **required** | The code of the partner allocation table. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the table. Defaults to return the latest version if not specified. |

### Return type

[PartnerAllocationTable](../Model/PartnerAllocationTable.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested partner allocation table. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetPartnerAllocationTableWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PartnerAllocationTable> response = apiInstance.GetPartnerAllocationTableWithHttpInfo(scope, code, tableCode, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getpartnercapitalaccount"></a>
## GetPartnerCapitalAccount

> PartnerCapitalAccount GetPartnerCapitalAccount(string scope, string code, string irScope, string irCode, DateTimeOffset? periodStart = null, DateTimeOffset? periodEnd = null, string? navTypeCode = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetPartnerCapitalAccount: [EARLY ACCESS] GetPartnerCapitalAccount: Get a partner's capital account statement.

One partner's capital account over a period, rolled from beginning capital through contributions,  distributions, transfers, allocated income, fees, gains and carried interest to ending capital, with  quarter-, year- and inception-to-date columns. The memo block carries the commitment position. The  statement is an estimate until a final valuation point covers the period end.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var irScope = "irScope_example";  // string
var irCode = "irCode_example";  // string
var periodStart = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var periodEnd = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
PartnerCapitalAccount result = apiInstance.GetPartnerCapitalAccount(scope, code, irScope, irCode, periodStart, periodEnd, navTypeCode, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **irScope** | **string** | path | **required** | The scope of the partner&#39;s investor record. |
| **irCode** | **string** | path | **required** | The code of the partner&#39;s investor record. |
| **periodStart** | **DateTimeOffset?** | query | optional | The effective datetime the statement period opens at. Defaults to the start of the quarter containing the period end. |
| **periodEnd** | **DateTimeOffset?** | query | optional | The effective datetime the statement period closes at. Defaults to the current LUSID system datetime. |
| **navTypeCode** | **string?** | query | optional | The NAV type to read the register and ledger under. Defaults to the fund&#39;s primary NAV type. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the fund. Defaults to returning the latest version if not specified. |

### Return type

[PartnerCapitalAccount](../Model/PartnerCapitalAccount.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The partner&#39;s capital account statement over the period. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetPartnerCapitalAccountWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PartnerCapitalAccount> response = apiInstance.GetPartnerCapitalAccountWithHttpInfo(scope, code, irScope, irCode, periodStart, periodEnd, navTypeCode, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getpartnerperformance"></a>
## GetPartnerPerformance

> PartnerPerformance GetPartnerPerformance(string scope, string code, string irScope, string irCode, string? navTypeCode = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetPartnerPerformance: [EARLY ACCESS] GetPartnerPerformance: Get a partner's performance measures.

One partner's paid-in to committed (PIC), distributions to paid-in (DPI), residual value to paid-in (RVPI),  total value to paid-in (TVPI) and net IRR, together with the dated cash flows the IRR was solved from.  Where any of the partner's events were financed by a subscription facility, the measures are also given  with and without the facility, the latter re-dating facility-funded calls to the deal funding date.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var irScope = "irScope_example";  // string
var irCode = "irCode_example";  // string
var navTypeCode = "navTypeCode_example";  // string? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
PartnerPerformance result = apiInstance.GetPartnerPerformance(scope, code, irScope, irCode, navTypeCode, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **irScope** | **string** | path | **required** | The scope of the partner&#39;s investor record. |
| **irCode** | **string** | path | **required** | The code of the partner&#39;s investor record. |
| **navTypeCode** | **string?** | query | optional | The NAV type to read the register and ledger under. Defaults to the fund&#39;s primary NAV type. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the fund. Defaults to returning the latest version if not specified. |

### Return type

[PartnerPerformance](../Model/PartnerPerformance.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The partner&#39;s performance measures. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetPartnerPerformanceWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PartnerPerformance> response = apiInstance.GetPartnerPerformanceWithHttpInfo(scope, code, irScope, irCode, navTypeCode, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getpartnerunfundedreconciliation"></a>
## GetPartnerUnfundedReconciliation

> FundPartnerUnfundedReconciliation GetPartnerUnfundedReconciliation(string scope, string code, string investorRecordId, DateTimeOrCutLabel from, DateTimeOrCutLabel? to = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetPartnerUnfundedReconciliation: [EARLY ACCESS] GetPartnerUnfundedReconciliation: Get a partner's unfunded commitment statement.

Reconciles one partner's unfunded commitment over a period: the register's opening unfunded, less capital  called inside the commitment, plus recallable distributions, less recallable distributions that expired,  plus or minus commitment changes and transfers, gives the closing unfunded, which is checked against the  register's unfunded at the close. Every booked allocation to the partner in the period is listed with the  ILPA transaction type it is reported under.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var investorRecordId = "investorRecordId_example";  // string
var from = "from_example";  // DateTimeOrCutLabel
var to = "to_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
FundPartnerUnfundedReconciliation result = apiInstance.GetPartnerUnfundedReconciliation(scope, code, investorRecordId, from, to, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **investorRecordId** | **string** | path | **required** | The investor record of the partner. |
| **from** | **DateTimeOrCutLabel** | query | **required** | The effective datetime or cut label the statement opens at. |
| **to** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label the statement closes at. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the register and the booked events. Defaults to returning the latest version if not specified. |

### Return type

[FundPartnerUnfundedReconciliation](../Model/FundPartnerUnfundedReconciliation.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The partner&#39;s unfunded commitment statement over the period. |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetPartnerUnfundedReconciliationWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<FundPartnerUnfundedReconciliation> response = apiInstance.GetPartnerUnfundedReconciliationWithHttpInfo(scope, code, investorRecordId, from, to, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getpartners"></a>
## GetPartners

> ResourceListWithWarningsOfFundPartner GetPartners(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, bool? includeClosed = null, string? page = null, int? limit = null)

[EARLY ACCESS] GetPartners: [EARLY ACCESS] GetPartners: Get the partners of a partnership fund.

Lists the register lines of a partnership-accounting fund with each partner's capital balances at the  requested effective date, together with totals across the whole register. Committed capital is totalled per  commitment currency, and each line's share of commitments is of the total in its own currency; amounts in  different currencies are never added together.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var includeClosed = true;  // bool? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
ResourceListWithWarningsOfFundPartner result = apiInstance.GetPartners(scope, code, effectiveAt, asAt, includeClosed, page, limit);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to read the register. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the register. Defaults to returning the latest version if not specified. |
| **includeClosed** | **bool?** | query | optional | Whether to include register lines with no remaining commitment or funded capital. Defaults to false. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing partners; this value is returned from the previous call.              If a pagination token is provided, the effectiveAt and asAt fields must not have changed since the original request. |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. Defaults to 100 if not specified. |

### Return type

[ResourceListWithWarningsOfFundPartner](../Model/ResourceListWithWarningsOfFundPartner.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The partners of the requested Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetPartnersWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ResourceListWithWarningsOfFundPartner> response = apiInstance.GetPartnersWithHttpInfo(scope, code, effectiveAt, asAt, includeClosed, page, limit);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getpartnershipconfigpack"></a>
## GetPartnershipConfigPack

> PartnershipConfigPack GetPartnershipConfigPack(string scope, string code, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetPartnershipConfigPack: [EXPERIMENTAL] GetPartnershipConfigPack: Get the partnership configuration pack of a Fund.

Resolve the partnership configuration pack the Fund's configuration names: the partnership transaction types,  the accounts partner capital is posted to and the rules that move each type between them.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
PartnershipConfigPack result = apiInstance.GetPartnershipConfigPack(scope, code, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the pack. Defaults to return the latest version if not specified. |

### Return type

[PartnershipConfigPack](../Model/PartnershipConfigPack.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The partnership configuration pack the Fund runs on. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetPartnershipConfigPackWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PartnershipConfigPack> response = apiInstance.GetPartnershipConfigPackWithHttpInfo(scope, code, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getregistryforfund"></a>
## GetRegistryForFund

> VersionedResourceListWithWarningsOfRegistryLine GetRegistryForFund(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? filter = null, List<string>? propertyKeys = null, string? navTypeCode = null, string? investorRecordId = null, string? commitmentLineId = null, int? limit = null, string? page = null)

[EARLY ACCESS] GetRegistryForFund: [EARLY ACCESS] GetRegistryForFund: Get the registry of a Fund.

Get the register lines of a Fund at the given effective and asAt datetimes: the registry lines of its  transaction portfolios, each tagged with the portfolio it sits in, with their units, cost and capital  balances. Registry lines are never holdings, so they do not appear in the holdings of the Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var filter = "filter_example";  // string? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
var investorRecordId = "investorRecordId_example";  // string? (optional)
var commitmentLineId = "commitmentLineId_example";  // string? (optional)
var limit = 56;  // int? (optional)
var page = "page_example";  // string? (optional)
VersionedResourceListWithWarningsOfRegistryLine result = apiInstance.GetRegistryForFund(scope, code, effectiveAt, asAt, filter, propertyKeys, navTypeCode, investorRecordId, commitmentLineId, limit, page);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to retrieve the registry. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the registry. Defaults to return the latest version if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the result set. Read more about filtering results from LUSID here https://support.lusid.com/filtering-results-from-lusid. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the \&quot;Instrument\&quot; or \&quot;Holding\&quot; domain to decorate onto              the lines. These take the format {domain}/{scope}/{code} e.g. \&quot;Instrument/system/Name\&quot; or \&quot;Holding/system/CommittedCapital\&quot;. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **investorRecordId** | **string?** | query | optional | When provided, only the lines of this investor record are returned, named as the lines&#39; investorRecordId serves it. |
| **commitmentLineId** | **string?** | query | optional | When provided, only the lines of this commitment line are returned. |
| **limit** | **int?** | query | optional | When paginating, limit the number of returned results to this many. Defaults to 5000 if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing registry lines from a previous call to get the registry.              This value is returned from the previous call. If a pagination token is provided, the effectiveAt, asAt, filter,              propertyKeys, investorRecordId and commitmentLineId must not change between calls. |

### Return type

[VersionedResourceListWithWarningsOfRegistryLine](../Model/VersionedResourceListWithWarningsOfRegistryLine.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The registry lines of the transaction portfolios of a Fund |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetRegistryForFundWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<VersionedResourceListWithWarningsOfRegistryLine> response = apiInstance.GetRegistryForFundWithHttpInfo(scope, code, effectiveAt, asAt, filter, propertyKeys, navTypeCode, investorRecordId, commitmentLineId, limit, page);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getseries"></a>
## GetSeries

> ResourceListOfSeries GetSeries(string scope, string code, string? shareClassCode = null, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetSeries: [EARLY ACCESS] GetSeries: List the Series of a Fund.

Lists the Series defined on the Share Classes of the Fund, optionally restricted to a single Share Class.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var shareClassCode = "shareClassCode_example";  // string? (optional)
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
ResourceListOfSeries result = apiInstance.GetSeries(scope, code, shareClassCode, effectiveAt, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **shareClassCode** | **string?** | query | optional | Optionally, the short code of the Share Class whose Series to list. Defaults to all Share Classes. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to read the Fund. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the Fund. Defaults to returning the latest version if not specified. |

### Return type

[ResourceListOfSeries](../Model/ResourceListOfSeries.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The Series of the requested Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetSeriesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ResourceListOfSeries> response = apiInstance.GetSeriesWithHttpInfo(scope, code, shareClassCode, effectiveAt, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettaxdeemeddisposal"></a>
## GetTaxDeemedDisposal

> TaxDeemedDisposalResponse GetTaxDeemedDisposal(string scope, string code, string holdingId, DateTimeOrCutLabel date, DateTimeOffset? asAt = null, string? taxPeriod = null)

[EARLY ACCESS] GetTaxDeemedDisposal: [EARLY ACCESS] GetTaxDeemedDisposal: Get one deemed disposal.

Returns the deemed disposal of a holding on a given date.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var holdingId = "holdingId_example";  // string
var date = "date_example";  // DateTimeOrCutLabel
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var taxPeriod = "taxPeriod_example";  // string? (optional)
TaxDeemedDisposalResponse result = apiInstance.GetTaxDeemedDisposal(scope, code, holdingId, date, asAt, taxPeriod);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **holdingId** | **string** | path | **required** | The identifier of the holding to drill into, as returned by the parent reconciliation. |
| **date** | **DateTimeOrCutLabel** | path | **required** | The date of the deemed disposal. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the deemed disposal. Defaults to returning the latest version if not specified. |
| **taxPeriod** | **string?** | query | optional | An optional accounting period label that overrides the period selected by effectiveAt. |

### Return type

[TaxDeemedDisposalResponse](../Model/TaxDeemedDisposalResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The deemed disposal. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTaxDeemedDisposalWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxDeemedDisposalResponse> response = apiInstance.GetTaxDeemedDisposalWithHttpInfo(scope, code, holdingId, date, asAt, taxPeriod);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettaxdeemeddisposals"></a>
## GetTaxDeemedDisposals

> TaxDeemedDisposalsResponse GetTaxDeemedDisposals(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? taxPeriod = null)

[EARLY ACCESS] GetTaxDeemedDisposals: [EARLY ACCESS] GetTaxDeemedDisposals: List the deemed disposals of a Fund or company.

Returns the period-end deemed disposals, the vintages they roll into and the seven-year spreading matrix. A company's disposals are actual and a fund's are notional.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var taxPeriod = "taxPeriod_example";  // string? (optional)
TaxDeemedDisposalsResponse result = apiInstance.GetTaxDeemedDisposals(scope, code, effectiveAt, asAt, taxPeriod);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label that selects the accounting period. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the deemed disposals. Defaults to returning the latest version if not specified. |
| **taxPeriod** | **string?** | query | optional | An optional accounting period label that overrides the period selected by effectiveAt. |

### Return type

[TaxDeemedDisposalsResponse](../Model/TaxDeemedDisposalsResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The deemed disposals for the period. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTaxDeemedDisposalsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxDeemedDisposalsResponse> response = apiInstance.GetTaxDeemedDisposalsWithHttpInfo(scope, code, effectiveAt, asAt, taxPeriod);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettaxfundreconciliation"></a>
## GetTaxFundReconciliation

> TaxFundReconciliationResponse GetTaxFundReconciliation(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? taxPeriod = null)

[EARLY ACCESS] GetTaxFundReconciliation: [EARLY ACCESS] GetTaxFundReconciliation: Reconcile a company's tax figures to its member funds.

Compares the company's return total to the sum of its member funds' notional figures and explains each difference by scope, pool averaging, matching, indexation, the kink test or an out-of-sync holding. Only available for a company; a fund returns a failure.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var taxPeriod = "taxPeriod_example";  // string? (optional)
TaxFundReconciliationResponse result = apiInstance.GetTaxFundReconciliation(scope, code, effectiveAt, asAt, taxPeriod);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label that selects the accounting period. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the reconciliation. Defaults to returning the latest version if not specified. |
| **taxPeriod** | **string?** | query | optional | An optional accounting period label that overrides the period selected by effectiveAt. |

### Return type

[TaxFundReconciliationResponse](../Model/TaxFundReconciliationResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The company-to-funds reconciliation for the period. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTaxFundReconciliationWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxFundReconciliationResponse> response = apiInstance.GetTaxFundReconciliationWithHttpInfo(scope, code, effectiveAt, asAt, taxPeriod);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettaxfundreconciliationholding"></a>
## GetTaxFundReconciliationHolding

> TaxFundReconciliationHoldingResponse GetTaxFundReconciliationHolding(string scope, string code, string holdingId, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? taxPeriod = null)

[EARLY ACCESS] GetTaxFundReconciliationHolding: [EARLY ACCESS] GetTaxFundReconciliationHolding: Drill into one holding of the company-to-funds reconciliation.

Returns the company figure for a holding beside each member fund's notional figure, with the category and explanation of any difference.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var holdingId = "holdingId_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var taxPeriod = "taxPeriod_example";  // string? (optional)
TaxFundReconciliationHoldingResponse result = apiInstance.GetTaxFundReconciliationHolding(scope, code, holdingId, effectiveAt, asAt, taxPeriod);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **holdingId** | **string** | path | **required** | The identifier of the holding to drill into, as returned by the parent reconciliation. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label that selects the accounting period. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the reconciliation. Defaults to returning the latest version if not specified. |
| **taxPeriod** | **string?** | query | optional | An optional accounting period label that overrides the period selected by effectiveAt. |

### Return type

[TaxFundReconciliationHoldingResponse](../Model/TaxFundReconciliationHoldingResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The holding-level reconciliation. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTaxFundReconciliationHoldingWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxFundReconciliationHoldingResponse> response = apiInstance.GetTaxFundReconciliationHoldingWithHttpInfo(scope, code, holdingId, effectiveAt, asAt, taxPeriod);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettaxlatechangeimpact"></a>
## GetTaxLateChangeImpact

> TaxLateChangeImpact GetTaxLateChangeImpact(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? taxPeriod = null)

[EARLY ACCESS] GetTaxLateChangeImpact: [EARLY ACCESS] GetTaxLateChangeImpact: Get the impact of the changes made to a tax period after its tax return went Final.

A late change is a transaction dated on or before the end of a tax period that is booked, amended or cancelled after the period's tax return went Final. This compares the tax records of the period as they stood when the return went Final with how they stand at asAt, and returns the return's headline figures before and after, the number of changed items at each level, the late transactions and instrument events behind the difference, and the reversal and true-up lines the ledger of the Tax NAV type has posted for them. The impactDigest identifies the late changes found, and stays the same at any later asAt until the period's records change again. A return that is not Final has no late changes: its status is returned with finalAsAt absent and everything else empty. The late transactions are those of the Fund's own portfolios. The return of a company also moves with a late transaction of one of its member funds, which shows in the figures and the changed items but is not listed. Where the provisions of more than 12 valuation points would have to be computed again they are left out of the comparison and provisionsCompared is false. A read that finds more than 2,000 changed items is refused. The correction lines are read from the ledger up to the time of the request, so the Fund must be able to be valued at that time. They are the ledger's reversal and true-up lines only. The change in the unrealised gain on the units a late disposal takes is not a correction line, so the ledger figure can move by less or more than the net total of the corrections.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var taxPeriod = "taxPeriod_example";  // string? (optional)
TaxLateChangeImpact result = apiInstance.GetTaxLateChangeImpact(scope, code, effectiveAt, asAt, taxPeriod);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label that selects the tax period. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the tax records as they stand. Defaults to the latest version if not specified. |
| **taxPeriod** | **string?** | query | optional | An optional tax period label, a calendar year as four digits, that overrides the period selected by effectiveAt. |

### Return type

[TaxLateChangeImpact](../Model/TaxLateChangeImpact.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The impact of the late changes to the tax period. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTaxLateChangeImpactWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxLateChangeImpact> response = apiInstance.GetTaxLateChangeImpactWithHttpInfo(scope, code, effectiveAt, asAt, taxPeriod);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettaxledgerreconciliation"></a>
## GetTaxLedgerReconciliation

> TaxLedgerReconciliationResponse GetTaxLedgerReconciliation(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? taxPeriod = null)

[EARLY ACCESS] GetTaxLedgerReconciliation: [EARLY ACCESS] GetTaxLedgerReconciliation: Reconcile the tax figures of a Fund or company to its ledger.

Compares the ledger's capital gain or loss for the period to the comparable tax figure, explains each difference as an excluded holding, a tax cost adjustment or an out-of-sync holding, and bridges from the ledger figure to the return total.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var taxPeriod = "taxPeriod_example";  // string? (optional)
TaxLedgerReconciliationResponse result = apiInstance.GetTaxLedgerReconciliation(scope, code, effectiveAt, asAt, taxPeriod);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label that selects the accounting period. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the reconciliation. Defaults to returning the latest version if not specified. |
| **taxPeriod** | **string?** | query | optional | An optional accounting period label that overrides the period selected by effectiveAt. |

### Return type

[TaxLedgerReconciliationResponse](../Model/TaxLedgerReconciliationResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The tax-to-ledger reconciliation for the period. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTaxLedgerReconciliationWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxLedgerReconciliationResponse> response = apiInstance.GetTaxLedgerReconciliationWithHttpInfo(scope, code, effectiveAt, asAt, taxPeriod);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettaxledgerreconciliationholding"></a>
## GetTaxLedgerReconciliationHolding

> TaxLedgerReconciliationHoldingResponse GetTaxLedgerReconciliationHolding(string scope, string code, string holdingId, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? taxPeriod = null)

[EARLY ACCESS] GetTaxLedgerReconciliationHolding: [EARLY ACCESS] GetTaxLedgerReconciliationHolding: Drill into one holding of the tax-to-ledger reconciliation.

Returns the ledger and tax figures of a single holding side by side with the category and explanation of any difference.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var holdingId = "holdingId_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var taxPeriod = "taxPeriod_example";  // string? (optional)
TaxLedgerReconciliationHoldingResponse result = apiInstance.GetTaxLedgerReconciliationHolding(scope, code, holdingId, effectiveAt, asAt, taxPeriod);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **holdingId** | **string** | path | **required** | The identifier of the holding to drill into, as returned by the parent reconciliation. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label that selects the accounting period. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the reconciliation. Defaults to returning the latest version if not specified. |
| **taxPeriod** | **string?** | query | optional | An optional accounting period label that overrides the period selected by effectiveAt. |

### Return type

[TaxLedgerReconciliationHoldingResponse](../Model/TaxLedgerReconciliationHoldingResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The holding-level reconciliation. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTaxLedgerReconciliationHoldingWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxLedgerReconciliationHoldingResponse> response = apiInstance.GetTaxLedgerReconciliationHoldingWithHttpInfo(scope, code, holdingId, effectiveAt, asAt, taxPeriod);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettaxprovision"></a>
## GetTaxProvision

> TaxProvision GetTaxProvision(string scope, string code, string diaryEntryCode, DateTimeOffset? asAt = null, string? navTypeCode = null)

[EARLY ACCESS] GetTaxProvision: [EARLY ACCESS] GetTaxProvision: Get the deferred-tax provision of a Valuation Point.

Returns the deferred-tax provision struck for the specified Valuation Point. Where the provision has been  approved by the asAt it is returned as stored, otherwise a live estimate is returned. Until tax elections  can be configured on the Fund every provision is struck under the default elections: a 20% rate, indexation  allowance applied and losses carried forward.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var diaryEntryCode = "diaryEntryCode_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
TaxProvision result = apiInstance.GetTaxProvision(scope, code, diaryEntryCode, asAt, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **diaryEntryCode** | **string** | query | **required** | The Diary Entry code of the Valuation Point the provision is for. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the provision. Defaults to returning the latest version if not specified. |
| **navTypeCode** | **string?** | query | optional | When provided, the provision of the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[TaxProvision](../Model/TaxProvision.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The deferred-tax provision of the Valuation Point |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTaxProvisionWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxProvision> response = apiInstance.GetTaxProvisionWithHttpInfo(scope, code, diaryEntryCode, asAt, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettaxreturn"></a>
## GetTaxReturn

> TaxReturnResponse GetTaxReturn(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? taxPeriod = null)

[EARLY ACCESS] GetTaxReturn: [EARLY ACCESS] GetTaxReturn: Get the year-end tax return of a Fund or company.

Returns the chargeable gains on actual disposals (line A), the spread instalments of deemed disposals (line D), the loan relationship net credit or debit (line LR, company level), the holdings outside the regime, the memo rows and the workflow history for the accounting period containing effectiveAt.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var taxPeriod = "taxPeriod_example";  // string? (optional)
TaxReturnResponse result = apiInstance.GetTaxReturn(scope, code, effectiveAt, asAt, taxPeriod);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label that selects the accounting period. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the return. Defaults to returning the latest version if not specified. |
| **taxPeriod** | **string?** | query | optional | An optional accounting period label that overrides the period selected by effectiveAt. |

### Return type

[TaxReturnResponse](../Model/TaxReturnResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The tax return for the period. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTaxReturnWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxReturnResponse> response = apiInstance.GetTaxReturnWithHttpInfo(scope, code, effectiveAt, asAt, taxPeriod);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettaxsyncstatus"></a>
## GetTaxSyncStatus

> TaxSyncStatus GetTaxSyncStatus(string scope, string code, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetTaxSyncStatus: [EARLY ACCESS] GetTaxSyncStatus: Get the tax sync position of each portfolio in a Fund.

For each portfolio in the Fund, compares the asAt the tax engine last processed the Fund (its latest valuation  point) with the asAt of the latest transaction booked to the portfolio, and says whether the tax position has  caught up.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
TaxSyncStatus result = apiInstance.GetTaxSyncStatus(scope, code, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the Fund. Defaults to returning the latest version if not specified. |

### Return type

[TaxSyncStatus](../Model/TaxSyncStatus.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The tax sync position of each portfolio in the requested Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTaxSyncStatusWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxSyncStatus> response = apiInstance.GetTaxSyncStatusWithHttpInfo(scope, code, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettaxtakeonreconciliation"></a>
## GetTaxTakeOnReconciliation

> TaxTakeOnReconciliationResponse GetTaxTakeOnReconciliation(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetTaxTakeOnReconciliation: [EARLY ACCESS] GetTaxTakeOnReconciliation: Reconcile the chargeable gains take-on of a Fund or company.

Compares what LUSID holds against the take-on as it was loaded, one row for each check: the position of each holding, the position rolled forward to the take-on date by the trades booked since, the units of each pool across the funds of a company, and the units, cost, indexed cost and indexation date of each pool record and of each addition to a 1982 holding. Each row carries both figures, their difference, the tolerance and a status.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
TaxTakeOnReconciliationResponse result = apiInstance.GetTaxTakeOnReconciliation(scope, code, effectiveAt, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label of the take-on date. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the reconciliation. Defaults to returning the latest version if not specified. |

### Return type

[TaxTakeOnReconciliationResponse](../Model/TaxTakeOnReconciliationResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The take-on reconciliation. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTaxTakeOnReconciliationWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxTakeOnReconciliationResponse> response = apiInstance.GetTaxTakeOnReconciliationWithHttpInfo(scope, code, effectiveAt, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettaxtakeonreconciliationcheck"></a>
## GetTaxTakeOnReconciliationCheck

> TaxTakeOnCheckResponse GetTaxTakeOnReconciliationCheck(string scope, string code, string checkId, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetTaxTakeOnReconciliationCheck: [EARLY ACCESS] GetTaxTakeOnReconciliationCheck: Drill into one check of the take-on reconciliation.

Returns one check of the take-on reconciliation with the records behind each side: the loaded lots, additions and window trades that make up the expected figure, and the LUSID tax lots, additions and holdings that make up the actual figure.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var checkId = "checkId_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
TaxTakeOnCheckResponse result = apiInstance.GetTaxTakeOnReconciliationCheck(scope, code, checkId, effectiveAt, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **checkId** | **string** | path | **required** | The identifier of the check to drill into, as returned by the parent reconciliation. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label of the take-on date. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the reconciliation. Defaults to returning the latest version if not specified. |

### Return type

[TaxTakeOnCheckResponse](../Model/TaxTakeOnCheckResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The check and the records behind it. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTaxTakeOnReconciliationCheckWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxTakeOnCheckResponse> response = apiInstance.GetTaxTakeOnReconciliationCheckWithHttpInfo(scope, code, checkId, effectiveAt, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="gettaxtakeonstatus"></a>
## GetTaxTakeOnStatus

> TaxTakeOnStatusResponse GetTaxTakeOnStatus(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] GetTaxTakeOnStatus: [EARLY ACCESS] GetTaxTakeOnStatus: Get how far the chargeable gains take-on of a Fund or company has got.

Returns the state of the take-on: NotStarted when no take-on record is loaded on or before the take-on date, Loaded when records are loaded and a reconciliation check fails, Reconciled when no check fails and at least one passes, and SignedOff once it has been signed off. With it come the number of reconciliation checks by status, the sign-off in force with who signed it and when, and every sign-off and reopening. Where portfolios are locked while no sign-off is in force, as a sign-off or a reopening that failed part way leaves them, the history ends with a LockWithoutSignOff entry that names them. Once the take-on is signed off the take-on date returned is the date that was signed off, whatever effectiveAt is given.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
TaxTakeOnStatusResponse result = apiInstance.GetTaxTakeOnStatus(scope, code, effectiveAt, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label of the take-on date. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the status. Defaults to returning the latest version if not specified. |

### Return type

[TaxTakeOnStatusResponse](../Model/TaxTakeOnStatusResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The status of the take-on. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetTaxTakeOnStatusWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxTakeOnStatusResponse> response = apiInstance.GetTaxTakeOnStatusWithHttpInfo(scope, code, effectiveAt, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getvaluationforfund"></a>
## GetValuationForFund

> ListAggregationResponse GetValuationForFund(string scope, string code, string? navTypeCode = null, bool? auditMode = null, FundValuationRequest? fundValuationRequest = null)

[EARLY ACCESS] GetValuationForFund: Perform valuation for a Fund.

Perform valuation on a specified Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var navTypeCode = "navTypeCode_example";  // string? (optional)
var auditMode = false;  // bool? (optional)
var fundValuationRequest = new FundValuationRequest?(); // FundValuationRequest? (optional)
ListAggregationResponse result = apiInstance.GetValuationForFund(scope, code, navTypeCode, auditMode, fundValuationRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **auditMode** | **bool?** | query | optional | When true, builds the valuation from the values stored for the valuation point and does not run the valuation engine. The stored values are aggregated as the request specifies. Returns no data if none are stored. A requested metric with no stored value is named in a warning. With no metrics, returns every stored key that has a value, under the operation its valuation template gives it; a key with no value on any holding is not returned. Defaults to false. Default: `false` |
| **fundValuationRequest** | [FundValuationRequest?](../Model/FundValuationRequest?.md) | body | optional | The request specifying the dates (or DiaryEntry) on which to calculate a set of valuation metrics. |

### Return type

[ListAggregationResponse](../Model/ListAggregationResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetValuationForFundWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ListAggregationResponse> response = apiInstance.GetValuationForFundWithHttpInfo(scope, code, navTypeCode, auditMode, fundValuationRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getvaluationpointdata"></a>
## GetValuationPointData

> ValuationPointDataResponse GetValuationPointData(string scope, string code, ValuationPointDataQueryParameters valuationPointDataQueryParameters, DateTimeOffset? asAt = null, string? navTypeCode = null)

[EARLY ACCESS] GetValuationPointData: Get Valuation Point Data for a Fund.

Retrieves the Valuation Point data between given dates or Valuation Point codes.  The endpoint will internally extract all 'Assets' and 'Liabilities' from the Fund's Trial balance to produce a GAV.  Start date will be assumed from the last 'official' ValuationPoint and EndDate will be as provided.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointDataQueryParameters = new ValuationPointDataQueryParameters(); // ValuationPointDataQueryParameters
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
ValuationPointDataResponse result = apiInstance.GetValuationPointData(scope, code, valuationPointDataQueryParameters, asAt, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **valuationPointDataQueryParameters** | [ValuationPointDataQueryParameters](../Model/ValuationPointDataQueryParameters.md) | body | **required** | The arguments to use for querying the Valuation Point data. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the Fund definition. Defaults to returning the latest version of the Fund definition if not specified. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[ValuationPointDataResponse](../Model/ValuationPointDataResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested Valuation Point data for the Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetValuationPointDataWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ValuationPointDataResponse> response = apiInstance.GetValuationPointDataWithHttpInfo(scope, code, valuationPointDataQueryParameters, asAt, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getvaluationpointjournalentrylines"></a>
## GetValuationPointJournalEntryLines

> ValuationPointResourceListOfFundJournalEntryLine GetValuationPointJournalEntryLines(string scope, string code, ValuationPointDataQueryParameters valuationPointDataQueryParameters, string? generalLedgerProfileCode = null, DateTimeOffset? asAt = null, string? filter = null, int? limit = null, string? page = null, List<string>? propertyKeys = null, string? navTypeCode = null, string? bucketSetCode = null, List<string>? sortBy = null)

[EARLY ACCESS] GetValuationPointJournalEntryLines: Get the Journal Entry Lines for the given Fund.

Gets the Journal Entry Lines for the given Valuation Point for a Fund.                The Journal Entry Lines have been generated from transactions, translated via posting rules and used in the valuation point.                Unless sortBy is given, lines are returned grouped by portfolio, ordered by portfolio scope and then code (ordinal), with each portfolio's lines in the order the accounting engine produced them, so the order is stable across pages.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointDataQueryParameters = new ValuationPointDataQueryParameters(); // ValuationPointDataQueryParameters
var generalLedgerProfileCode = "generalLedgerProfileCode_example";  // string? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var filter = "filter_example";  // string? (optional)
var limit = 56;  // int? (optional)
var page = "page_example";  // string? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
var bucketSetCode = "bucketSetCode_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
ValuationPointResourceListOfFundJournalEntryLine result = apiInstance.GetValuationPointJournalEntryLines(scope, code, valuationPointDataQueryParameters, generalLedgerProfileCode, asAt, filter, limit, page, propertyKeys, navTypeCode, bucketSetCode, sortBy);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **valuationPointDataQueryParameters** | [ValuationPointDataQueryParameters](../Model/ValuationPointDataQueryParameters.md) | body | **required** | The arguments to use for querying the Journal Entry Lines. |
| **generalLedgerProfileCode** | **string?** | query | optional | The optional code of a General Ledger Profile used to decorate Journal Entry Lines with levels. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve Journal Entry Lines. Defaults to returning the latest version if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the result set. The fields returned can be filtered on, named as they are returned,               for example \&quot;local.amount gt 100\&quot; or \&quot;economicBucket eq &#39;NA_Cost&#39;\&quot;. A level is filtered by its zero-based position, for example               \&quot;levels[0] eq &#39;Assets&#39;\&quot; or \&quot;sourceLevels[1] eq &#39;Account.Code&#39;\&quot;, and a property by its key, for example               \&quot;properties[Transaction/MyScope/MyProperty] eq &#39;Value&#39;\&quot;. For more information about filtering               results, see https://support.lusid.com/docs/filtering-information-retrieved-from-lusid. |
| **limit** | **int?** | query | optional | When paginating, limit the number of returned results to this many. Defaults to 100 if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing Journal Entry Lines from a previous call to GetValuationPointJournalEntryLines.               The filter, sortBy and asAt must not have changed since the original request. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the &#39;Instrument&#39;, &#39;Transaction&#39;, &#39;Portfolio&#39;, &#39;Account&#39;, &#39;LegalEntity&#39; or &#39;CustodianAccount&#39;               domain to decorate onto the Journal Entry Lines. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **bucketSetCode** | **string?** | query | optional | When provided, each line&#39;s bucketMemberships report only this bucket set&#39;s classification of it.               Otherwise, every bucket set covering the NAV Type is reported. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of at most 2 fields to sort by, each optionally suffixed by \&quot; ASC\&quot; or \&quot; DESC\&quot; (ascending if neither is given)               and named as in the filter, for example \&quot;local.amount DESC\&quot;. Any single-valued field of a Journal Entry Line can be sorted on,               including local.amount, local.currency, base.amount, units, accountingDate, activityDate, asAtDate, sourceId, sourceType,               generalLedgerAccountCode, economicBucket, movementName, txnType, holdingType, journalEntryLineType, ledgerColumn, postingRule,               portfolioId.scope, portfolioId.code, custodianAccountId.scope, custodianAccountId.code, a level by its zero-based position               (levels[0], sourceLevels[1]), a property (properties[Transaction/MyScope/MyProperty]) and a sub-holding key.               The sort is applied to the whole result after the filter and before pagination. Text is sorted ignoring case, lines with no value               for a field are always last, and lines which are equal on every field are returned in the order they would be without a sort.               A property that is sorted on is returned on the lines, whether or not it is in propertyKeys.               The request fails if a field is unknown or cannot be sorted on. |

### Return type

[ValuationPointResourceListOfFundJournalEntryLine](../Model/ValuationPointResourceListOfFundJournalEntryLine.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested Journal Entry Lines for the specified Valuation Point for a Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetValuationPointJournalEntryLinesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ValuationPointResourceListOfFundJournalEntryLine> response = apiInstance.GetValuationPointJournalEntryLinesWithHttpInfo(scope, code, valuationPointDataQueryParameters, generalLedgerProfileCode, asAt, filter, limit, page, propertyKeys, navTypeCode, bucketSetCode, sortBy);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getvaluationpointpnlsummary"></a>
## GetValuationPointPnlSummary

> ValuationPointResourceListOfPnlJournalEntryLine GetValuationPointPnlSummary(string scope, string code, ValuationPointDataQueryParameters valuationPointDataQueryParameters, string? generalLedgerProfileCode = null, DateTimeOffset? asAt = null, string? filter = null, int? limit = null, string? page = null, string? navTypeCode = null)

[EARLY ACCESS] GetValuationPointPnlSummary: Get a PnL summary for the given Valuation Point in the Fund.

Gets the PnL Summary lines from the Journal Entry Lines produced when calculating the Valuation Point.                Only the Journal Entry Lines selected by the pnlFilters and externalFeeFilters of the Fund Configuration are returned. If the Fund Configuration has neither pnlFilters nor externalFeeFilters, no rows are returned.                Rows are returned ordered by PnL bucket (ordinal), then portfolio scope and code (ordinal), then accounting date, activity date and source id, with the remaining Journal Entry Line fields as tie-breakers, so the order is total and stable across pages.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointDataQueryParameters = new ValuationPointDataQueryParameters(); // ValuationPointDataQueryParameters
var generalLedgerProfileCode = "generalLedgerProfileCode_example";  // string? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var filter = "filter_example";  // string? (optional)
var limit = 56;  // int? (optional)
var page = "page_example";  // string? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
ValuationPointResourceListOfPnlJournalEntryLine result = apiInstance.GetValuationPointPnlSummary(scope, code, valuationPointDataQueryParameters, generalLedgerProfileCode, asAt, filter, limit, page, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **valuationPointDataQueryParameters** | [ValuationPointDataQueryParameters](../Model/ValuationPointDataQueryParameters.md) | body | **required** | The arguments to use for generating the PnL summary. |
| **generalLedgerProfileCode** | **string?** | query | optional | The optional code of a General Ledger Profile used to decorate Journal Entry Lines with levels. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve PnL summary. Defaults to returning the latest version               of each transaction if not specified. |
| **filter** | **string?** | query | optional | \&quot;Expression to filter the result set.\&quot; |
| **limit** | **int?** | query | optional | When paginating, limit the number of returned results to this many. Defaults to 100 if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing results from a previous call to GetValuationPointPnlSummary. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[ValuationPointResourceListOfPnlJournalEntryLine](../Model/ValuationPointResourceListOfPnlJournalEntryLine.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested PnL summary for the specified Valuation Point for a Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetValuationPointPnlSummaryWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ValuationPointResourceListOfPnlJournalEntryLine> response = apiInstance.GetValuationPointPnlSummaryWithHttpInfo(scope, code, valuationPointDataQueryParameters, generalLedgerProfileCode, asAt, filter, limit, page, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getvaluationpointquotes"></a>
## GetValuationPointQuotes

> ValuationPointResourceListOfAccountedQuote GetValuationPointQuotes(string scope, string code, ValuationPointDataQueryParameters valuationPointDataQueryParameters, DateTimeOffset? asAt = null, int? limit = null, string? page = null, string? navTypeCode = null, string? timeZone = null)

[EARLY ACCESS] GetValuationPointQuotes: Get the Quotes for the given Fund and Valuation Point.

Gets all quotes within the effective date range of the specified Valuation Point for a Fund,  including any quotes added via a Complex Close (Post-Close Activity).                Quotes are returned ordered by quote series (provider, price source, instrument identifier type, instrument identifier, quote type and field, comparing text ordinally) and then by effective date, so the order is stable across pages.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointDataQueryParameters = new ValuationPointDataQueryParameters(); // ValuationPointDataQueryParameters
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var limit = 56;  // int? (optional)
var page = "page_example";  // string? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
var timeZone = "timeZone_example";  // string? (optional)
ValuationPointResourceListOfAccountedQuote result = apiInstance.GetValuationPointQuotes(scope, code, valuationPointDataQueryParameters, asAt, limit, page, navTypeCode, timeZone);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **valuationPointDataQueryParameters** | [ValuationPointDataQueryParameters](../Model/ValuationPointDataQueryParameters.md) | body | **required** | The arguments to use for querying the quotes. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve quotes. Defaults to returning the latest version               of each quote if not specified. |
| **limit** | **int?** | query | optional | When paginating, limit the number of returned results to this many. Defaults to 100 if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing quotes from a previous call to GetValuationPointQuotes. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **timeZone** | **string?** | query | optional | The IANA time zone identifier (e.g. \&quot;Asia/Hong_Kong\&quot;) the valuation runs in.               Defaults to UTC. The time zones of the portfolios of the Fund are not used. |

### Return type

[ValuationPointResourceListOfAccountedQuote](../Model/ValuationPointResourceListOfAccountedQuote.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested quotes for the specified Valuation Point for a Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetValuationPointQuotesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ValuationPointResourceListOfAccountedQuote> response = apiInstance.GetValuationPointQuotesWithHttpInfo(scope, code, valuationPointDataQueryParameters, asAt, limit, page, navTypeCode, timeZone);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getvaluationpointsettlementactivity"></a>
## GetValuationPointSettlementActivity

> ValuationPointResourceListOfValuationPointSettlementActivity GetValuationPointSettlementActivity(string scope, string code, ValuationPointSettlementActivityQueryParameters valuationPointSettlementActivityQueryParameters, DateTimeOffset? asAt = null, bool? showCancelledTransactions = null, string? navTypeCode = null)

[EARLY ACCESS] GetValuationPointSettlementActivity: Get the Settlement Activity for the given Fund.

Gets everything that settled in the portfolios of a Fund between two Valuation Points, read as at the end Valuation Point: one row for each settled cash, stock and deferred cash movement whose activity date is after the start and on or before the end.                A change to settled activity dated in a period accepted before the start is reported as a Reversal row for what was reported, with the same sign, and a TrueUp row for what replaced it. Each carries the reason for the correction and the Valuation Point it corrects. Net settled is Default plus TrueUp minus Reversal.                Rows are returned ordered by portfolio (scope then code, ordinal), then by activity date and activity id, so the order is stable across pages.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointSettlementActivityQueryParameters = new ValuationPointSettlementActivityQueryParameters(); // ValuationPointSettlementActivityQueryParameters
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var showCancelledTransactions = true;  // bool? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
ValuationPointResourceListOfValuationPointSettlementActivity result = apiInstance.GetValuationPointSettlementActivity(scope, code, valuationPointSettlementActivityQueryParameters, asAt, showCancelledTransactions, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **valuationPointSettlementActivityQueryParameters** | [ValuationPointSettlementActivityQueryParameters](../Model/ValuationPointSettlementActivityQueryParameters.md) | body | **required** | The arguments to use for querying the settlement activity. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the report. Defaults to latest. |
| **showCancelledTransactions** | **bool?** | query | optional | Option to specify whether or not to include, with a status of Amended or Cancelled,               settlement that was known at the start and is no longer so at the end. Defaults to False if not specified. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[ValuationPointResourceListOfValuationPointSettlementActivity](../Model/ValuationPointResourceListOfValuationPointSettlementActivity.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The settlement activity between the specified Valuation Points for a Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetValuationPointSettlementActivityWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ValuationPointResourceListOfValuationPointSettlementActivity> response = apiInstance.GetValuationPointSettlementActivityWithHttpInfo(scope, code, valuationPointSettlementActivityQueryParameters, asAt, showCancelledTransactions, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getvaluationpointtransactions"></a>
## GetValuationPointTransactions

> ValuationPointResourceListOfAccountedTransaction GetValuationPointTransactions(string scope, string code, ValuationPointDataQueryParameters valuationPointDataQueryParameters, DateTimeOffset? asAt = null, string? filter = null, int? limit = null, string? page = null, List<string>? propertyKeys = null, string? navTypeCode = null, string? dataModelScope = null, string? dataModelCode = null, bool? showCancelledTransactions = null, string? membershipType = null, bool? returnExcludedTransactions = null, List<string>? sortBy = null)

[EARLY ACCESS] GetValuationPointTransactions: Get the Transactions for the given Fund.

Gets the Transactions for the given Valuation Point for a Fund.                Unless sortBy is given, transactions are returned grouped by portfolio, ordered by portfolio scope and then code (ordinal), with each portfolio's transactions in the order the accounting engine produced them, so the order is stable across pages.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointDataQueryParameters = new ValuationPointDataQueryParameters(); // ValuationPointDataQueryParameters
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var filter = "filter_example";  // string? (optional)
var limit = 56;  // int? (optional)
var page = "page_example";  // string? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
var dataModelScope = "dataModelScope_example";  // string? (optional)
var dataModelCode = "dataModelCode_example";  // string? (optional)
var showCancelledTransactions = true;  // bool? (optional)
var membershipType = "membershipType_example";  // string? (optional)
var returnExcludedTransactions = true;  // bool? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
ValuationPointResourceListOfAccountedTransaction result = apiInstance.GetValuationPointTransactions(scope, code, valuationPointDataQueryParameters, asAt, filter, limit, page, propertyKeys, navTypeCode, dataModelScope, dataModelCode, showCancelledTransactions, membershipType, returnExcludedTransactions, sortBy);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **valuationPointDataQueryParameters** | [ValuationPointDataQueryParameters](../Model/ValuationPointDataQueryParameters.md) | body | **required** | The arguments to use for querying the transactions. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve transactions. Defaults to returning the latest version               of each transaction if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the result set. The fields returned can be filtered on, named as they are returned, for example               \&quot;transaction.type eq &#39;Buy&#39;\&quot; or \&quot;journalEntryAction eq &#39;Reversal&#39;\&quot;. The portfolio is filtered with portfolioId.scope and portfolioId.code,               the custodian account with transaction.custodianAccount.custodianAccountId.scope and transaction.custodianAccount.custodianAccountId.code,               an instrument identifier with transaction.instrumentIdentifiers[Instrument/default/Figi] and a property with               properties[Transaction/MyScope/MyProperty]. Of the version, only transaction.version.effectiveFrom can be filtered on.               For more information about filtering results, see https://support.lusid.com/docs/filtering-information-retrieved-from-lusid. |
| **limit** | **int?** | query | optional | When paginating, limit the number of returned results to this many. Defaults to 100 if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing transactions from a previous call to GetValuationPointTransactions.               The filter, sortBy and asAt must not have changed since the original request. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the &#39;Instrument&#39;, &#39;Transaction&#39;, &#39;Portfolio&#39;, &#39;Account&#39;, &#39;LegalEntity&#39; or &#39;CustodianAccount&#39;               domain to decorate onto the transactions. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **dataModelScope** | **string?** | query | optional | The optional scope of a Custom Data Model to use |
| **dataModelCode** | **string?** | query | optional | The optional code of a Custom Data Model to use |
| **showCancelledTransactions** | **bool?** | query | optional | Option to specify whether or not to include cancelled transactions,               including previous versions of transactions which have since been amended.               Defaults to False if not specified. |
| **membershipType** | **string?** | query | optional | The membership types of the specified Custom Data Model to return. Default value: Member. Available values: All, Member, Candidate. |
| **returnExcludedTransactions** | **bool?** | query | optional | Option to specify whether or not to include transactions excluded by the               NavType&#39;s TransactionExclusionFilter, flagged with isExcluded. The reversal of a previously included version of               a transaction that has since been amended to be excluded is returned regardless of this option.               Defaults to False if not specified. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of at most 2 fields to sort by, each optionally suffixed by \&quot; ASC\&quot; or \&quot; DESC\&quot; (ascending if neither is given)               and named as in the filter, for example \&quot;transaction.transactionDate DESC\&quot;. Any single-valued field can be sorted on, including               accountingDate, journalEntryAction, portfolioId.scope, portfolioId.code, and on the transaction: transactionId, type, description,               transactionDate, settlementDate, entryDateTime, units, transactionPrice.price, transactionAmount, totalConsideration.amount,               totalConsideration.currency, transactionCurrency, exchangeRate, instrumentUid, instrumentScope, source, transactionStatus,               version.effectiveFrom, custodianAccount.custodianAccountId.code, an instrument identifier               (transaction.instrumentIdentifiers[Instrument/default/Figi]) and a property (properties[Transaction/MyScope/MyProperty]).               The sort is applied to the whole result after the filter and before pagination. Text is sorted ignoring case, transactions with no               value for a field are always last, and transactions which are equal on every field are returned in the order they would be without a sort.               A property that is sorted on is returned on the transactions, whether or not it is in propertyKeys.               The request fails if a field is unknown or cannot be sorted on. |

### Return type

[ValuationPointResourceListOfAccountedTransaction](../Model/ValuationPointResourceListOfAccountedTransaction.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested transactions for the specified Valuation Point for a Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetValuationPointTransactionsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ValuationPointResourceListOfAccountedTransaction> response = apiInstance.GetValuationPointTransactionsWithHttpInfo(scope, code, valuationPointDataQueryParameters, asAt, filter, limit, page, propertyKeys, navTypeCode, dataModelScope, dataModelCode, showCancelledTransactions, membershipType, returnExcludedTransactions, sortBy);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getvaluationpointtrialbalance"></a>
## GetValuationPointTrialBalance

> ValuationPointResourceListOfTrialBalance GetValuationPointTrialBalance(string scope, string code, ValuationPointDataQueryParameters valuationPointDataQueryParameters, string? generalLedgerProfileCode = null, DateTimeOffset? asAt = null, string? filter = null, int? limit = null, string? page = null, List<string>? propertyKeys = null, string? navTypeCode = null, bool? excludeCleardownModule = null)

[EARLY ACCESS] GetValuationPointTrialBalance: Get Trial Balance for the given Fund.

Gets the Trial Balance for the given Valuation Point for a Fund.                The Trial Balance has been generated from transactions, translated via Posting Rules  and aggregated based on a General Ledger Profile (where specified).                Rows are returned ordered by General Ledger Account Code (ordinal, with rows no posting rule mapped first) and then by Levels, so the order is stable across pages.                Supplying the X-LUSID-SuppressImbalanceValidation header suppresses the imbalance check.  Any caller with access to this endpoint may use it; it is not role-restricted.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointDataQueryParameters = new ValuationPointDataQueryParameters(); // ValuationPointDataQueryParameters
var generalLedgerProfileCode = "generalLedgerProfileCode_example";  // string? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var filter = "filter_example";  // string? (optional)
var limit = 56;  // int? (optional)
var page = "page_example";  // string? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
var excludeCleardownModule = false;  // bool? (optional)
ValuationPointResourceListOfTrialBalance result = apiInstance.GetValuationPointTrialBalance(scope, code, valuationPointDataQueryParameters, generalLedgerProfileCode, asAt, filter, limit, page, propertyKeys, navTypeCode, excludeCleardownModule);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **valuationPointDataQueryParameters** | [ValuationPointDataQueryParameters](../Model/ValuationPointDataQueryParameters.md) | body | **required** | The arguments to use for generating the Trial Balance. |
| **generalLedgerProfileCode** | **string?** | query | optional | The optional code of a General Ledger Profile used to decorate Journal Entry Lines with levels. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the Trial Balance.               Defaults to returning the latest version if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the results by.               For more information about filtering results, see https://support.lusid.com/docs/filtering-information-retrieved-from-lusid. |
| **limit** | **int?** | query | optional | When paginating, limit the number of returned results to this number.               Defaults to 100 if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing Trial Balances.               This token is returned from the previous call.               If a pagination token is provided, the filter, effectiveAt and asAt fields               must not have changed since the original request. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the &#39;Instrument&#39;, &#39;Transaction&#39;, &#39;Portfolio&#39;, &#39;Account&#39;, &#39;LegalEntity&#39; or &#39;CustodianAccount&#39;               domain to decorate onto the TrialBalance. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **excludeCleardownModule** | **bool?** | query | optional | If this is set to true, no Cleardown Module will be applied to the Trial Balance. Defaults to false. Default: `false` |

### Return type

[ValuationPointResourceListOfTrialBalance](../Model/ValuationPointResourceListOfTrialBalance.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested Trial Balance for the specified Valuation Point for a Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetValuationPointTrialBalanceWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ValuationPointResourceListOfTrialBalance> response = apiInstance.GetValuationPointTrialBalanceWithHttpInfo(scope, code, valuationPointDataQueryParameters, generalLedgerProfileCode, asAt, filter, limit, page, propertyKeys, navTypeCode, excludeCleardownModule);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="getvaluationpointunsettledtransactions"></a>
## GetValuationPointUnsettledTransactions

> ValuationPointResourceListOfUnsettledTransaction GetValuationPointUnsettledTransactions(string scope, string code, SingleValuationPointQueryParameters singleValuationPointQueryParameters, DateTimeOffset? asAt = null, int? limit = null, string? page = null, List<string>? propertyKeys = null, string? navTypeCode = null, string? filter = null)

[EARLY ACCESS] GetValuationPointUnsettledTransactions: Get Unsettled Transactions for the given Fund.

Gets all transactions that remain unsettled as at the specified Valuation Point for a Fund,  looking back from inception. Settlement status is point-in-time: post-cutoff settlement  activity does not alter the result.                Rows are returned ordered by portfolio (scope then code, ordinal), then by trade date, entry time, transaction id (ordinal) and sub-holding keys, so the order is total and stable across pages.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var singleValuationPointQueryParameters = new SingleValuationPointQueryParameters(); // SingleValuationPointQueryParameters
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var limit = 56;  // int? (optional)
var page = "page_example";  // string? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
var filter = "filter_example";  // string? (optional)
ValuationPointResourceListOfUnsettledTransaction result = apiInstance.GetValuationPointUnsettledTransactions(scope, code, singleValuationPointQueryParameters, asAt, limit, page, propertyKeys, navTypeCode, filter);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **singleValuationPointQueryParameters** | [SingleValuationPointQueryParameters](../Model/SingleValuationPointQueryParameters.md) | body | **required** | The arguments to use for querying the unsettled transactions. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the report. Defaults to latest. |
| **limit** | **int?** | query | optional | When paginating, limit the number of returned results to this many. Defaults to 100 if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing from a previous call. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the &#39;Instrument&#39;, &#39;Transaction&#39;, &#39;Portfolio&#39;, or &#39;Account&#39;               domain to decorate onto the transactions. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **filter** | **string?** | query | optional | Expression to filter the result set. |

### Return type

[ValuationPointResourceListOfUnsettledTransaction](../Model/ValuationPointResourceListOfUnsettledTransaction.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The unsettled transactions for the specified Valuation Point for a Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the GetValuationPointUnsettledTransactionsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ValuationPointResourceListOfUnsettledTransaction> response = apiInstance.GetValuationPointUnsettledTransactionsWithHttpInfo(scope, code, singleValuationPointQueryParameters, asAt, limit, page, propertyKeys, navTypeCode, filter);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listfacilities"></a>
## ListFacilities

> PagedResourceListOfFacility ListFacilities(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? sortBy = null)

[EARLY ACCESS] ListFacilities: [EARLY ACCESS] ListFacilities: List Facilities for a specified Fund.

List all the Facilities matching a particular criteria.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
PagedResourceListOfFacility result = apiInstance.ListFacilities(scope, code, effectiveAt, asAt, page, limit, filter, sortBy);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to list the Facilities. Defaults to the current LUSID              system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to list the Facilities. Defaults to returning the latest version of each Facility if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing facilities; this              value is returned from the previous call. If a pagination token is provided, the filter, effectiveAt              and asAt fields must not have changed since the original request. |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. Defaults to 100 if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the results.              For example, to filter on the lender, specify \&quot;lender eq &#39;Bank&#39;\&quot;. For more information about filtering              results, see https://support.lusid.com/docs/filtering-information-retrieved-from-lusid. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of field names to sort by, each suffixed by \&quot; ASC\&quot; or \&quot; DESC\&quot;.              The fields that can be sorted on are FacilityCode, DisplayName, Description, Lender, Limit, Currency,              RateReference, Margin, CommitmentFeeRate and DayCountConvention.              Sorting on any other field of a Facility returns a 400 that names the field. |

### Return type

[PagedResourceListOfFacility](../Model/PagedResourceListOfFacility.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested Facilities. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListFacilitiesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfFacility> response = apiInstance.ListFacilitiesWithHttpInfo(scope, code, effectiveAt, asAt, page, limit, filter, sortBy);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listfeecalculationbasekeys"></a>
## ListFeeCalculationBaseKeys

> ResourceListOfFeeCalculationBaseKey ListFeeCalculationBaseKeys(string scope, string code, string? navTypeCode = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] ListFeeCalculationBaseKeys: List the keys the calculation base of a Fee can use.

List every key the CalculationBase of a Fee of the specified Fund can use, with the ids its FundConfiguration defines.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var navTypeCode = "navTypeCode_example";  // string? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
ResourceListOfFeeCalculationBaseKey result = apiInstance.ListFeeCalculationBaseKeys(scope, code, navTypeCode, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **navTypeCode** | **string?** | query | optional | When provided, lists the keys of a Fee against the specified NAV Type, with the bucket ids of the bucket sets that apply to it, otherwise the Primary NAV Type will be used. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the Fund and its FundConfiguration. Defaults to returning the latest version if not specified. |

### Return type

[ResourceListOfFeeCalculationBaseKey](../Model/ResourceListOfFeeCalculationBaseKey.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The keys the calculation base of a Fee of the requested Fund can use. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListFeeCalculationBaseKeysWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ResourceListOfFeeCalculationBaseKey> response = apiInstance.ListFeeCalculationBaseKeysWithHttpInfo(scope, code, navTypeCode, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listfees"></a>
## ListFees

> PagedResourceListOfFee ListFees(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? sortBy = null, List<string>? propertyKeys = null)

[EARLY ACCESS] ListFees: List Fees for a specified Fund.

List all the Fees matching a particular criteria.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
PagedResourceListOfFee result = apiInstance.ListFees(scope, code, effectiveAt, asAt, page, limit, filter, sortBy, propertyKeys);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to list the TimeVariant properties for the Fees. Defaults to the current LUSID              system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to list the Fees. Defaults to returning the latest version of each Fee if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing fees; this              value is returned from the previous call. If a pagination token is provided, the filter, effectiveAt              and asAt fields must not have changed since the original request. |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. Defaults to 100 if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the results.              For example, to filter on the treatment, specify \&quot;treatment eq &#39;Monthly&#39;\&quot;. For more information about filtering              results, see https://support.lusid.com/docs/filtering-information-retrieved-from-lusid. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of field names or properties to sort by, each suffixed by \&quot; ASC\&quot; or \&quot; DESC\&quot;.              The fields that can be sorted on are FeeCode, DisplayName, Description, Origin, CalculationBase, AccrualCurrency,              Treatment, TotalAnnualAccrualAmount, FeeRatePercentage, PayableFrequency, BusinessDayConvention, StartDate, EndDate,              NavTypeCode, FeeTypeId.Scope, FeeTypeId.Code, PortfolioId.Scope, PortfolioId.Code, AnchorDate.Day and AnchorDate.Month.              To sort on a property from the &#39;Fee&#39; domain, specify \&quot;Properties[{domain}/{scope}/{code}]\&quot;, for example              \&quot;Properties[Fee/Account/Id] ASC\&quot;. Sorting on any other field of a Fee returns a 400 that names the field. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the &#39;Fee&#39; domain to decorate onto each Fee.              These must take the format {domain}/{scope}/{code}, for example &#39;Fee/Account/Id&#39;. |

### Return type

[PagedResourceListOfFee](../Model/PagedResourceListOfFee.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested Fees. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListFeesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfFee> response = apiInstance.ListFeesWithHttpInfo(scope, code, effectiveAt, asAt, page, limit, filter, sortBy, propertyKeys);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listfundcalendar"></a>
## ListFundCalendar

> PagedResourceListOfFundCalendarEntry ListFundCalendar(string scope, string code, DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? sortBy = null, List<string>? propertyKeys = null)

[EARLY ACCESS] ListFundCalendar: List Fund Calendar.

List all the Calendar Entries associated with the Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
PagedResourceListOfFundCalendarEntry result = apiInstance.ListFundCalendar(scope, code, asAt, page, limit, filter, sortBy, propertyKeys);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to list the Calendar. Defaults to returning the latest version of each Calendar Entry if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing Calendar Entries; this              value is returned from the previous call. If a pagination token is provided, the filter, effectiveAt              and asAt fields must not have changed since the original request. |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. Defaults to 100 if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the results. For more information about filtering              results, see https://support.lusid.com/docs/filtering-information-retrieved-from-lusid. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of field names or properties to sort by, each suffixed by \&quot; ASC\&quot; or \&quot; DESC\&quot;. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the &#39;ClosedPeriod&#39; domain to decorate onto each item. |

### Return type

[PagedResourceListOfFundCalendarEntry](../Model/PagedResourceListOfFundCalendarEntry.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested Fund Calendar Entries. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListFundCalendarWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfFundCalendarEntry> response = apiInstance.ListFundCalendarWithHttpInfo(scope, code, asAt, page, limit, filter, sortBy, propertyKeys);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listfundcalendarentries"></a>
## ListFundCalendarEntries

> PagedResourceListOfFundCalendarEntries ListFundCalendarEntries(string scope, string code, DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? sortBy = null, List<string>? propertyKeys = null)

[EARLY ACCESS] ListFundCalendarEntries: List Fund Calendar Entries.

List all the Calendar Entries associated with the Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
PagedResourceListOfFundCalendarEntries result = apiInstance.ListFundCalendarEntries(scope, code, asAt, page, limit, filter, sortBy, propertyKeys);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to list the Calendar. Defaults to returning the latest version of each Calendar Entry if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing Calendar Entries; this              value is returned from the previous call. If a pagination token is provided, the filter, effectiveAt              and asAt fields must not have changed since the original request. |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. Defaults to 100 if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the results. For more information about filtering              results, see https://support.lusid.com/docs/filtering-information-retrieved-from-lusid. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of field names or properties to sort by, each suffixed by \&quot; ASC\&quot; or \&quot; DESC\&quot;. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the &#39;DiaryEntry&#39; domain to decorate onto each item. |

### Return type

[PagedResourceListOfFundCalendarEntries](../Model/PagedResourceListOfFundCalendarEntries.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested Fund Calendar Entries. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListFundCalendarEntriesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfFundCalendarEntries> response = apiInstance.ListFundCalendarEntriesWithHttpInfo(scope, code, asAt, page, limit, filter, sortBy, propertyKeys);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listfunds"></a>
## ListFunds

> PagedResourceListOfFund ListFunds(DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? sortBy = null, List<string>? propertyKeys = null)

[EARLY ACCESS] ListFunds: List Funds.

List all the Funds matching particular criteria.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
PagedResourceListOfFund result = apiInstance.ListFunds(effectiveAt, asAt, page, limit, filter, sortBy, propertyKeys);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to list the TimeVariant properties for the Funds. Defaults to the current LUSID              system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to list the Funds. Defaults to returning the latest version of each Fund if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing Funds; this              value is returned from the previous call. If a pagination token is provided, the filter, effectiveAt              and asAt fields must not have changed since the original request. |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. Defaults to 100 if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the results.              For example, to filter on the Fund code, specify \&quot;id.Code eq &#39;Fund1&#39;\&quot;. For more information about filtering              results, see https://support.lusid.com/docs/filtering-information-retrieved-from-lusid. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of field names or properties to sort by, each suffixed by \&quot; ASC\&quot; or \&quot; DESC\&quot; |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the &#39;Fund&#39; domain to decorate onto each Fund.              These must take the format {domain}/{scope}/{code}, for example &#39;Fund/Manager/Id&#39;. |

### Return type

[PagedResourceListOfFund](../Model/PagedResourceListOfFund.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested Funds. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListFundsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfFund> response = apiInstance.ListFundsWithHttpInfo(effectiveAt, asAt, page, limit, filter, sortBy, propertyKeys);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listnavactivityadjustments"></a>
## ListNavActivityAdjustments

> ResourceListOfNavActivityAdjustmentResponse ListNavActivityAdjustments(string scope, string code, string valuationPointCode, string? navTypeCode = null, DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, string? valuationPointCodeVariant = null)

[EARLY ACCESS] ListNavActivityAdjustments: List NAV adjustment activities applied to a valuation point

Lists the NAV adjustment activities applied to the specified valuation point for a Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointCode = "valuationPointCode_example";  // string
var navTypeCode = "navTypeCode_example";  // string? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var valuationPointCodeVariant = "valuationPointCodeVariant_example";  // string? (optional)
ResourceListOfNavActivityAdjustmentResponse result = apiInstance.ListNavActivityAdjustments(scope, code, valuationPointCode, navTypeCode, asAt, page, limit, filter, valuationPointCodeVariant);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope is the unique identifier for the given Fund. |
| **valuationPointCode** | **string** | query | **required** | Fetch all NAV adjustment activities for this valuation point. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to list the Nav activity adjustments. Defaults to returning the latest version of each adjustment if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing Nav activity adjustments; this              value is returned from the previous call. If a pagination token is provided, the filter,              and asAt fields must not have changed since the original request. |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. Defaults to 100 if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the result set. Read more about filtering results from LUSID here https://support.lusid.com/filtering-results-from-lusid. |
| **valuationPointCodeVariant** | **string?** | query | optional | The variant of the valuation point used in the request. Together with the valuation point code marks the unique branch for the NavType. |

### Return type

[ResourceListOfNavActivityAdjustmentResponse](../Model/ResourceListOfNavActivityAdjustmentResponse.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested NAV activity adjustments for the specific valuation point and Nav type for the Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListNavActivityAdjustmentsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ResourceListOfNavActivityAdjustmentResponse> response = apiInstance.ListNavActivityAdjustmentsWithHttpInfo(scope, code, valuationPointCode, navTypeCode, asAt, page, limit, filter, valuationPointCodeVariant);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listpartnerallocationtables"></a>
## ListPartnerAllocationTables

> PagedResourceListOfPartnerAllocationTableSummary ListPartnerAllocationTables(string scope, string code, DateTimeOffset? asAt = null, string? page = null, int? limit = null)

[EARLY ACCESS] ListPartnerAllocationTables: [EXPERIMENTAL] ListPartnerAllocationTables: List the partner allocation tables of the Fund.

List the partner allocation tables of the Fund a page at a time, by period start, then period end, then code. Each  table is listed without its rows, with how many it has. Get a table to read its rows.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
PagedResourceListOfPartnerAllocationTableSummary result = apiInstance.ListPartnerAllocationTables(scope, code, asAt, page, limit);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to list the tables. Defaults to return the latest version of each if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing the tables; this value is returned from the previous call.              If a pagination token is provided, the asAt field must not have changed since the original request. |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. Defaults to 100 if not specified, which is also the most a page holds. |

### Return type

[PagedResourceListOfPartnerAllocationTableSummary](../Model/PagedResourceListOfPartnerAllocationTableSummary.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The partner allocation tables of the Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListPartnerAllocationTablesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfPartnerAllocationTableSummary> response = apiInstance.ListPartnerAllocationTablesWithHttpInfo(scope, code, asAt, page, limit);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listpartnercapitalaccounts"></a>
## ListPartnerCapitalAccounts

> ResourceListWithWarningsOfPartnerCapitalAccount ListPartnerCapitalAccounts(string scope, string code, DateTimeOffset? periodStart = null, DateTimeOffset? periodEnd = null, string? navTypeCode = null, DateTimeOffset? asAt = null, string? page = null, int? limit = null)

[EARLY ACCESS] ListPartnerCapitalAccounts: [EARLY ACCESS] ListPartnerCapitalAccounts: List the capital account statements of a fund's partners.

The capital account statement of every open partner on the fund's register over a period, paged in  register order.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var periodStart = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var periodEnd = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
ResourceListWithWarningsOfPartnerCapitalAccount result = apiInstance.ListPartnerCapitalAccounts(scope, code, periodStart, periodEnd, navTypeCode, asAt, page, limit);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **periodStart** | **DateTimeOffset?** | query | optional | The effective datetime the statement period opens at. Defaults to the start of the quarter containing the period end. |
| **periodEnd** | **DateTimeOffset?** | query | optional | The effective datetime the statement period closes at. Defaults to the current LUSID system datetime. |
| **navTypeCode** | **string?** | query | optional | The NAV type to read the register and ledger under. Defaults to the fund&#39;s primary NAV type. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the fund. Defaults to returning the latest version if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing statements from a previous call. This value is returned from the previous call. |
| **limit** | **int?** | query | optional | When paginating, limit the number of returned results to this many. Defaults to 100 if not specified. |

### Return type

[ResourceListWithWarningsOfPartnerCapitalAccount](../Model/ResourceListWithWarningsOfPartnerCapitalAccount.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The capital account statements of the fund&#39;s partners over the period. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListPartnerCapitalAccountsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ResourceListWithWarningsOfPartnerCapitalAccount> response = apiInstance.ListPartnerCapitalAccountsWithHttpInfo(scope, code, periodStart, periodEnd, navTypeCode, asAt, page, limit);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listpartnerstatements"></a>
## ListPartnerStatements

> ResourceListOfPartnerStatement ListPartnerStatements(string scope, string code, string investorRecordId)

[EARLY ACCESS] ListPartnerStatements: [EXPERIMENTAL] ListPartnerStatements: List the statements produced for a partner.

List every statement produced for the partner on this Fund, most recent first.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var investorRecordId = "investorRecordId_example";  // string
ResourceListOfPartnerStatement result = apiInstance.ListPartnerStatements(scope, code, investorRecordId);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **investorRecordId** | **string** | path | **required** | The investor record the statements are for. |

### Return type

[ResourceListOfPartnerStatement](../Model/ResourceListOfPartnerStatement.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The statements produced for the partner. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListPartnerStatementsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ResourceListOfPartnerStatement> response = apiInstance.ListPartnerStatementsWithHttpInfo(scope, code, investorRecordId);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listtaxchanges"></a>
## ListTaxChanges

> PagedResourceListOfTaxChange ListTaxChanges(string scope, string code, DateTimeOffset fromAsAt, DateTimeOffset? toAsAt = null, DateTimeOrCutLabel? effectiveAt = null, string? taxPeriod = null, string? level = null, string? cause = null, string? itemId = null, int? limit = null, string? page = null)

[EARLY ACCESS] ListTaxChanges: [EARLY ACCESS] ListTaxChanges: List what changed in the tax records of a Fund between two asAt times.

Compares the tax records of one tax period as they stood at fromAsAt with how they stand at toAsAt, and returns one row for each item that differs: a return line, a provision, a pool record, a holding, a disposal match or a classification. Each row carries the item's figures at both asAt times, the tax period and whether its return was Final at toAsAt, and the changes written between the two asAt times that explain it. Where no cause can be attributed the causes are empty, and where several changes explain a row all of them are returned. Pass level and itemId to compare one item. An acknowledgement of a Final return's late changes that was recorded after fromAsAt and no later than toAsAt is a row as well, at the level Acknowledgement, with who acknowledged, when and why as its cause. A Fund outside the UK chargeable gains regime has no rows. The two asAt times may be at most 31 days apart, and a read that finds more than 2,000 changed items is refused: narrow it with level, cause or itemId. A read is also refused where the provisions of more than 12 valuation points may have changed between the two asAt times and are not approved, since each of those is computed again from the Fund's records: bring the two asAt times closer together, or pass a level other than Provision. An instrument event is read only where the Fund holds or has traded its instrument. An event on an instrument held only through holdings adjustments and no longer held at the period end is not read, nor is an event a corporate action source inherits from another source: neither is named as a cause, and a provision changed only by one is not listed. The rows of a list are kept for up to 10 minutes for the user who read them, so that its later pages do not read the Fund again: a change to what that user is entitled to read is applied to a list already started only after that time.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var fromAsAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset
var toAsAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var taxPeriod = "taxPeriod_example";  // string? (optional)
var level = "level_example";  // string? (optional)
var cause = "cause_example";  // string? (optional)
var itemId = "itemId_example";  // string? (optional)
var limit = 56;  // int? (optional)
var page = "page_example";  // string? (optional)
PagedResourceListOfTaxChange result = apiInstance.ListTaxChanges(scope, code, fromAsAt, toAsAt, effectiveAt, taxPeriod, level, cause, itemId, limit, page);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **fromAsAt** | **DateTimeOffset** | query | **required** | The earlier asAt datetime: the version of the tax records to compare from. |
| **toAsAt** | **DateTimeOffset?** | query | optional | The later asAt datetime: the version of the tax records to compare to. Defaults to the latest version if not specified. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label that selects the tax period. Defaults to the current LUSID system datetime if not specified. |
| **taxPeriod** | **string?** | query | optional | An optional tax period label, a calendar year as four digits, that overrides the period selected by effectiveAt. |
| **level** | **string?** | query | optional | Return only the rows at this level. Available values: ReturnLine, Provision, PoolRecord, Holding, DisposalMatch, Classification, Acknowledgement. |
| **cause** | **string?** | query | optional | Return only the rows with a cause of this type. Available values: TransactionAdded, TransactionAmended, TransactionCancelled, InstrumentEvent, Price, Classification, Override, ConfigurationVersion, Acknowledgement, or Unattributed for the rows with no cause. |
| **itemId** | **string?** | query | optional | Return only the row of the item with this id, as given by a row&#39;s itemId. |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. Defaults to 100 if not specified. At most 500. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing changes; this value is returned from the previous call. If a pagination token is provided, the fromAsAt, toAsAt, effectiveAt, taxPeriod, level, cause and itemId fields must not have changed since the original request. |

### Return type

[PagedResourceListOfTaxChange](../Model/PagedResourceListOfTaxChange.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The changes to the tax records of the requested Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListTaxChangesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfTaxChange> response = apiInstance.ListTaxChangesWithHttpInfo(scope, code, fromAsAt, toAsAt, effectiveAt, taxPeriod, level, cause, itemId, limit, page);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listtaxclients"></a>
## ListTaxClients

> ResourceListOfTaxClient ListTaxClients(DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] ListTaxClients: [EARLY ACCESS] ListTaxClients: List the clients of the tax area.

Lists the clients the caller can choose between on the tax pages. A client is a company: a Fund that holds  member Funds in a fund structure and is inside the UK chargeable gains regime. Each is identified by the scope  and code of its own Fund, which is the client ListTaxExceptionsAcrossFunds reports on a row, and carries the  member Funds it holds. Only companies and member Funds the caller is entitled to read are returned, ordered by  scope and code. The list is empty when there is none.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
ResourceListOfTaxClient result = apiInstance.ListTaxClients(effectiveAt, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to read the Funds and the fund structures. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the Funds and the fund structures. Defaults to returning the latest version if not specified. |

### Return type

[ResourceListOfTaxClient](../Model/ResourceListOfTaxClient.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The clients of the tax area the caller can see. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListTaxClientsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ResourceListOfTaxClient> response = apiInstance.ListTaxClientsWithHttpInfo(effectiveAt, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listtaxcostrecords"></a>
## ListTaxCostRecords

> PagedResourceListOfTaxCostRecord ListTaxCostRecords(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? sortBy = null)

[EXPERIMENTAL] ListTaxCostRecords: [EXPERIMENTAL] ListTaxCostRecords: List Tax Cost Records for a specified Fund.

List all the Tax Cost Records matching a particular criteria.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
PagedResourceListOfTaxCostRecord result = apiInstance.ListTaxCostRecords(scope, code, effectiveAt, asAt, page, limit, filter, sortBy);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to list the Tax Cost Records. Defaults to the current LUSID              system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to list the Tax Cost Records. Defaults to returning the latest version of each record if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing Tax Cost Records; this              value is returned from the previous call. If a pagination token is provided, the filter, effectiveAt              and asAt fields must not have changed since the original request. |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. Defaults to 100 if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the results.              For example, to filter on the portfolio code, specify \&quot;portfolioCode eq &#39;MyPortfolio&#39;\&quot;. For more information about filtering              results, see https://support.lusid.com/docs/filtering-information-retrieved-from-lusid. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of field names to sort by, each suffixed by \&quot; ASC\&quot; or \&quot; DESC\&quot; |

### Return type

[PagedResourceListOfTaxCostRecord](../Model/PagedResourceListOfTaxCostRecord.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested Tax Cost Records. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListTaxCostRecordsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfTaxCostRecord> response = apiInstance.ListTaxCostRecordsWithHttpInfo(scope, code, effectiveAt, asAt, page, limit, filter, sortBy);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listtaxexceptions"></a>
## ListTaxExceptions

> ResourceListOfTaxExceptionItem ListTaxExceptions(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] ListTaxExceptions: [EARLY ACCESS] ListTaxExceptions: List the open tax exceptions of a Fund.

Lists the conditions blocking, or casting doubt on, the Fund's tax computation at the given effective and asAt  datetimes, ordered by tax at stake descending with unknown amounts last. A Fund outside the UK chargeable gains  regime has no exceptions.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
ResourceListOfTaxExceptionItem result = apiInstance.ListTaxExceptions(scope, code, effectiveAt, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to read the Fund. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the Fund. Defaults to returning the latest version if not specified. |

### Return type

[ResourceListOfTaxExceptionItem](../Model/ResourceListOfTaxExceptionItem.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The open tax exceptions of the requested Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListTaxExceptionsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ResourceListOfTaxExceptionItem> response = apiInstance.ListTaxExceptionsWithHttpInfo(scope, code, effectiveAt, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listtaxexceptionsacrossfunds"></a>
## ListTaxExceptionsAcrossFunds

> ResourceListOfFundTaxExceptionItem ListTaxExceptionsAcrossFunds(DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? rootCause = null, string? clientScope = null, string? clientCode = null)

[EARLY ACCESS] ListTaxExceptionsAcrossFunds: [EARLY ACCESS] ListTaxExceptionsAcrossFunds: List the open tax exceptions across every Fund.

Lists the conditions blocking, or casting doubt on, the tax computation of every Fund the caller can see, each  row carrying the Fund and, where known, the client that owns it, identified as ListTaxClients identifies it.  Rows are ordered by tax at stake descending with unknown amounts last. Funds outside the UK chargeable gains  regime contribute no rows. Restricting the exceptions to a client keeps those of the company itself and of the  member Funds that carry it as their client.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var rootCause = "rootCause_example";  // string? (optional)
var clientScope = "clientScope_example";  // string? (optional)
var clientCode = "clientCode_example";  // string? (optional)
ResourceListOfFundTaxExceptionItem result = apiInstance.ListTaxExceptionsAcrossFunds(effectiveAt, asAt, rootCause, clientScope, clientCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to read the Funds. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the Funds. Defaults to returning the latest version if not specified. |
| **rootCause** | **string?** | query | optional | Optionally, the root cause code to restrict the exceptions to, for example \&quot;PoolOutOfSync\&quot;. Defaults to all root causes. |
| **clientScope** | **string?** | query | optional | Optionally, the scope of the client to restrict the exceptions to, as ListTaxClients identifies it. Supply it together with the clientCode. Defaults to all clients. |
| **clientCode** | **string?** | query | optional | Optionally, the code of the client to restrict the exceptions to, as ListTaxClients identifies it. Supply it together with the clientScope. Defaults to all clients. |

### Return type

[ResourceListOfFundTaxExceptionItem](../Model/ResourceListOfFundTaxExceptionItem.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The open tax exceptions across the Funds the caller can see. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListTaxExceptionsAcrossFundsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ResourceListOfFundTaxExceptionItem> response = apiInstance.ListTaxExceptionsAcrossFundsWithHttpInfo(effectiveAt, asAt, rootCause, clientScope, clientCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listtaxlatechanges"></a>
## ListTaxLateChanges

> PagedResourceListOfTaxChange ListTaxLateChanges(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? taxPeriod = null, string? level = null, string? cause = null, string? itemId = null, int? limit = null, string? page = null)

[EARLY ACCESS] ListTaxLateChanges: [EARLY ACCESS] ListTaxLateChanges: List the items of a tax period that changed after its tax return went Final.

Compares the tax records of one tax period as they stood when its return went Final with how they stand at asAt, and returns one row for each item that differs: a return line, a provision, a pool record, a holding, a disposal match or a classification. These are the items the impact of GetTaxLateChangeImpact counts, with each item's figures before and after and the changes that explain it. Each acknowledgement recorded with AcknowledgeTaxLateChanges by asAt is a row as well, at the level Acknowledgement, with who acknowledged, when and why as its cause; these rows are not among the items the impact counts. A return that is not Final has no rows. Where the provisions of more than 12 valuation points would have to be computed again they are left out of the comparison. A read that finds more than 2,000 items after the filters are applied is refused: narrow it with level, cause or itemId.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var taxPeriod = "taxPeriod_example";  // string? (optional)
var level = "level_example";  // string? (optional)
var cause = "cause_example";  // string? (optional)
var itemId = "itemId_example";  // string? (optional)
var limit = 56;  // int? (optional)
var page = "page_example";  // string? (optional)
PagedResourceListOfTaxChange result = apiInstance.ListTaxLateChanges(scope, code, effectiveAt, asAt, taxPeriod, level, cause, itemId, limit, page);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label that selects the tax period. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the tax records as they stand. Defaults to the latest version if not specified. |
| **taxPeriod** | **string?** | query | optional | An optional tax period label, a calendar year as four digits, that overrides the period selected by effectiveAt. |
| **level** | **string?** | query | optional | Return only the rows at this level. Available values: ReturnLine, Provision, PoolRecord, Holding, DisposalMatch, Classification, Acknowledgement. |
| **cause** | **string?** | query | optional | Return only the rows with a cause of this type. Available values: TransactionAdded, TransactionAmended, TransactionCancelled, InstrumentEvent, Price, Classification, Override, ConfigurationVersion, Acknowledgement, or Unattributed for the rows with no cause. |
| **itemId** | **string?** | query | optional | Return only the row of the item with this id, as given by a row&#39;s itemId. |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. Defaults to 100 if not specified. At most 500. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing late changes; this value is returned from the previous call. If a pagination token is provided, the effectiveAt, asAt, taxPeriod, level, cause and itemId fields must not have changed since the original request. |

### Return type

[PagedResourceListOfTaxChange](../Model/PagedResourceListOfTaxChange.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The items of the tax period that changed after its tax return went Final. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListTaxLateChangesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfTaxChange> response = apiInstance.ListTaxLateChangesWithHttpInfo(scope, code, effectiveAt, asAt, taxPeriod, level, cause, itemId, limit, page);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listtaxprovisions"></a>
## ListTaxProvisions

> ResourceListOfTaxProvision ListTaxProvisions(string scope, string code, DateTimeOffset? fromEffectiveAt = null, DateTimeOffset? toEffectiveAt = null, DateTimeOffset? asAt = null, string? navTypeCode = null)

[EARLY ACCESS] ListTaxProvisions: [EARLY ACCESS] ListTaxProvisions: List the deferred-tax provisions of a Fund.

Returns the deferred-tax provision of every Valuation Point whose effective date lies in the window, oldest first.  Unapproved Valuation Points are estimated live, so the window may cover at most 100 Valuation Points. Until tax  elections can be configured on the Fund every provision is struck under the default elections: a 20% rate,  indexation allowance applied and losses carried forward.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var fromEffectiveAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var toEffectiveAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
ResourceListOfTaxProvision result = apiInstance.ListTaxProvisions(scope, code, fromEffectiveAt, toEffectiveAt, asAt, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **fromEffectiveAt** | **DateTimeOffset?** | query | optional | The lower bound effective datetime (inclusive) of the Valuation Points to include. Defaults to the start of the Fund if not specified. |
| **toEffectiveAt** | **DateTimeOffset?** | query | optional | The upper bound effective datetime (inclusive) of the Valuation Points to include. Defaults to the latest Valuation Point if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the provisions. Defaults to returning the latest version if not specified. |
| **navTypeCode** | **string?** | query | optional | When provided, the provisions of the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[ResourceListOfTaxProvision](../Model/ResourceListOfTaxProvision.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The deferred-tax provisions of the Fund&#39;s Valuation Points in the window |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListTaxProvisionsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ResourceListOfTaxProvision> response = apiInstance.ListTaxProvisionsWithHttpInfo(scope, code, fromEffectiveAt, toEffectiveAt, asAt, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listtaxtakeonrecords"></a>
## ListTaxTakeOnRecords

> ResourceListOfTaxTakeOnLoadedRecord ListTaxTakeOnRecords(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null)

[EARLY ACCESS] ListTaxTakeOnRecords: [EARLY ACCESS] ListTaxTakeOnRecords: List the chargeable gains take-on of a Fund or company as it was loaded.

Returns the tax lots, and the additions to 1982 holdings, of the latest take-on loaded for each instrument on or before the take-on date, as they were loaded. These are the expected side of the take-on reconciliation.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
ResourceListOfTaxTakeOnLoadedRecord result = apiInstance.ListTaxTakeOnRecords(scope, code, effectiveAt, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label of the take-on date. Defaults to the current LUSID system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the records. Defaults to returning the latest version if not specified. |

### Return type

[ResourceListOfTaxTakeOnLoadedRecord](../Model/ResourceListOfTaxTakeOnLoadedRecord.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The take-on records as loaded. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListTaxTakeOnRecordsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ResourceListOfTaxTakeOnLoadedRecord> response = apiInstance.ListTaxTakeOnRecordsWithHttpInfo(scope, code, effectiveAt, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listvaluationpointcomplexmarketdata"></a>
## ListValuationPointComplexMarketData

> ValuationPointResourceListOfAccountedComplexMarketData ListValuationPointComplexMarketData(string scope, string code, ValuationPointDataQueryParameters valuationPointDataQueryParameters, DateTimeOffset? asAt = null, int? limit = null, string? page = null, string? navTypeCode = null, string? timeZone = null)

[EARLY ACCESS] ListValuationPointComplexMarketData: List the Complex Market Data for the given Fund and Valuation Point.

Lists the complex market data that the valuation of the specified Valuation Point consumed for a Fund,  including any items added via a Complex Close (Post-Close Activity).                Complex market data that is available but that the valuation did not consume is not listed, so a Fund whose holdings are all priced from quotes returns no rows.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointDataQueryParameters = new ValuationPointDataQueryParameters(); // ValuationPointDataQueryParameters
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var limit = 56;  // int? (optional)
var page = "page_example";  // string? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
var timeZone = "timeZone_example";  // string? (optional)
ValuationPointResourceListOfAccountedComplexMarketData result = apiInstance.ListValuationPointComplexMarketData(scope, code, valuationPointDataQueryParameters, asAt, limit, page, navTypeCode, timeZone);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **valuationPointDataQueryParameters** | [ValuationPointDataQueryParameters](../Model/ValuationPointDataQueryParameters.md) | body | **required** | The arguments to use for querying the complex market data. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve complex market data. Defaults to returning the latest version               of each item if not specified. |
| **limit** | **int?** | query | optional | When paginating, limit the number of returned results to this many. Defaults to 100 if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing complex market data from a previous call to ListValuationPointComplexMarketData. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **timeZone** | **string?** | query | optional | The IANA time zone identifier (e.g. \&quot;Asia/Hong_Kong\&quot;) the valuation runs in.               Defaults to UTC. The time zones of the portfolios of the Fund are not used. |

### Return type

[ValuationPointResourceListOfAccountedComplexMarketData](../Model/ValuationPointResourceListOfAccountedComplexMarketData.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The requested complex market data for the specified Valuation Point for a Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListValuationPointComplexMarketDataWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ValuationPointResourceListOfAccountedComplexMarketData> response = apiInstance.ListValuationPointComplexMarketDataWithHttpInfo(scope, code, valuationPointDataQueryParameters, asAt, limit, page, navTypeCode, timeZone);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listvaluationpointinstrumentevents"></a>
## ListValuationPointInstrumentEvents

> PagedResourceListOfValuationPointInstrumentEvent ListValuationPointInstrumentEvents(string scope, string code, string valuationPointCode, string? navTypeCode = null, DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? sortBy = null, string? valuationPointCodeVariant = null)

[EARLY ACCESS] ListValuationPointInstrumentEvents: List the instrument events of a valuation point

Lists the stored instrument events that a Valuation Point of a Fund uses, one for each stored event, and says  whether each was in the Valuation Point when it was struck or was added by a NAV activity adjustment.  An added event carries the asAt and source of its adjustment, so that it can be sent to the NAV activity  adjustment upsert or delete. Events that are generated from an instrument are not listed.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointCode = "valuationPointCode_example";  // string
var navTypeCode = "navTypeCode_example";  // string? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
var valuationPointCodeVariant = "valuationPointCodeVariant_example";  // string? (optional)
PagedResourceListOfValuationPointInstrumentEvent result = apiInstance.ListValuationPointInstrumentEvents(scope, code, valuationPointCode, navTypeCode, asAt, page, limit, filter, sortBy, valuationPointCodeVariant);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope is the unique identifier for the given Fund. |
| **valuationPointCode** | **string** | query | **required** | The code of the Valuation Point to list the instrument events of. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to list the instrument events. Defaults to the latest datetime if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing instrument events; this              value is returned from the previous call. If a pagination token is provided, the valuationPointCode,              navTypeCode, valuationPointCodeVariant, filter, sortBy and asAt fields must not have changed since the original request. |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. Defaults to 100 if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the result set. Read more about filtering results from LUSID here https://support.lusid.com/filtering-results-from-lusid. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of field names to sort by, each suffixed by \&quot; ASC\&quot; or \&quot; DESC\&quot;. |
| **valuationPointCodeVariant** | **string?** | query | optional | The variant of the valuation point used in the request. Together with the valuation point code marks the unique branch for the NavType. |

### Return type

[PagedResourceListOfValuationPointInstrumentEvent](../Model/PagedResourceListOfValuationPointInstrumentEvent.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The stored instrument events used by the specified valuation point for the Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListValuationPointInstrumentEventsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfValuationPointInstrumentEvent> response = apiInstance.ListValuationPointInstrumentEventsWithHttpInfo(scope, code, valuationPointCode, navTypeCode, asAt, page, limit, filter, sortBy, valuationPointCodeVariant);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listvaluationpointinstruments"></a>
## ListValuationPointInstruments

> PagedResourceListOfValuationPointInstrument ListValuationPointInstruments(string scope, string code, string valuationPointCode, string? navTypeCode = null, DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? sortBy = null, List<string>? instrumentPropertyKeys = null, string? valuationPointCodeVariant = null)

[EARLY ACCESS] ListValuationPointInstruments: List Instruments inside a valuation point

Lists the Instruments linked to Transactions within a Valuation Point for a Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointCode = "valuationPointCode_example";  // string
var navTypeCode = "navTypeCode_example";  // string? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var sortBy = new List<string>?(); // List<string>? (optional)
var instrumentPropertyKeys = new List<string>?(); // List<string>? (optional)
var valuationPointCodeVariant = "valuationPointCodeVariant_example";  // string? (optional)
PagedResourceListOfValuationPointInstrument result = apiInstance.ListValuationPointInstruments(scope, code, valuationPointCode, navTypeCode, asAt, page, limit, filter, sortBy, instrumentPropertyKeys, valuationPointCodeVariant);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope is the unique identifier for the given Fund. |
| **valuationPointCode** | **string** | query | **required** | Fetch all instruments for this valuation point. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to list the instruments. Defaults to returning the latest version of each instrument if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing instruments; this              value is returned from the previous call. If a pagination token is provided, the filter,              and asAt fields must not have changed since the original request. |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. Defaults to 100 if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the result set. Read more about filtering results from LUSID here https://support.lusid.com/filtering-results-from-lusid. |
| **sortBy** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of field names or properties to sort by, each suffixed by \&quot; ASC\&quot; or \&quot; DESC\&quot;. |
| **instrumentPropertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the &#39;Instrument&#39; domain to decorate onto              instruments, or from any domain that supports relationships to decorate onto related entities.              These must have the format {domain}/{scope}/{code}, for example &#39;Instrument/system/Name&#39;. |
| **valuationPointCodeVariant** | **string?** | query | optional | The variant of the valuation point used in the request. Together with the valuation point code marks the unique branch for the NavType. |

### Return type

[PagedResourceListOfValuationPointInstrument](../Model/PagedResourceListOfValuationPointInstrument.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The instruments held at the specified valuation point for the Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListValuationPointInstrumentsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfValuationPointInstrument> response = apiInstance.ListValuationPointInstrumentsWithHttpInfo(scope, code, valuationPointCode, navTypeCode, asAt, page, limit, filter, sortBy, instrumentPropertyKeys, valuationPointCodeVariant);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="listvaluationpointoverview"></a>
## ListValuationPointOverview

> PagedResourceListOfValuationPointOverview ListValuationPointOverview(string scope, string code, DateTimeOrCutLabel? effectiveAt = null, DateTimeOffset? asAt = null, string? page = null, int? limit = null, string? filter = null, List<string>? propertyKeys = null, string? navTypeCode = null)

[EARLY ACCESS] ListValuationPointOverview: List Valuation Points Overview for a given Fund.

List the overview of all the Valuation Points that match the given criteria for a given Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var page = "page_example";  // string? (optional)
var limit = 56;  // int? (optional)
var filter = "filter_example";  // string? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
PagedResourceListOfValuationPointOverview result = apiInstance.ListValuationPointOverview(scope, code, effectiveAt, asAt, page, limit, filter, propertyKeys, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label at which to list the TimeVariant properties for the Valuation Points. Defaults to the current LUSID              system datetime if not specified. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to list the Valuation Points. Defaults to returning the latest version of each Valuation Point if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to continue listing Valuation Points; this              value is returned from the previous call. If a pagination token is provided, the filter, effectiveAt              and asAt fields must not have changed since the original request. |
| **limit** | **int?** | query | optional | When paginating, limit the results to this number. Defaults to 100 if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the results by.              For example, to filter on the NAV, specify \&quot;NAV gt 300\&quot;. For more information about filtering              results, see https://support.lusid.com/docs/filtering-information-retrieved-from-lusid. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys from the &#39;DiaryEntry&#39; domain to decorate onto each ValuationPoint.              These must take the format {domain}/{scope}/{code}, for example &#39;DiaryEntry/ValuationPoint/Id&#39;. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[PagedResourceListOfValuationPointOverview](../Model/PagedResourceListOfValuationPointOverview.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The overviews of the requested Valuation Points. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ListValuationPointOverviewWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PagedResourceListOfValuationPointOverview> response = apiInstance.ListValuationPointOverviewWithHttpInfo(scope, code, effectiveAt, asAt, page, limit, filter, propertyKeys, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="patchfee"></a>
## PatchFee

> Fee PatchFee(string scope, string code, string feeCode, List<Operation> operation)

[EARLY ACCESS] PatchFee: Patch Fee.

Create or update certain fields for a particular Fee.  The behaviour is defined by the JSON Patch specification.    Currently supported fields are: EndDate, ShareClasses.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var feeCode = "feeCode_example";  // string
var operation = new List<Operation>(); // List<Operation>
Fee result = apiInstance.PatchFee(scope, code, feeCode, operation);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **feeCode** | **string** | path | **required** | The code of the Fee. |
| **operation** | [List&lt;Operation&gt;](../Model/Operation.md) | body | **required** | The json patch document. For more information see: https://datatracker.ietf.org/doc/html/rfc6902. |

### Return type

[Fee](../Model/Fee.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The newly patched Fee. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the PatchFeeWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Fee> response = apiInstance.PatchFeeWithHttpInfo(scope, code, feeCode, operation);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="patchfund"></a>
## PatchFund

> Fund PatchFund(string scope, string code, List<Operation> operation, DateTimeOrCutLabel? effectiveAt = null)

[EARLY ACCESS] PatchFund: Patch a Fund.

Update fields on a Fund.  The behaviour is defined by the JSON Patch specification.    Currently supported fields are: ShortCode, DisplayName, Description, BaseCurrency, PortfolioIds, FundConfigurationId, ShareClassInstruments, Type, TaxTransparency, InceptionDate, DecimalPlaces, ShareClassClosureTolerance, PrimaryNavType, AdditionalNavTypes, ShareClasses, PricingMethodology, ReportingPrices, DealingEstimates, WhtParameters, ValuationTemplateId, PartnershipAccountingPortfolioId, TimeZoneConventions.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var operation = new List<Operation>(); // List<Operation>
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
Fund result = apiInstance.PatchFund(scope, code, operation, effectiveAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **operation** | [List&lt;Operation&gt;](../Model/Operation.md) | body | **required** | The json patch document. For more information see: https://datatracker.ietf.org/doc/html/rfc6902. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label from which the patch applies. If not specified, the patch applies for all time.              Only displayName, description, pricingMethodology, reportingPrices and dealingEstimates, or a field inside the first              and last, can be patched with an effectiveAt, and the Fund is returned as at that datetime.              A value patched with an effectiveAt stays in force from that datetime. A later patch of the same field without an effectiveAt              changes it only before that datetime; to change it from that datetime, patch it again with the same effectiveAt.              A field patched with an effectiveAt merges over the block in force at that datetime and does not carry into a version of              the block that starts later: a whole pricingMethodology or dealingEstimates set from a later datetime keeps its own values. |

### Return type

[Fund](../Model/Fund.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the PatchFundWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Fund> response = apiInstance.PatchFundWithHttpInfo(scope, code, operation, effectiveAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="patchnavtype"></a>
## PatchNavType

> Fund PatchNavType(string scope, string code, string navTypeCode, List<Operation> operation, DateTimeOrCutLabel? effectiveAt = null)

[EXPERIMENTAL] PatchNavType: Patch a NAV type of a Fund.

Update fields on one NAV type of a Fund, primary or additional, named by its code. Each path names one field of the NAV type, for example /transactionExclusionFilter; a list or an object inside the NAV type is replaced whole. The change is validated, and applied to the NAV type's derived portfolios, as replacing the whole NAV type with PatchFund is. The other NAV types of the Fund are not changed. The code and leaderNavTypeCode cannot be changed, an inactive NAV type cannot be patched, and NAV types cannot be added or removed here. A NAV type that has a Final valuation point can still be patched, as it can with PatchFund, and the patch does not change its existing valuation points. The taxLotSelectionCostBasis, accountingMethod and amortisationMethod are the exception: once the NAV type has a Final valuation point, each is changed only with an effectiveAt, in a patch of those fields alone. The effectiveAt can be inside a Final period: a Final valuation point keeps its figures and the difference is trued up in the next open valuation point.  The behaviour is defined by the JSON Patch specification.    Currently supported fields are: DisplayName, Description, ChartOfAccountsId, PostingModuleCodes, CleardownModuleCodes, SettlementConfiguration, ValuationRecipeId, HoldingRecipeId, AccountingMethod, SubHoldingKeys, AmortisationMethod, TransactionTypeScope, CashGainLossCalculationDate, AmortisationRuleSetId, TransactionTemplateScope, TransactionExclusionFilter, PricingBasis, SwingPricing, NotionalDealingCostTableId, ValuationTemplateId, ChargeableGainsRegime, LossDeferralRegime, CashCostReliefMethod, AmortisationHorizon, ShareClassClosureResidualAccount, TaxLotSelectionCostBasis.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var navTypeCode = "navTypeCode_example";  // string
var operation = new List<Operation>(); // List<Operation>
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
Fund result = apiInstance.PatchNavType(scope, code, navTypeCode, operation, effectiveAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **navTypeCode** | **string** | path | **required** | The code of the NAV type to patch. |
| **operation** | [List&lt;Operation&gt;](../Model/Operation.md) | body | **required** | The json patch document, with paths relative to the NAV type. For more information see: https://datatracker.ietf.org/doc/html/rfc6902. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label from which a change to the taxLotSelectionCostBasis, accountingMethod or amortisationMethod applies. Without it such a change applies to the whole history of the NAV type, which is allowed only until the NAV type&#39;s first Final valuation point. After that it is required, and those must be the only fields in the patch. Disposals before it keep the lots they relieved and amortisation booked to it is kept. It can be on or before a Final valuation point: that valuation point keeps its figures, and the difference the change makes to its period is trued up in the next open valuation point. No other field of a NAV type can be patched with an effectiveAt. |

### Return type

[Fund](../Model/Fund.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated Fund. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the PatchNavTypeWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Fund> response = apiInstance.PatchNavTypeWithHttpInfo(scope, code, navTypeCode, operation, effectiveAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="producepartnerstatement"></a>
## ProducePartnerStatement

> PartnerStatement ProducePartnerStatement(string scope, string code, string investorRecordId, PartnerStatementRequest partnerStatementRequest, DateTimeOffset? asAt = null)

[EARLY ACCESS] ProducePartnerStatement: [EXPERIMENTAL] ProducePartnerStatement: Produce a partner's capital statement for a period.

Produce the capital account statement of one partner for the period: opening capital, contributions,  distributions, allocated income, carry and fees, and closing capital. The statement is kept so later  statements for the same period can be compared against it.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var investorRecordId = "investorRecordId_example";  // string
var partnerStatementRequest = new PartnerStatementRequest(); // PartnerStatementRequest
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
PartnerStatement result = apiInstance.ProducePartnerStatement(scope, code, investorRecordId, partnerStatementRequest, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **investorRecordId** | **string** | path | **required** | The investor record the statement is for. |
| **partnerStatementRequest** | [PartnerStatementRequest](../Model/PartnerStatementRequest.md) | body | **required** | The statement period. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the Fund. Defaults to return the latest version if not specified. |

### Return type

[PartnerStatement](../Model/PartnerStatement.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The partner&#39;s statement for the period. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ProducePartnerStatementWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PartnerStatement> response = apiInstance.ProducePartnerStatementWithHttpInfo(scope, code, investorRecordId, partnerStatementRequest, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="querycashstatement"></a>
## QueryCashStatement

> ValuationPointResourceListOfFundCashStatementRow QueryCashStatement(string scope, string code, QueryFundCashStatementParameters queryFundCashStatementParameters, DateTimeOffset? asAt = null, string? filter = null, int? limit = null, string? page = null, List<string>? propertyKeys = null, string? navTypeCode = null)

[DEPRECATED] QueryCashStatement: [DEPRECATED] QueryCashStatement: Query cash statement for a Fund valuation point.

Deprecated: use QueryCashStatementLocalCurrency instead. Returns settled cash movements with  running balance, cost basis, average FX rate, and realised FX PnL for the specified Fund  valuation point period. The cash statement is derived from Journal Entry Lines filtered to  settled cash (HoldType='B', SourceType=LusidTransaction). Use the DisplayMode parameter on the  request body to choose between ShowReversal (full reversal/TrueUp detail) and Consolidated  (collapses reversals into AvgRateCorrection rows).

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var queryFundCashStatementParameters = new QueryFundCashStatementParameters(); // QueryFundCashStatementParameters
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var filter = "filter_example";  // string? (optional)
var limit = 56;  // int? (optional)
var page = "page_example";  // string? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
ValuationPointResourceListOfFundCashStatementRow result = apiInstance.QueryCashStatement(scope, code, queryFundCashStatementParameters, asAt, filter, limit, page, propertyKeys, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **queryFundCashStatementParameters** | [QueryFundCashStatementParameters](../Model/QueryFundCashStatementParameters.md) | body | **required** | The query parameters specifying the diary entry period and display mode. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the cash statement. Defaults to the latest version if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the result set. |
| **limit** | **int?** | query | optional | When paginating, limit the number of returned results to this many. Defaults to 100 if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to get the next page of results. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys to decorate onto the cash statement rows. |
| **navTypeCode** | **string?** | query | optional | The code of the NAV type to use. Defaults to the primary NAV type if not specified. |

### Return type

[ValuationPointResourceListOfFundCashStatementRow](../Model/ValuationPointResourceListOfFundCashStatementRow.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The cash statement for the specified Fund valuation point. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the QueryCashStatementWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ValuationPointResourceListOfFundCashStatementRow> response = apiInstance.QueryCashStatementWithHttpInfo(scope, code, queryFundCashStatementParameters, asAt, filter, limit, page, propertyKeys, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="querycashstatementlocalcurrency"></a>
## QueryCashStatementLocalCurrency

> ValuationPointResourceListOfFundCashStatementLocalCurrency QueryCashStatementLocalCurrency(string scope, string code, QueryFundCashStatementParameters queryFundCashStatementParameters, DateTimeOffset? asAt = null, string? filter = null, int? limit = null, string? page = null, List<string>? propertyKeys = null, string? navTypeCode = null)

[EARLY ACCESS] QueryCashStatementLocalCurrency: [EXPERIMENTAL] QueryCashStatementLocalCurrency: Query the local-currency cash statement for a Fund valuation point.

Returns settled cash movements with a running balance in local currency for the specified Fund  valuation point period. The cash statement is derived from Journal Entry Lines filtered to  settled cash (HoldType='B', SourceType=LusidTransaction). Use the DisplayMode parameter on the  request body to choose between ShowReversal (full reversal/TrueUp detail) and Consolidated  (collapses each transaction's system-generated reversal/TrueUp rows into a single SystemCorrection  row carrying their net cashflow, while user-entered rows are always shown individually). Base  currency columns are out of scope for this variant and are not returned.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var queryFundCashStatementParameters = new QueryFundCashStatementParameters(); // QueryFundCashStatementParameters
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
var filter = "filter_example";  // string? (optional)
var limit = 56;  // int? (optional)
var page = "page_example";  // string? (optional)
var propertyKeys = new List<string>?(); // List<string>? (optional)
var navTypeCode = "navTypeCode_example";  // string? (optional)
ValuationPointResourceListOfFundCashStatementLocalCurrency result = apiInstance.QueryCashStatementLocalCurrency(scope, code, queryFundCashStatementParameters, asAt, filter, limit, page, propertyKeys, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **queryFundCashStatementParameters** | [QueryFundCashStatementParameters](../Model/QueryFundCashStatementParameters.md) | body | **required** | The query parameters specifying the diary entry period and display mode. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to retrieve the cash statement. Defaults to the latest version if not specified. |
| **filter** | **string?** | query | optional | Expression to filter the result set. |
| **limit** | **int?** | query | optional | When paginating, limit the number of returned results to this many. Defaults to 100 if not specified. |
| **page** | **string?** | query | optional | The pagination token to use to get the next page of results. |
| **propertyKeys** | [List&lt;string&gt;?](../Model/string.md) | query | optional | A list of property keys to decorate onto the cash statement rows. |
| **navTypeCode** | **string?** | query | optional | The code of the NAV type to use. Defaults to the primary NAV type if not specified. |

### Return type

[ValuationPointResourceListOfFundCashStatementLocalCurrency](../Model/ValuationPointResourceListOfFundCashStatementLocalCurrency.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The local-currency cash statement for the specified Fund valuation point. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the QueryCashStatementLocalCurrencyWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ValuationPointResourceListOfFundCashStatementLocalCurrency> response = apiInstance.QueryCashStatementLocalCurrencyWithHttpInfo(scope, code, queryFundCashStatementParameters, asAt, filter, limit, page, propertyKeys, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="reactivatenavtypes"></a>
## ReactivateNavTypes

> ReactivatedNavTypesResponse ReactivateNavTypes(string scope, string code, List<string> requestBody)

[EXPERIMENTAL] ReactivateNavTypes: [EXPERIMENTAL] ReactivateNavTypes: Reactivate previously deactivated NAV types on a Fund.

Returns the deactivated NAV types to Active. For followers, the response includes the number of valuation  points the leader finalised while the follower was dormant. Leaders reactivate with no catch-up counts.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var requestBody = new List<string>(); // List<string>
ReactivatedNavTypesResponse result = apiInstance.ReactivateNavTypes(scope, code, requestBody);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **requestBody** | [List&lt;string&gt;](../Model/string.md) | body | **required** | The codes of the nav types to be reactivated. |

### Return type

[ReactivatedNavTypesResponse](../Model/ReactivatedNavTypesResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated Fund with the specified NAV types reactivated, and catch-up counts for followers. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ReactivateNavTypesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ReactivatedNavTypesResponse> response = apiInstance.ReactivateNavTypesWithHttpInfo(scope, code, requestBody);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="recalculateapportionmentfactors"></a>
## RecalculateApportionmentFactors

> NextPeriodApportionment RecalculateApportionmentFactors(string scope, string code, string valuationPointCode, string? navTypeCode = null)

[EXPERIMENTAL] RecalculateApportionmentFactors: Recalculates the apportionment factors for the period after the Fund's last Final Valuation Point.

Values the open period after the Valuation Point at the latest asAt and takes each Share Class's opening NAV  plus the dealing booked since, which gives the factors that withholding tax on a tax transparent Fund's income  splits by in that period. The factors are stored against the Valuation Point for the NAV Type as a new version;  earlier versions are kept. Each NAV Type has its own factors. The Valuation Point must be the Fund's last Final  Valuation Point, and the Fund must apportion by prior NAV plus dealing. Recalculating does not change the  Valuation Point itself.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointCode = "valuationPointCode_example";  // string
var navTypeCode = "navTypeCode_example";  // string? (optional)
NextPeriodApportionment result = apiInstance.RecalculateApportionmentFactors(scope, code, valuationPointCode, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **valuationPointCode** | **string** | path | **required** | The code of the Fund&#39;s last Final Valuation Point. |
| **navTypeCode** | **string?** | query | optional | When provided, recalculates the factors of the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[NextPeriodApportionment](../Model/NextPeriodApportionment.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The factors recalculated against the Valuation Point, as the version just stored |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the RecalculateApportionmentFactorsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<NextPeriodApportionment> response = apiInstance.RecalculateApportionmentFactorsWithHttpInfo(scope, code, valuationPointCode, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="reopentaxtakeon"></a>
## ReopenTaxTakeOn

> TaxTakeOnStatusResponse ReopenTaxTakeOn(string scope, string code, TaxTakeOnReopenRequest taxTakeOnReopenRequest)

[EARLY ACCESS] ReopenTaxTakeOn: [EARLY ACCESS] ReopenTaxTakeOn: Reopen a signed-off chargeable gains take-on.

Withdraws the sign-off of the take-on and lifts the lock on the holdings of its portfolios, so that they can be corrected and the take-on reconciled and signed off again. The reopening is recorded on the take-on's history with the user and the reason given. Portfolios that are locked while no sign-off is in force are released the same way. It is refused when the take-on is not signed off and no portfolio is locked, and, with nothing recorded, unless the caller may update every locked portfolio. The checks in the answer are those read just before the reopening was made, and the asAt of the answer is that of the reopening, so a change made in between is not in them: get the status of the take-on to see the checks as they stand.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var taxTakeOnReopenRequest = new TaxTakeOnReopenRequest(); // TaxTakeOnReopenRequest
TaxTakeOnStatusResponse result = apiInstance.ReopenTaxTakeOn(scope, code, taxTakeOnReopenRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **taxTakeOnReopenRequest** | [TaxTakeOnReopenRequest](../Model/TaxTakeOnReopenRequest.md) | body | **required** | The reason for reopening the take-on. |

### Return type

[TaxTakeOnStatusResponse](../Model/TaxTakeOnStatusResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The status of the take-on after the reopening. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ReopenTaxTakeOnWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxTakeOnStatusResponse> response = apiInstance.ReopenTaxTakeOnWithHttpInfo(scope, code, taxTakeOnReopenRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="replacepartnerallocationtable"></a>
## ReplacePartnerAllocationTable

> PartnerAllocationTable ReplacePartnerAllocationTable(string scope, string code, string tableCode, PartnerAllocationTableContentRequest partnerAllocationTableContentRequest)

[EARLY ACCESS] ReplacePartnerAllocationTable: [EXPERIMENTAL] ReplacePartnerAllocationTable: Replace the content of a partner allocation table.

Replace the table's declarations of completeness and its rows. The table keeps its period, takes the next  version and is a Draft again, as whatever a dry run computed from the content it held no longer stands.  Content the table already holds changes nothing and makes no new version. A table that is booked or reversed  is not replaced.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var tableCode = "tableCode_example";  // string
var partnerAllocationTableContentRequest = new PartnerAllocationTableContentRequest(); // PartnerAllocationTableContentRequest
PartnerAllocationTable result = apiInstance.ReplacePartnerAllocationTable(scope, code, tableCode, partnerAllocationTableContentRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **tableCode** | **string** | path | **required** | The code of the partner allocation table. |
| **partnerAllocationTableContentRequest** | [PartnerAllocationTableContentRequest](../Model/PartnerAllocationTableContentRequest.md) | body | **required** | The content to replace the table&#39;s content with. |

### Return type

[PartnerAllocationTable](../Model/PartnerAllocationTable.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The partner allocation table with its content replaced. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ReplacePartnerAllocationTableWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PartnerAllocationTable> response = apiInstance.ReplacePartnerAllocationTableWithHttpInfo(scope, code, tableCode, partnerAllocationTableContentRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="reseedfacilitybalance"></a>
## ReseedFacilityBalance

> FacilityReseedResult ReseedFacilityBalance(string scope, string code, string facilityCode, bool? dryRun = null)

[EARLY ACCESS] ReseedFacilityBalance: [EARLY ACCESS] ReseedFacilityBalance: Re-seed a Facility's balance from its booked draws and repayments.

Rebuild the balance a Facility's limit is judged on from the draws and repayments booked on it: DealFundings  drawn from it and capital calls repaying it, in Booked or Booking status, on allocation maps whose  structureMemberId is the Fund, and FacilityDrawEvents and FacilityRepaymentEvents in the sources of the Fund's  portfolios. Afterwards the balance is the booked draws and repayments. Running it again writes nothing. A  Facility with nothing booked on it is seeded with 0. Draws and repayments still in Booking status count, and  are named in a FacilityBookingInProgress warning.  A draw or repayment written at the same time makes the re-seed fail as a concurrent modification; retry it.  A draw or repayment naming the Facility on an allocation map whose structureMemberId is not a fund cannot be  attributed, and the re-seed is refused with 409 FacilityFlowsUnattributable naming them; nothing is written,  and draws, repayments, FacilityInterestEvents and FacilityCommitmentFeeEvents on the Facility are refused the  same way until the maps are fixed and the Facility is re-seeded.  With dryRun, nothing is written: the response says what a re-seed would write, or lists the draws and  repayments that cannot be attributed. Requires the Fund's update entitlement, except for a dry run.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var facilityCode = "facilityCode_example";  // string
var dryRun = true;  // bool? (optional)
FacilityReseedResult result = apiInstance.ReseedFacilityBalance(scope, code, facilityCode, dryRun);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **facilityCode** | **string** | path | **required** | The code of the Facility to re-seed. |
| **dryRun** | **bool?** | query | optional | Report what a re-seed would write, and any draws or repayments that cannot be attributed, without writing anything. Defaults to false. |

### Return type

[FacilityReseedResult](../Model/FacilityReseedResult.md)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The outcome of the re-seed, or of the dry run. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ReseedFacilityBalanceWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<FacilityReseedResult> response = apiInstance.ReseedFacilityBalanceWithHttpInfo(scope, code, facilityCode, dryRun);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="resplitprepaidmanagementfees"></a>
## ResplitPrepaidManagementFees

> ManagementFeeResplitResult ResplitPrepaidManagementFees(string scope, string code, ManagementFeeResplitRequest managementFeeResplitRequest, DateTimeOffset? asAt = null)

[EARLY ACCESS] ResplitPrepaidManagementFees: [EXPERIMENTAL] ResplitPrepaidManagementFees: Re-split the Fund's prepaid management fee periods.

Derive again, for every prepaid management fee period meeting the window, the split of its offsets between the  fee payable and a receivable from the manager, from the period's prepayment, its accruals and the payments to  the manager the Fund's books now hold, without calculating any fee again. A payment booked after a split leaves  it out of date until the period is re-split, which a valuation point over the period does before it is struck.  An unchanged split writes nothing, a re-split into a final period is its post-close activity, and a dry run  writes nothing and says which periods' splits are out of date.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var managementFeeResplitRequest = new ManagementFeeResplitRequest(); // ManagementFeeResplitRequest
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
ManagementFeeResplitResult result = apiInstance.ResplitPrepaidManagementFees(scope, code, managementFeeResplitRequest, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **managementFeeResplitRequest** | [ManagementFeeResplitRequest](../Model/ManagementFeeResplitRequest.md) | body | **required** | The window to re-split, and whether to write. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the Fund, on a dry run only. Defaults to return the latest version if not specified. |

### Return type

[ManagementFeeResplitResult](../Model/ManagementFeeResplitResult.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The prepaid periods re-split and the fee transactions written. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the ResplitPrepaidManagementFeesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ManagementFeeResplitResult> response = apiInstance.ResplitPrepaidManagementFeesWithHttpInfo(scope, code, managementFeeResplitRequest, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="revertvaluationpointtoestimate"></a>
## RevertValuationPointToEstimate

> RevertValuationPointResponse RevertValuationPointToEstimate(string scope, string code, RevertValuationPointDataRequest revertValuationPointDataRequest, string? navTypeCode = null)

[EARLY ACCESS] RevertValuationPointToEstimate: Reverts a Final Valuation Point to Estimate.

Moves a 'Final' status Valuation Point to status 'Estimate'.  Returns the reverted Valuation Point alongside every variant that  finalising it had rejected.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var revertValuationPointDataRequest = new RevertValuationPointDataRequest(); // RevertValuationPointDataRequest
var navTypeCode = "navTypeCode_example";  // string? (optional)
RevertValuationPointResponse result = apiInstance.RevertValuationPointToEstimate(scope, code, revertValuationPointDataRequest, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **revertValuationPointDataRequest** | [RevertValuationPointDataRequest](../Model/RevertValuationPointDataRequest.md) | body | **required** | The revertValuationPointRequest which contains the Diary Entry code for the Final Valuation Point to move to Estimate status. |
| **navTypeCode** | **string?** | query | optional | When provided, sets the status of the Valuation Point of the specified NAV Type to be Estimate.              Otherwise, the Primary NAV Type will be used. |

### Return type

[RevertValuationPointResponse](../Model/RevertValuationPointResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The reverted Estimate Valuation Point, with every variant resurrected by the revert |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the RevertValuationPointToEstimateWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<RevertValuationPointResponse> response = apiInstance.RevertValuationPointToEstimateWithHttpInfo(scope, code, revertValuationPointDataRequest, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="runpartnerallocations"></a>
## RunPartnerAllocations

> PartnerAllocationRunResult RunPartnerAllocations(string scope, string code, PartnerAllocationRunRequest partnerAllocationRunRequest, DateTimeOffset? asAt = null)

[EARLY ACCESS] RunPartnerAllocations: [EXPERIMENTAL] RunPartnerAllocations: Allocate a period's income to the Fund's partners.

Share the Fund's income, gains and expenses for the period across the partners on its register, pool by pool,  and book the allocation unless the run is a dry run.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var partnerAllocationRunRequest = new PartnerAllocationRunRequest(); // PartnerAllocationRunRequest
var asAt = DateTimeOffset.Parse("2013-10-20T19:20:30+01:00");  // DateTimeOffset? (optional)
PartnerAllocationRunResult result = apiInstance.RunPartnerAllocations(scope, code, partnerAllocationRunRequest, asAt);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **partnerAllocationRunRequest** | [PartnerAllocationRunRequest](../Model/PartnerAllocationRunRequest.md) | body | **required** | The period to allocate and how. |
| **asAt** | **DateTimeOffset?** | query | optional | The asAt datetime at which to read the Fund. Defaults to return the latest version if not specified. |

### Return type

[PartnerAllocationRunResult](../Model/PartnerAllocationRunResult.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The allocation of the period to the partners. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the RunPartnerAllocationsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<PartnerAllocationRunResult> response = apiInstance.RunPartnerAllocationsWithHttpInfo(scope, code, partnerAllocationRunRequest, asAt);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="sendbacktaxreturn"></a>
## SendBackTaxReturn

> TaxReturnResponse SendBackTaxReturn(string scope, string code, TaxReturnTransitionRequest taxReturnTransitionRequest, DateTimeOrCutLabel? effectiveAt = null, string? taxPeriod = null)

[EARLY ACCESS] SendBackTaxReturn: [EARLY ACCESS] SendBackTaxReturn: Send the tax return back one workflow step.

Moves the return one step towards Draft, recording the supplied reason. A Final return cannot be sent back.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var taxReturnTransitionRequest = new TaxReturnTransitionRequest(); // TaxReturnTransitionRequest
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel? (optional)
var taxPeriod = "taxPeriod_example";  // string? (optional)
TaxReturnResponse result = apiInstance.SendBackTaxReturn(scope, code, taxReturnTransitionRequest, effectiveAt, taxPeriod);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **taxReturnTransitionRequest** | [TaxReturnTransitionRequest](../Model/TaxReturnTransitionRequest.md) | body | **required** | The reason for sending the return back. |
| **effectiveAt** | **DateTimeOrCutLabel?** | query | optional | The effective datetime or cut label that selects the accounting period. Defaults to the current LUSID system datetime if not specified. |
| **taxPeriod** | **string?** | query | optional | An optional accounting period label that overrides the period selected by effectiveAt. |

### Return type

[TaxReturnResponse](../Model/TaxReturnResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The tax return after the transition. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the SendBackTaxReturnWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxReturnResponse> response = apiInstance.SendBackTaxReturnWithHttpInfo(scope, code, taxReturnTransitionRequest, effectiveAt, taxPeriod);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="setexternaldealingestimatescompleteness"></a>
## SetExternalDealingEstimatesCompleteness

> SetExternalDealingEstimatesCompletenessResponse SetExternalDealingEstimatesCompleteness(string scope, string code, SetExternalDealingEstimatesCompletenessRequest setExternalDealingEstimatesCompletenessRequest)

[EARLY ACCESS] SetExternalDealingEstimatesCompleteness: [EARLY ACCESS] SetExternalDealingEstimatesCompleteness: Declare a dealing point's external dealing estimates complete or not

Declares the fund's external dealing estimates at a dealing point complete, or not, without resending or  changing any estimate. Leave the source system out to declare the whole dealing point, whatever systems  loaded it; name one to declare only that system's set. A system that loads estimates to the point  afterwards stands on its own set's completeness again. The dealing point is the exact date and time of the  valuation point that reads the estimates, and can be declared before that valuation point exists.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var setExternalDealingEstimatesCompletenessRequest = new SetExternalDealingEstimatesCompletenessRequest(); // SetExternalDealingEstimatesCompletenessRequest
SetExternalDealingEstimatesCompletenessResponse result = apiInstance.SetExternalDealingEstimatesCompleteness(scope, code, setExternalDealingEstimatesCompletenessRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the fund. |
| **code** | **string** | path | **required** | The code of the fund. Together with the scope this uniquely identifies the fund. |
| **setExternalDealingEstimatesCompletenessRequest** | [SetExternalDealingEstimatesCompletenessRequest](../Model/SetExternalDealingEstimatesCompletenessRequest.md) | body | **required** | The dealing point, its completeness, and optionally one source system and a reason. |

### Return type

[SetExternalDealingEstimatesCompletenessResponse](../Model/SetExternalDealingEstimatesCompletenessResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The declaration made and each share class&#39;s resulting completeness. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the SetExternalDealingEstimatesCompletenessWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<SetExternalDealingEstimatesCompletenessResponse> response = apiInstance.SetExternalDealingEstimatesCompletenessWithHttpInfo(scope, code, setExternalDealingEstimatesCompletenessRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="setholdingsforfund"></a>
## SetHoldingsForFund

> AdjustHolding SetHoldingsForFund(string scope, string code, DateTimeOrCutLabel effectiveAt, List<AdjustHoldingRequest> adjustHoldingRequest, string? navTypeCode = null, List<string>? reconciliationMethods = null, string? overrideMovementName = null, string? overrideOffsetMovementName = null)

[EXPERIMENTAL] SetHoldingsForFund: Set holdings for a Fund.

Set the holdings of the derived portfolio a Fund maintains for a NAV type to the provided targets. LUSID will  automatically construct adjustment transactions to ensure that the entire set of holdings for the derived  portfolio are always set to the provided targets for the specified effective datetime.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel
var adjustHoldingRequest = new List<AdjustHoldingRequest>(); // List<AdjustHoldingRequest>
var navTypeCode = "navTypeCode_example";  // string? (optional)
var reconciliationMethods = new List<string>?(); // List<string>? (optional)
var overrideMovementName = "overrideMovementName_example";  // string? (optional)
var overrideOffsetMovementName = "overrideOffsetMovementName_example";  // string? (optional)
AdjustHolding result = apiInstance.SetHoldingsForFund(scope, code, effectiveAt, adjustHoldingRequest, navTypeCode, reconciliationMethods, overrideMovementName, overrideOffsetMovementName);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel** | query | **required** | The effective datetime or cut label at which the holdings should be set to the provided targets. |
| **adjustHoldingRequest** | [List&lt;AdjustHoldingRequest&gt;](../Model/AdjustHoldingRequest.md) | body | **required** | The complete set of target holdings for the Fund&#39;s derived portfolio. |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **reconciliationMethods** | [List&lt;string&gt;?](../Model/string.md) | query | optional | Optional parameter for specifying a reconciliation method: e.g. FxForward. Available values: FxForward. |
| **overrideMovementName** | **string?** | query | optional | Optional parameter to override movement name for the set holdings. |
| **overrideOffsetMovementName** | **string?** | query | optional | Optional parameter will create an additional offset movement for the set holdings with this new name and transaction type: CarryAsPnl |

### Return type

[AdjustHolding](../Model/AdjustHolding.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The version of the derived portfolio that contains the newly set holdings |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the SetHoldingsForFundWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<AdjustHolding> response = apiInstance.SetHoldingsForFundWithHttpInfo(scope, code, effectiveAt, adjustHoldingRequest, navTypeCode, reconciliationMethods, overrideMovementName, overrideOffsetMovementName);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="setholdingsfornavtypesforfund"></a>
## SetHoldingsForNavTypesForFund

> SetHoldingsForNavTypesResponse SetHoldingsForNavTypesForFund(string scope, string code, DateTimeOrCutLabel effectiveAt, SetHoldingsForNavTypesRequest setHoldingsForNavTypesRequest)

[EXPERIMENTAL] SetHoldingsForNavTypesForFund: [EXPERIMENTAL] SetHoldingsForNavTypesForFund: Set holdings for multiple NAV types of a Fund.

Set the holdings of the derived portfolios a Fund maintains for multiple NAV types in a single request.  LUSID will automatically construct adjustment transactions to ensure that the entire set of holdings for each  derived portfolio are always set to the provided targets for the specified effective datetime.  All NAV types are validated upfront; writes proceed sequentially per NAV type, with per-NAV-type results.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var effectiveAt = "effectiveAt_example";  // DateTimeOrCutLabel
var setHoldingsForNavTypesRequest = new SetHoldingsForNavTypesRequest(); // SetHoldingsForNavTypesRequest
SetHoldingsForNavTypesResponse result = apiInstance.SetHoldingsForNavTypesForFund(scope, code, effectiveAt, setHoldingsForNavTypesRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **effectiveAt** | **DateTimeOrCutLabel** | query | **required** | The effective datetime or cut label at which the holdings should be set to the provided targets. |
| **setHoldingsForNavTypesRequest** | [SetHoldingsForNavTypesRequest](../Model/SetHoldingsForNavTypesRequest.md) | body | **required** | The holdings to set per NAV type. |

### Return type

[SetHoldingsForNavTypesResponse](../Model/SetHoldingsForNavTypesResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Per-NAV-type results of the set-holdings operation |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the SetHoldingsForNavTypesForFundWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<SetHoldingsForNavTypesResponse> response = apiInstance.SetHoldingsForNavTypesForFundWithHttpInfo(scope, code, effectiveAt, setHoldingsForNavTypesRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="setshareclassinstruments"></a>
## SetShareClassInstruments

> Fund SetShareClassInstruments(string scope, string code, SetShareClassInstrumentsRequest setShareClassInstrumentsRequest)

[EARLY ACCESS] SetShareClassInstruments: Set the ShareClass Instruments on a Fund.

Update the ShareClass Instruments on an existing Fund with the set of instruments provided.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var setShareClassInstrumentsRequest = new SetShareClassInstrumentsRequest(); // SetShareClassInstrumentsRequest
Fund result = apiInstance.SetShareClassInstruments(scope, code, setShareClassInstrumentsRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **setShareClassInstrumentsRequest** | [SetShareClassInstrumentsRequest](../Model/SetShareClassInstrumentsRequest.md) | body | **required** | The scopes and instrument identifiers for the instruments to be set. |

### Return type

[Fund](../Model/Fund.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated Fund definition. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the SetShareClassInstrumentsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Fund> response = apiInstance.SetShareClassInstrumentsWithHttpInfo(scope, code, setShareClassInstrumentsRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="signofftaxtakeon"></a>
## SignOffTaxTakeOn

> TaxTakeOnStatusResponse SignOffTaxTakeOn(string scope, string code, TaxTakeOnSignOffRequest taxTakeOnSignOffRequest)

[EARLY ACCESS] SignOffTaxTakeOn: [EARLY ACCESS] SignOffTaxTakeOn: Sign off the chargeable gains take-on of a Fund or company.

Records that the take-on reconciles at the take-on date and locks it. The request names the take-on date and the asAt of the reconciliation that was read. It is refused unless that reconciliation has no failing check and at least one passing check, and unless the take-on records and the checks are the same now as they were at that asAt. It is also refused, with nothing recorded, unless the caller may update every portfolio it locks. Once signed off, every set holdings, adjust holdings and cancellation of either dated on or before the take-on date is refused, whether or not it states take-on balances, on each portfolio of the Fund and, for a company, of each member fund within its return, until the take-on is reopened. That includes the Fund's own portfolios as well as those its tax figures are read from. Transactions, and holdings dated after the take-on date, are not affected.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var taxTakeOnSignOffRequest = new TaxTakeOnSignOffRequest(); // TaxTakeOnSignOffRequest
TaxTakeOnStatusResponse result = apiInstance.SignOffTaxTakeOn(scope, code, taxTakeOnSignOffRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **taxTakeOnSignOffRequest** | [TaxTakeOnSignOffRequest](../Model/TaxTakeOnSignOffRequest.md) | body | **required** | The take-on date and the asAt of the reconciliation being signed off. |

### Return type

[TaxTakeOnStatusResponse](../Model/TaxTakeOnStatusResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The status of the take-on after the sign-off. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the SignOffTaxTakeOnWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<TaxTakeOnStatusResponse> response = apiInstance.SignOffTaxTakeOnWithHttpInfo(scope, code, taxTakeOnSignOffRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="updatefacility"></a>
## UpdateFacility

> Facility UpdateFacility(string scope, string code, string facilityCode, FacilityRequest facilityRequest)

[EARLY ACCESS] UpdateFacility: [EARLY ACCESS] UpdateFacility: Update a Facility.

Replace the definition of a Facility of a Fund. The code, the Fund and the currency cannot change. Lowering  the limit below what is already drawn is accepted and the response carries a warning: the draws already  booked stand, and further draws are refused until the Facility is repaid within its limit.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var facilityCode = "facilityCode_example";  // string
var facilityRequest = new FacilityRequest(); // FacilityRequest
Facility result = apiInstance.UpdateFacility(scope, code, facilityCode, facilityRequest);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **facilityCode** | **string** | path | **required** | The code of the Facility to update. |
| **facilityRequest** | [FacilityRequest](../Model/FacilityRequest.md) | body | **required** | The Facility definition to store. |

### Return type

[Facility](../Model/Facility.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated Facility. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpdateFacilityWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<Facility> response = apiInstance.UpdateFacilityWithHttpInfo(scope, code, facilityCode, facilityRequest);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="updatevaluationpoint"></a>
## UpdateValuationPoint

> ValuationPoint UpdateValuationPoint(string scope, string code, UpdateValuationPointRequest updateValuationPointRequest, string? navTypeCode = null)

[EARLY ACCESS] UpdateValuationPoint: Update a Valuation Point.

Updates an existing Valuation Point. Supplying a pricingMethodologyOverride approves or overrides the swing  decision the Valuation Point deals at, which additionally requires the ApprovePricingMethodology action on the Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var updateValuationPointRequest = new UpdateValuationPointRequest(); // UpdateValuationPointRequest
var navTypeCode = "navTypeCode_example";  // string? (optional)
ValuationPoint result = apiInstance.UpdateValuationPoint(scope, code, updateValuationPointRequest, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **updateValuationPointRequest** | [UpdateValuationPointRequest](../Model/UpdateValuationPointRequest.md) | body | **required** | The Valuation Point Estimate definition to upsert. |
| **navTypeCode** | **string?** | query | optional | When provided, upserts the Valuation Point against the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[ValuationPoint](../Model/ValuationPoint.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated estimated Valuation Point |  -  |
| **400** | The details of the input related failure |  -  |
| **404** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpdateValuationPointWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ValuationPoint> response = apiInstance.UpdateValuationPointWithHttpInfo(scope, code, updateValuationPointRequest, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="upsertbookmark"></a>
## UpsertBookmark

> FundCalendarEntry UpsertBookmark(string scope, string code, UpsertFundBookmarkRequest upsertFundBookmarkRequest, string? navTypeCode = null)

[EARLY ACCESS] UpsertBookmark: Upsert a bookmark.

This method will update or upsert a Bookmark for the Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var upsertFundBookmarkRequest = new UpsertFundBookmarkRequest(); // UpsertFundBookmarkRequest
var navTypeCode = "navTypeCode_example";  // string? (optional)
FundCalendarEntry result = apiInstance.UpsertBookmark(scope, code, upsertFundBookmarkRequest, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **upsertFundBookmarkRequest** | [UpsertFundBookmarkRequest](../Model/UpsertFundBookmarkRequest.md) | body | **required** | The bookmark definition to upsert. |
| **navTypeCode** | **string?** | query | optional | When provided, upserts the Valuation Point against the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[FundCalendarEntry](../Model/FundCalendarEntry.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated or inserted Bookmark |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpsertBookmarkWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<FundCalendarEntry> response = apiInstance.UpsertBookmarkWithHttpInfo(scope, code, upsertFundBookmarkRequest, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="upsertdiaryentrytypevaluationpoint"></a>
## UpsertDiaryEntryTypeValuationPoint

> DiaryEntry UpsertDiaryEntryTypeValuationPoint(string scope, string code, UpsertValuationPointRequest upsertValuationPointRequest, string? navTypeCode = null)

[EARLY ACCESS] UpsertDiaryEntryTypeValuationPoint: Upsert a Valuation Point.

Insert the estimate Valuation Point.                If the Valuation Point does not exist, this method will create it in estimate state.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var upsertValuationPointRequest = new UpsertValuationPointRequest(); // UpsertValuationPointRequest
var navTypeCode = "navTypeCode_example";  // string? (optional)
DiaryEntry result = apiInstance.UpsertDiaryEntryTypeValuationPoint(scope, code, upsertValuationPointRequest, navTypeCode);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **upsertValuationPointRequest** | [UpsertValuationPointRequest](../Model/UpsertValuationPointRequest.md) | body | **required** | The Valuation Point Estimate definition to upsert. |
| **navTypeCode** | **string?** | query | optional | When provided, upserts the Valuation Point against the specified NAV Type, otherwise the Primary NAV Type will be used. |

### Return type

[DiaryEntry](../Model/DiaryEntry.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated or inserted estimated Valuation Point |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpsertDiaryEntryTypeValuationPointWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DiaryEntry> response = apiInstance.UpsertDiaryEntryTypeValuationPointWithHttpInfo(scope, code, upsertValuationPointRequest, navTypeCode);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="upsertexternaldealingestimates"></a>
## UpsertExternalDealingEstimates

> UpsertExternalDealingEstimatesResponse UpsertExternalDealingEstimates(string scope, string code, Dictionary<string, UpsertExternalDealingEstimatesRequest> requestBody)

[EARLY ACCESS] UpsertExternalDealingEstimates: Load dealing estimates sent by an external transfer agent

Loads the dealing estimates a third-party transfer agent dealt for the fund at a dealing point. Each request  key names one set: a dealing point, the sending source and the orders it dealt, each keyed by the source's own  line id. The orders are written in the fund's scope with the code  `{fundCode}-{source}-{yyyyMMddHHmmss}-{lineId}`, the dealing point written in UTC to the second, in the  External order state, priced at the dealing point, so the fund's External dealing source reads them at that  valuation point. A line whose code would exceed 64 characters is refused.                A set replaces what the same source sent before: every External order of that source for the fund's share  classes at the dealing point that the set does not restate is deleted, and the response names them. Two  sets in one request naming the same source and dealing point are refused after the first.                The fund must list External among its dealing estimate sources. Each line must name a share class of the  fund and exactly one of a positive number of units or a positive amount in a valid currency. A set sent  after its dealing point is loaded and flagged late; one sent exactly at the dealing point is on time.  Whether the set is complete is recorded on each order and is not yet enforced at pricing.                Each order carries the properties `Order/TA/PriceDate` (date), `Order/TA/DealingSource` (string),  `Order/TA/DealingSourceReference` (string), `Order/TA/Complete` (string, `True` or `False`),  `Order/TA/Late` (string, `True` or `False`) and `Order/TA/SentAt` (date). LUSID defines these as transfer  agency system properties.                Sets are validated independently: a set that fails validation is reported under failures and the others  still load. The sets that pass are then written together in one command, so a reader never sees half a  dealing point, and a refusal at write time fails the whole request and leaves the book as it was. A request  carries at most 200 sets and at most 2000 lines across all of them.  Each set's mode says whether it replaces what its source sent for the point before (Replace, the default) or adds to it (Add).

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var requestBody = new Dictionary<string, UpsertExternalDealingEstimatesRequest>(); // Dictionary<string, UpsertExternalDealingEstimatesRequest>
UpsertExternalDealingEstimatesResponse result = apiInstance.UpsertExternalDealingEstimates(scope, code, requestBody);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the fund. |
| **code** | **string** | path | **required** | The code of the fund. Together with the scope this uniquely identifies the fund. |
| **requestBody** | [Dictionary&lt;string, UpsertExternalDealingEstimatesRequest&gt;](../Model/UpsertExternalDealingEstimatesRequest.md) | body | **required** | The sets to load, keyed by a correlation key of the caller&#39;s choosing. |

### Return type

[UpsertExternalDealingEstimatesResponse](../Model/UpsertExternalDealingEstimatesResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The sets loaded and any that failed, keyed by the request key. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpsertExternalDealingEstimatesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<UpsertExternalDealingEstimatesResponse> response = apiInstance.UpsertExternalDealingEstimatesWithHttpInfo(scope, code, requestBody);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="upsertfeeproperties"></a>
## UpsertFeeProperties

> FeeProperties UpsertFeeProperties(string scope, string code, string feeCode, Dictionary<string, Property>? requestBody = null)

[EARLY ACCESS] UpsertFeeProperties: Upsert Fee properties.

Update or insert one or more properties onto a single Fee. A property will be updated if it  already exists and inserted if it does not. All properties must be of the domain 'Fee'.                Upserting a property that exists for an Fee, with a null value, will delete the instance of the property for that group.                Properties have an <i>effectiveFrom</i> datetime for which the property is valid, and an <i>effectiveUntil</i>  datetime until which the property is valid. Not supplying an <i>effectiveUntil</i> datetime results in the property being  valid indefinitely, or until the next <i>effectiveFrom</i> datetime of the property.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var feeCode = "feeCode_example";  // string
var requestBody = new Dictionary<string, Property>?(); // Dictionary<string, Property>? (optional)
FeeProperties result = apiInstance.UpsertFeeProperties(scope, code, feeCode, requestBody);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **feeCode** | **string** | path | **required** | The code of the Fee to update or insert the properties onto. |
| **requestBody** | [Dictionary&lt;string, Property&gt;?](../Model/Property.md) | body | optional | The properties to be updated or inserted onto the Fee. Each property in               the request must be keyed by its unique property key. This has the format {domain}/{scope}/{code} e.g. \&quot;Fee/Manager/Id\&quot;. |

### Return type

[FeeProperties](../Model/FeeProperties.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated or inserted properties |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpsertFeePropertiesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<FeeProperties> response = apiInstance.UpsertFeePropertiesWithHttpInfo(scope, code, feeCode, requestBody);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="upsertfundproperties"></a>
## UpsertFundProperties

> FundProperties UpsertFundProperties(string scope, string code, Dictionary<string, Property>? requestBody = null)

[EARLY ACCESS] UpsertFundProperties: Upsert Fund properties.

Update or insert one or more properties onto a single Fund. A property will be updated if it  already exists and inserted if it does not. All properties must be of the domain 'Fund'.                Upserting a property that exists for an Fund, with a null value, will delete the instance of the property for that group.                Properties have an <i>effectiveFrom</i> datetime for which the property is valid, and an <i>effectiveUntil</i>  datetime until which the property is valid. Not supplying an <i>effectiveUntil</i> datetime results in the property being  valid indefinitely, or until the next <i>effectiveFrom</i> datetime of the property.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var requestBody = new Dictionary<string, Property>?(); // Dictionary<string, Property>? (optional)
FundProperties result = apiInstance.UpsertFundProperties(scope, code, requestBody);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **requestBody** | [Dictionary&lt;string, Property&gt;?](../Model/Property.md) | body | optional | The properties to be updated or inserted onto the Fund. Each property in               the request must be keyed by its unique property key. This has the format {domain}/{scope}/{code} e.g. \&quot;Fund/Manager/Id\&quot;. |

### Return type

[FundProperties](../Model/FundProperties.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated or inserted properties |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpsertFundPropertiesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<FundProperties> response = apiInstance.UpsertFundPropertiesWithHttpInfo(scope, code, requestBody);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="upsertnavactivityadjustments"></a>
## UpsertNavActivityAdjustments

> DateTimeOffset UpsertNavActivityAdjustments(string scope, string code, string valuationPointCode, List<NavActivityAdjustment> navActivityAdjustment, string? navTypeCode = null, string? valuationPointCodeVariant = null)

[EARLY ACCESS] UpsertNavActivityAdjustments: Upsert NAV adjustment activities to a valuation point

Upserts the NAV adjustment activities to the specified valuation point for a Fund.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var valuationPointCode = "valuationPointCode_example";  // string
var navActivityAdjustment = new List<NavActivityAdjustment>(); // List<NavActivityAdjustment>
var navTypeCode = "navTypeCode_example";  // string? (optional)
var valuationPointCodeVariant = "valuationPointCodeVariant_example";  // string? (optional)
DateTimeOffset result = apiInstance.UpsertNavActivityAdjustments(scope, code, valuationPointCode, navActivityAdjustment, navTypeCode, valuationPointCodeVariant);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope is the unique identifier for the given Fund. |
| **valuationPointCode** | **string** | query | **required** | The valuation point Code to apply the adjustment to |
| **navActivityAdjustment** | [List&lt;NavActivityAdjustment&gt;](../Model/NavActivityAdjustment.md) | body | **required** | The request describing the Nav activity adjustments to apply to a specific valuation point and nav type |
| **navTypeCode** | **string?** | query | optional | When provided, runs against the specified NAV Type, otherwise the Primary NAV Type will be used. |
| **valuationPointCodeVariant** | **string?** | query | optional | The variant of the valuation point used in the request. Together with the valuation point code marks the unique branch for the NavType. |

### Return type

**DateTimeOffset**

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The date and time of the successfully applied Nav Activity Adjustments. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpsertNavActivityAdjustmentsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<DateTimeOffset> response = apiInstance.UpsertNavActivityAdjustmentsWithHttpInfo(scope, code, valuationPointCode, navActivityAdjustment, navTypeCode, valuationPointCodeVariant);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="upsertshareclassproperties"></a>
## UpsertShareClassProperties

> ShareClassProperties UpsertShareClassProperties(string scope, string code, string shareClassShortCode, Dictionary<string, Property>? requestBody = null)

[EARLY ACCESS] UpsertShareClassProperties: Upsert Share Class properties.

Update or insert one or more Instrument-domain properties onto a single Share Class.  A property will be updated if it already exists and inserted if it does not.  Upserting with a null value deletes the property instance.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var shareClassShortCode = "shareClassShortCode_example";  // string
var requestBody = new Dictionary<string, Property>?(); // Dictionary<string, Property>? (optional)
ShareClassProperties result = apiInstance.UpsertShareClassProperties(scope, code, shareClassShortCode, requestBody);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **shareClassShortCode** | **string** | path | **required** | The short code of the Share Class to update or insert the properties onto. |
| **requestBody** | [Dictionary&lt;string, Property&gt;?](../Model/Property.md) | body | optional | The properties to be updated or inserted onto the Share Class, keyed by property key (e.g. \&quot;Instrument/Manager/Id\&quot;). |

### Return type

[ShareClassProperties](../Model/ShareClassProperties.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated or inserted properties |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpsertShareClassPropertiesWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<ShareClassProperties> response = apiInstance.UpsertShareClassPropertiesWithHttpInfo(scope, code, shareClassShortCode, requestBody);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

---

<a id="upserttaxcostrecords"></a>
## UpsertTaxCostRecords

> UpsertTaxCostRecordsResponse UpsertTaxCostRecords(string scope, string code, Dictionary<string, TaxCostRecordRequest> requestBody)

[EXPERIMENTAL] UpsertTaxCostRecords: [EXPERIMENTAL] UpsertTaxCostRecords: Upsert Tax Cost Records for a specified Fund.

Create or update Tax Cost Records for the given Fund. Each record is keyed by its code; a record with an  existing code is replaced in full.

### Example

```csharp
var apiInstance = ApiFactoryBuilder.Build(secretsFilename).Api<FundsApi>();
var scope = "scope_example";  // string
var code = "code_example";  // string
var requestBody = new Dictionary<string, TaxCostRecordRequest>(); // Dictionary<string, TaxCostRecordRequest>
UpsertTaxCostRecordsResponse result = apiInstance.UpsertTaxCostRecords(scope, code, requestBody);
Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
```

### Parameters

| Name | Type | In | Required | Description |
|------|------|----|----------|-------------|
| **scope** | **string** | path | **required** | The scope of the Fund. |
| **code** | **string** | path | **required** | The code of the Fund. Together with the scope this uniquely identifies the Fund. |
| **requestBody** | [Dictionary&lt;string, TaxCostRecordRequest&gt;](../Model/TaxCostRecordRequest.md) | body | **required** | The Tax Cost Records to upsert, keyed by the code of each record. |

### Return type

[UpsertTaxCostRecordsResponse](../Model/UpsertTaxCostRecordsResponse.md)

### HTTP request headers

 - **Content-Type**: `application/json-patch+json`, `application/json`, `text/json`, `application/*+json`
 - **Accept**: `text/plain`, `application/json`, `text/json`

### HTTP response details

| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The Tax Cost Records upserted and any that failed, keyed by the record code. |  -  |
| **400** | The details of the input related failure |  -  |
| **0** | Error response |  -  |

<details>
<summary>Using the UpsertTaxCostRecordsWithHttpInfo variant</summary>

This returns an `ApiResponse` object which contains the response data, status code and headers.

```csharp
ApiResponse<UpsertTaxCostRecordsResponse> response = apiInstance.UpsertTaxCostRecordsWithHttpInfo(scope, code, requestBody);
Console.WriteLine("Status Code: " + response.StatusCode);
Console.WriteLine("Response Headers: " + JsonConvert.SerializeObject(response.Headers, Formatting.Indented));
Console.WriteLine("Response Body: " + JsonConvert.SerializeObject(response.Data, Formatting.Indented));
```
</details>

[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

