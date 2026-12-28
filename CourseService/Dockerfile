
# Giai đoạn 1: Build ứng dụng
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

COPY ["CourseService/CourseService.csproj", "CourseService/"]
COPY ["Shared.Contracts/Shared.Contracts.csproj", "Shared.Contracts/"]

RUN dotnet restore "CourseService/CourseService.csproj"

COPY . .

WORKDIR /src/CourseService

RUN dotnet publish "CourseService.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Giai đoạn 2: Chạy ứng dụng
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 5104
EXPOSE 5106

ENTRYPOINT ["dotnet", "CourseService.dll"]
