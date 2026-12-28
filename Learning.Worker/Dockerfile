
# Giai đoạn 1: Build ứng dụng
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

COPY ["Learning.Worker/Learning.Worker.csproj", "Learning.Worker/"]
COPY ["Shared.Contracts/Shared.Contracts.csproj", "Shared.Contracts/"]
COPY ["Learning.Data/Learning.Data.csproj", "Learning.Data/"]

RUN dotnet restore "Learning.Worker/Learning.Worker.csproj"

COPY . .

WORKDIR /src/Learning.Worker

RUN dotnet publish "Learning.Worker.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Giai đoạn 2: Chạy Worker
FROM mcr.microsoft.com/dotnet/runtime:11.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Learning.Worker.dll"]
