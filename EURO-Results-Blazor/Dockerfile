# Build
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish EURO-Results-Blazor/EURO-Results-Blazor.csproj -c Release -o /app/publish

# Serve the static output as a non-root nginx
FROM nginxinc/nginx-unprivileged:alpine AS final
COPY deploy/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
# In the compose stack the site talks to the API service through the nginx proxy
COPY deploy/appsettings.container.json /usr/share/nginx/html/appsettings.json
EXPOSE 8080
