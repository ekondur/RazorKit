---
description: Load dependent Tom Select options and validate a SweetAlert2 input with fetch.
---

# Remote controls

Both examples fetch the same [sample catalog](products.json). They only read data. For the Razor tabs, save the file as `wwwroot/products.json` in an ASP.NET Core MVC app with static files enabled. For the HTML and JavaScript tabs, change the relative URL to your own catalog path.

## Dependent dropdowns { #dependent }

Choose **Office** and select **Atlas**. Switch to **Travel**. The product selection clears and the list now offers **Breeze** and **Delta**. Switch back to retry if the request fails.

<!-- demo:select-dependent -->

The parent change cancels an outstanding request and clears both the selected value and cached options. The child stays disabled until the new response arrives. For large catalogs, [search on the server](../tomselect/remote-data.md) and send the parent ID with the search term. Verify access to the requested department and product on the server.

## Asynchronous input validation { #validation }

Try **Atlas**, then **Maple**. SweetAlert2 keeps the dialog open for a duplicate or failed request. A successful check displays the trimmed name without reserving it.

<!-- demo:alert-check -->

Use a trusted function reference for `PreConfirm`. Keep private names on the server and return an availability flag for the authorized scope. Enforce uniqueness again when saving because two users can check the same name concurrently. For destructive changes see [delete confirmation](stock.md).
