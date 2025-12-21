FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["backend/Spy.WepApi/Spy.WepApi.csproj", "backend/Spy.WepApi/"]
COPY ["Directory.Packages.props", "./"]
RUN dotnet restore "backend/Spy.WepApi/Spy.WepApi.csproj"

COPY . .
WORKDIR "/src/backend/Spy.WepApi"
RUN dotnet build "Spy.WepApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Spy.WepApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*
RUN mkdir -p /app/dp-keys
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Spy.WepApi.dll"]
