---
search:
  boost: 1.5
description: Install RazorKit.SweetAlert2 and try confirmation dialogs, toast notifications and validated inputs in a Razor view.
icon: material/message-alert-outline
---

# RazorKit.SweetAlert2

[RazorKit.SweetAlert2](https://www.nuget.org/packages/RazorKit.SweetAlert2) is a lightweight and intuitive library that allows developers to create and configure beautiful 
[SweetAlert2](https://sweetalert2.github.io/) alerts directly in Razor views using a fluent builder style. Simplify the process of creating highly customizable and interactive alerts in your ASP.NET MVC projects!

## Live example

Open the dialog and choose an action. The status changes locally without saving any data. Use the Razor tab in an MVC view or combine the HTML and JavaScript tabs for a standalone example. Load the dependencies in the [setup instructions](#setup) first.

<!-- demo:alert -->

[Playground](../playground/index.md?package=sweetalert2) · [API reference](../api/sweetalert2.md) · [Use this helper in a dashboard](../guides/dashboard.md) · [Troubleshoot SweetAlert2](../guides/troubleshooting.md#sweetalert2)

## Features
- **Fluent Builder API:** Easily chain methods to configure alerts with minimal code.
- **SweetAlert2 Integration:** Supports the full range of SweetAlert2 features, including icons, animations, input fields, and more.
- **HTML Helper Support:** Seamlessly integrate with Razor views using the Html helper.
- **Dynamic Attributes:** Add custom input attributes, animations, and styling effortlessly.
- **Clean and Readable Code:** Focus on functionality without sacrificing code readability.

## Setup

Install the NuGet package:

```bash
dotnet add package RazorKit.SweetAlert2
```
Or via the NuGet Package Manager:
```bash
PM> Install-Package RazorKit.SweetAlert2
```

Add needed script and style links to layout: [Reference:](https://sweetalert2.github.io/#download)

```html
<script src="https://cdn.jsdelivr.net/npm/sweetalert2@{{version:sweetalert2}}"></script>
```

## Usage
It is easy to implement with html helper:

```cs title="cshtml" linenums="1" hl_lines="16"
<button id="alertButton">Show Alert</button>

@using RazorKit

@{
    var alert = 
    Html.Swal()             
    .Title("Good job!")
    .Text("You clicked the button!")
    .Icon(SwalIcon.Question)
    .Footer("footer of the alert");
}

<script>
    document.getElementById('alertButton').addEventListener('click', function () {
        @alert.Fire()
    });
</script>
```

## Try more alerts

Show a success message or a timed toast. To test input validation, rename the sample project with fewer than three characters and then try a longer name.

<!-- demo:alert-try -->
