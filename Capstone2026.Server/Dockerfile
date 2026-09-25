FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /source

COPY Capstone2026.Server/Capstone2026.Server.csproj .

RUN dotnet restore Capstone2026.Server.csproj

COPY Capstone2026.Server/ .

ARG TARGETARCH

RUN dotnet publish Capstone2026.Server.csproj \
    -a x64 \
    --use-current-runtime \
    --self-contained false \
    -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app .

USER $APP_UID

ENTRYPOINT ["dotnet", "Capstone2026.Server.dll"]
