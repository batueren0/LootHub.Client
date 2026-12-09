# LootHub.Client

ASP.NET Core MVC storefront and admin panel for **LootHub**, an e-commerce site for gaming gear (.NET 10).
The client has no database of its own: every piece of data comes from [LootHub.Api](https://github.com/batueren0/LootHub.Api) over HTTP. The UI is in Turkish.

## Screenshots

| Storefront | Admin dashboard |
| --- | --- |
| ![Home page](docs/screenshots/home.png) | ![Admin dashboard](docs/screenshots/admin-dashboard.png) |
| ![Product list with filters](docs/screenshots/shop.png) | ![Order detail](docs/screenshots/admin-order.png) |

## Features

**Customers**

- Browse the catalog with search, category, brand, price range and in-stock filters, sorting and paging
- Product pages with photos and technical properties
- Session-based cart (up to 10 units per product, never more than the stock)
- Registration and login, address book
- Checkout with **iyzico** (sandbox): the customer pays on iyzico's hosted page, so card data never reaches LootHub
- Order history and order tracking; cancelling an order that is still awaiting payment

**Admins** (`/management`, `Admin` role only)

- Dashboard with work queues (to ship, in transit, awaiting payment) and a 30-day sales chart
- Orders: filter, search, ship, mark as delivered, cancel or take returns (with refund)
- Products: create and edit with dynamic property rows, image URL, separate stock form (add, remove, set)
- Categories, brands and properties: create, rename, delete (blocked while products use them)

## Tech stack

| Area | Technology |
| --- | --- |
| Framework | ASP.NET Core MVC, .NET 10 |
| UI | Razor views, Bootstrap 5.3, Bootstrap Icons, custom dark theme |
| Charts | Chart.js 4 |
| Validation | Data annotations + jQuery Validation (client side), FluentValidation on the API |
| API access | Named `HttpClient` with two `DelegatingHandler`s |
| Auth | Cookie authentication that carries the API's JWT |

## Architecture

```
LootHub.Client.Application   DTOs, API services (one per concept), ServiceResult,
                             DelegatingHandlers (JWT, API unavailable)
LootHub.Client.Mvc           Controllers, views, view models, Management area,
                             session cart, view components, filters
```

- **Services return `ServiceResult` / `ServiceResult<T>`.** API error responses arrive as `ProblemDetails`; their `detail` field is shown to the user as is, so the Turkish messages written in the API reach the screen without being duplicated in the client.
- **Read and write services are separate.** Customer-facing services only read (`IProductService`, `ICategoryService`, ...), admin services write (`IAdminProductService`, `IAdminCategoryService`, ...). Controllers depend only on what they use.
- **`JwtAuthorizationHandler`** reads the access token from the signed-in user's claims and adds `Authorization: Bearer ...` to every API call, so controllers never handle tokens.
- **`ApiUnavailableHandler`** turns a connection failure into a `503` with a Turkish `ProblemDetails` message. When the API is down, pages show "Sunucuya şu an ulaşılamıyor" instead of crashing.
- **Areas.** The admin panel lives in the `Management` area with its own layout; every controller there has `[Authorize(Roles = "Admin")]`.

### Authentication

1. Login and registration forms call the API and receive a JWT.
2. The client signs the user in with a cookie (`LootHub.Auth`). The JWT is stored as a claim inside that cookie, and the cookie expires together with the token.
3. Customers who open `/management` are sent to an "access denied" page; anonymous users are sent to login with a return URL.

### Payment flow

```
Checkout ─▶ API creates order ─▶ API starts payment ─▶ redirect to iyzico
iyzico ──POST──▶ /checkout/callback ─▶ /checkout/result ─▶ API verifies payment
```

The result page is safe to refresh: verification is idempotent on the API side. If the money was taken but the order can no longer be confirmed (for example, it was cancelled in another tab), the API refunds it and the page says so.

### Error handling

- `UseStatusCodePagesWithReExecute` shows custom error pages (for example `404` for a missing or deleted product); `UseExceptionHandler` covers unhandled exceptions outside Development.
- `AntiforgeryFailureFilter` (`IAlwaysRunResultFilter`) catches antiforgery failures, for example when the user logs out in another tab and then submits a form. Instead of a bare `400`, the user is redirected with a message.
- Every destructive action (delete, cancel, refund) asks for confirmation in a modal.

### Culture

The request culture is invariant, so prices in forms and query strings bind the same way on every machine (`1633.50`). Prices are displayed explicitly in Turkish format (`1.633,50 ₺`).

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [LootHub.Api](https://github.com/batueren0/LootHub.Api) running locally. Follow its README first: database, User Secrets and seed data are set up there.

### Run

```bash
git clone https://github.com/batueren0/LootHub.Client.git
cd LootHub.Client
dotnet run --project LootHub.Client.Mvc --launch-profile https
```

Open **https://localhost:7067**.

The API address is set in `LootHub.Client.Mvc/appsettings.json`:

```json
"Api": { "BaseUrl": "https://localhost:7149/api/" }
```

The client needs no secrets of its own.

> The iyzico callback URL is configured on the API side (`Iyzico:CallbackUrl`) and points to this client: `https://localhost:7067/checkout/callback`. If you change the client's port, change it there too.

### Accounts

- **Admin:** `admin@loothub.com`, with the password you set in the API's User Secrets (`Seed:AdminPassword`).
- **Customer:** register a new account from the site. The demo customers created by the API's seeder cannot log in.

## Known limitations

- The cart is stored in server memory (session). It is lost when the app restarts and is not shared between devices.
- There is no refresh token; after 60 minutes the user logs in again.
- Bootstrap Icons and Chart.js are loaded from a CDN, and product photos from Pexels, so the site needs an internet connection to look complete.
- There are no automated tests; the project was tested manually end to end.

## Image credits

Product photos come from [Pexels](https://www.pexels.com) under the [Pexels License](https://www.pexels.com/license/) and are referenced by URL. Category illustrations (`wwwroot/img/*.svg`) were drawn for this project.

## License

Built as the final project of the Infotech software course, together with [LootHub.Api](https://github.com/batueren0/LootHub.Api).
