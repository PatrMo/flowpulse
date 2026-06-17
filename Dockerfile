FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/FlowPulse.Domain/FlowPulse.Domain.csproj", "src/FlowPulse.Domain/"]
COPY ["src/FlowPulse.Application/FlowPulse.Application.csproj", "src/FlowPulse.Application/"]
COPY ["src/FlowPulse.Infrastructure/FlowPulse.Infrastructure.csproj", "src/FlowPulse.Infrastructure/"]
COPY ["src/FlowPulse.API/FlowPulse.API.csproj", "src/FlowPulse.API/"]
RUN dotnet restore "src/FlowPulse.API/FlowPulse.API.csproj"

COPY . .
RUN dotnet publish "src/FlowPulse.API/FlowPulse.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FlowPulse.API.dll"]
