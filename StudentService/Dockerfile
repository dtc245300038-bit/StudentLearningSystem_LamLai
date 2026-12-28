
# Giai Ä‘oáº¡n 1: Build á»©ng dá»¥ng
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

# Sao chÃ©p cÃ¡c file project
COPY ["StudentService/StudentService.csproj", "StudentService/"]
COPY ["Shared.Contracts/Shared.Contracts.csproj", "Shared.Contracts/"]
COPY ["Learning.Data/Learning.Data.csproj", "Learning.Data/"]

# KhÃ´i phá»¥c package
RUN dotnet restore "StudentService/StudentService.csproj"

# Sao chÃ©p mÃ£ nguá»“n
COPY . .

# Build vÃ  publish
WORKDIR /src/StudentService
RUN dotnet publish "StudentService.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Giai Ä‘oáº¡n 2: Cháº¡y á»©ng dá»¥ng
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 5103
EXPOSE 5105

ENTRYPOINT ["dotnet", "StudentService.dll"]
