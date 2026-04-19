FROM mcr.microsoft.com/dotnet/runtime:10.0 as base
RUN apt-get update && apt-get install -y \
    libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Packages.props ./
COPY . .

RUN dotnet restore src/Hedge.Rmq.Producer/Hedge.Rmq.Producer.csproj
RUN dotnet publish src/Hedge.Rmq.Producer/Hedge.Rmq.Producer.csproj -c Release -o /app/publish --no-restore

FROM base as runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Hedge.Rmq.Producer.dll"]