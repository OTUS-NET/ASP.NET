# Интеграция ASP.NET Core и React

Проект использует один ASP.NET Core backend для двух вариантов размещения. ASP.NET Core отдаёт React SPA на том же origin, а в отдельном сценарии React работает на Vite dev server и запрашивает API с другого origin. API получает текущую погоду в Москве от Open-Meteo.

## Требования

- .NET 8 SDK или новее.
- Node.js 20 или новее и npm.
- Доступ к `api.open-meteo.com` для получения актуальной погоды.

## Подготовка

Из корня репозитория установите зависимости React:

```powershell
npm --prefix '.\Homeworks\09 Интеграция ASP.NET Core и React\src\WeatherApi\ClientApp' install
```

Откройте два терминала из корня репозитория и запустите в каждом команду:

```powershell
npm --prefix '.\Homeworks\09 Интеграция ASP.NET Core и React\src\WeatherApi\ClientApp' run dev
```

```powershell
dotnet run --project '.\Homeworks\09 Интеграция ASP.NET Core и React\src\WeatherApi\WeatherApi.csproj'
```

## Один хост

Откройте `http://localhost:5080`. ASP.NET Core проксирует запросы к React на Vite в режиме разработки; API доступен по адресу `http://localhost:5080/api/weather`.

Для production сначала соберите React, затем опубликуйте backend:

```powershell
npm --prefix '.\Homeworks\09 Интеграция ASP.NET Core и React\src\WeatherApi\ClientApp' run build
dotnet publish '.\Homeworks\09 Интеграция ASP.NET Core и React\src\WeatherApi\WeatherApi.csproj' --configuration Release
```

Содержимое `ClientApp\dist` включается в публикацию. Запустите опубликованное приложение из каталога публикации, чтобы ASP.NET Core нашёл SPA-файлы:

```powershell
Set-Location '.\Homeworks\09 Интеграция ASP.NET Core и React\src\WeatherApi\bin\Release\net8.0\publish'
dotnet .\WeatherApi.dll
```

В production ASP.NET Core обслуживает собранный SPA через `UseSpaStaticFiles()` и `UseSpa()`.

## Разные хосты

Запустите backend и Vite командами из раздела «Подготовка» и откройте `http://localhost:5173`. Переменная `VITE_API_BASE_URL` в `.env.development` направляет запросы на `http://localhost:5080`, а профиль `Development` разрешает этот origin в CORS-политике `ReactClient`.

В production задайте `VITE_API_BASE_URL` перед сборкой клиента и настройте `Cors__AllowedOrigins__0` для публичного origin фронтенда. Разрешены только явно перечисленные origin; не используйте wildcard вместе с credentials.