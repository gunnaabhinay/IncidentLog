# Open the reports (SSRS)

1. In Visual Studio, install the extension **Microsoft Reporting Services Projects**.
2. Create a new **Report Server Project** in this folder.
3. Right-click Reports > Add > Existing Item, and add both `.rdl` files.
4. Open `MonthlySummary.rdl` and select **Preview**.
5. Select a number in the "Total" column. It opens the detail report. This is called drill-through.
6. Export to PDF and save it in `docs/`.

The reports use Windows sign-in to `localhost`. These files were written by hand and have not been
opened in SSRS yet. If Visual Studio shows an error, copy the message and fix it before going on.
