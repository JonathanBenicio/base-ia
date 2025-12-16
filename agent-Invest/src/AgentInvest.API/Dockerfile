FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/AgentInvest.API/AgentInvest.API.csproj", "AgentInvest.API/"]
COPY ["src/AgentInvest.Infrastructure/AgentInvest.Infrastructure.csproj", "AgentInvest.Infrastructure/"]
COPY ["src/AgentInvest.Application/AgentInvest.Application.csproj", "AgentInvest.Application/"]
COPY ["src/AgentInvest.Domain/AgentInvest.Domain.csproj", "AgentInvest.Domain/"]
RUN dotnet restore "AgentInvest.API/AgentInvest.API.csproj"

COPY src/ .
WORKDIR "/src/AgentInvest.API"
RUN dotnet build "AgentInvest.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AgentInvest.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AgentInvest.API.dll"]
