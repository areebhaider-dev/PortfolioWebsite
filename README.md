# Areeb Haider — Portfolio Website

A clean, minimalist personal portfolio built with **Blazor WebAssembly (.NET 11)** and deployed to **GitHub Pages** via **GitHub Actions**.

- **Live Site:** [areebhaider-dev.github.io/PortfolioWebsite](https://areebhaider-dev.github.io/PortfolioWebsite/)
- **Author:** Areeb Haider
- **Contact:** [LinkedIn](https://www.linkedin.com/in/areeb-haider-9b47a442b/) · [GitHub](https://github.com/areebhaider-dev)

---

## Tech Stack

- **Framework:** Blazor WebAssembly (.NET 11)
- **Language:** C#, HTML5, CSS3
- **Styling:** Scoped Razor CSS + responsive CSS grids with a minimalist navy/indigo palette
- **Hosting & CI/CD:** GitHub Pages with automated GitHub Actions deployment

---

## Architecture & Highlights

- **Service-Oriented Data Layer:** Uses a centralized `PortfolioService` registered via dependency injection to supply structured data across pages.
- **Immutable Data Models:** Built with C# `sealed record` types (`ProjectItem`, `ExperienceItem`, `ServiceItem`, `ReviewItem`) for clean, predictable data flow.
- **Reusable Razor Components:** Modular UI cards (`ProjectCard`, `ExperienceCard`, `ServiceCard`, `ReviewCard`) and a `SocialProof` section with consistent design tokens.
- **Zero-Backend Contact Workflow:** Contact form validates user input and routes structured enquiries directly to WhatsApp using `Uri.EscapeDataString`.

---

## Project Structure

```text
PortfolioWebsite/
├── Components/        # Reusable card components & SocialProof section
│   ├── ExperienceCard.razor(.css)
│   ├── ProjectCard.razor(.css)
│   ├── ReviewCard.razor(.css)
│   ├── ServiceCard.razor(.css)
│   └── SocialProof.razor(.css)
├── Models/            # Immutable C# record models
├── Pages/             # Routable Razor pages (Home, Contact, etc.)
├── Services/          # PortfolioService (in-memory data provider)
└── wwwroot/           # Static assets and global stylesheets
```

---

## Running Locally

### Prerequisites
- [.NET 11 SDK](https://dotnet.microsoft.com/)

### Steps
```bash
git clone https://github.com/areebhaider-dev/PortfolioWebsite.git
cd PortfolioWebsite
dotnet run
```

Open the local URL printed in your terminal (typically `https://localhost:xxxx`).

---

## Deployment

Pushes to the `main` branch trigger a GitHub Actions workflow that builds, publishes the Blazor WebAssembly app, configures SPA fallback routing with `.nojekyll`, and deploys it to GitHub Pages.

---

## License

This project is open source and available under the [MIT License](LICENSE).