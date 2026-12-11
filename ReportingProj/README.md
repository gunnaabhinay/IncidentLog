# Reports (SSRS)

- **MonthlySummary.rdl:** the number of incidents per facility for each month.
- **IncidentDetail.rdl:** the incidents behind one total. It opens when you select a number in the summary.

## How to run

1. In Visual Studio, install the **Microsoft Reporting Services Projects** extension.
2. Open `ReportingProj/ReportingProj.rptproj`.
3. Open `MonthlySummary.rdl` and select **Preview**.
4. Select a number in the **Total** column to open the detail report.

The reports connect to `RAVALI\SQLEXPRESS` with Windows sign-in. To use a different server, change the data source in each report.
